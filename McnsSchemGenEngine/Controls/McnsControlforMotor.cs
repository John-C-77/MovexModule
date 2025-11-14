using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.HEServices;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using McnsSchemGenEngine.Models;
using System.IO;
using System.Reflection;
using System.Threading;


namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {

        public ResponseModel InsertMotorPublicEmpMacro(FunctionType functionType, MotorCableType motorCableType, EncoderType encoderType,
          InstallSiteType installSiteType,
          InverterMakerType inverterMakerType,
          InverterType inverterType,
          InverterRegenType inverterRegenType,
          PowerDpType powerDpType,
          ControllerType controllerType,
          ForkType forkType,
          TravelType travelType,
          BrakeOptionType brakeOptionType,
          int count,
          int brakeCount)
        {

            ResponseModel responseResult = null;

            if (inverterMakerType == InverterMakerType.SEW)
            {
                responseResult = InsertSEWMotorPublicEmpMacro(functionType, motorCableType, encoderType, installSiteType, inverterMakerType, inverterType, inverterRegenType, powerDpType, controllerType, forkType, travelType, brakeOptionType, count, brakeCount);
            }
            else if (inverterMakerType == InverterMakerType.SIEMENS)
            {
                responseResult = InsertSiemensMotorPublicEmpMacro(functionType, motorCableType, encoderType, installSiteType, inverterMakerType, inverterType, inverterRegenType, powerDpType, controllerType, forkType, travelType, brakeOptionType, count, brakeCount);

            }
            else
            {
                responseResult = InsertSEWMotorPublicEmpMacro(functionType, motorCableType, encoderType, installSiteType, inverterMakerType, inverterType, inverterRegenType, powerDpType, controllerType, forkType, travelType, brakeOptionType, count, brakeCount);

            }
            return responseResult;
        }

        private ResponseModel InsertSEWMotorPublicEmpMacro(FunctionType functionType,  MotorCableType motorCableType, EncoderType encoderType, 
           InstallSiteType installSiteType,
           InverterMakerType inverterMakerType,
           InverterType inverterType,
           InverterRegenType inverterRegenType,
           PowerDpType powerDpType,
           ControllerType controllerType,
           ForkType forkType,
           TravelType travelType,
           BrakeOptionType brakeOptionType,
           int count,
           int brakeCount)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.motorEmpPath, "[PUBLIC]" +  functionType.ConvertString() +  inverterMakerType.ConvertString() +  inverterType.ConvertString() + "INV_CIRCUIT.emp");


            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                WindowMacro windowMacro = new WindowMacro();

                PointD pointD = new PointD();

                Insert insert = new Insert();

                Page[] insertedObjects = null;


                // for fork, fork2 ddi option
                Page deleteeEncoderPage = null;

                try
                {
                    pageMacro.Open(empMacroPath, this.targetProject);
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

                try
                {
                    insertedObjects = (insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None)).Select(p => p as Page).ToArray();

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

                // revers mccb
                if (installSiteType == InstallSiteType.DOMESTIC)
                {

                    foreach (Page pageItem in insertedObjects)
                    {
                        var holder = pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "CB_ROTATE").FirstOrDefault();

                        if (holder == null)
                        {
                            continue;
                        }



                        Function mccb =
                        holder.AssignedObjects.Where(p => p is Function).Select(n => n as Function).FirstOrDefault();


                        if (mccb != null)
                        {
                            try
                            {
                                Symbol newSymbol = new Symbol(this.targetProject.SymbolLibraries.Where(p => p.Name == mccb.SymbolVariant.SymbolLibraryName).First(), mccb.SymbolVariant.SymbolName);

                                mccb.SetSymbolVariant(new SymbolVariant(newSymbol, 6), true);
                                break;
                            }
                            catch (Exception ex)
                            {
                                responseResult.Success = false;
                                responseResult.Message = "mccb 심볼 회전 오류";
                                return responseResult;
                            }
                        }
                    }
                }

                // insert power line window macro only lift

                if (functionType == FunctionType.LIFT)
                {
                    string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][LIFT][INV][POWERLINE]TYPE.ema");

                    if (File.Exists(emaMacroPath) == false)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                        return responseResult;
                    }

                    pointD.X = 32d;
                    pointD.Y = 280d;

                    try
                    {
                        windowMacro.Open(emaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = powerDpType == PowerDpType.PDB ? 1 : 0;



                        foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (MOTOR)"))
                        {
                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " LIFT 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }
                }

                if (inverterMakerType == InverterMakerType.SEW)
                {
                    // insert cable window macro
                    string cableEmaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC]" + inverterMakerType.ConvertString()
                        + inverterType.ConvertString() + motorCableType.ConvertString() + "CABLE_TYPE.ema");

                    if (File.Exists(cableEmaMacroPath) == false)
                    {
                        responseResult.Success = false;
                        responseResult.Message = cableEmaMacroPath + " 윈도우 매크로가 존재하지 않음";

                        return responseResult;
                    }

                    pointD.X = 0;
                    pointD.Y = 0;

                    try
                    {
                        windowMacro.Open(cableEmaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = 0;

                        foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == $"INVERTER - {inverterMakerType.ToString()} {inverterType.ToString()} (MOTOR)")
                        )
                        {
                            foreach (var holderItem in
                           insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Relative)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "CABLE"))
                            {


                                if (holderItem.GetRecordNames().Contains(functionType.GetStringForPlaceHolder()) == true)
                                {
                                    holderItem.ApplyRecord(functionType.GetStringForPlaceHolder());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = cableEmaMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }

                    // 5. encoder control - LIFT, TRAV, TRAV2 ddi modular
                    if ((functionType == FunctionType.LIFT ||
                        functionType == FunctionType.TRAV1 ||
                        functionType == FunctionType.TRAV2) && motorCableType == MotorCableType.DDI)
                    {
                        List<long> objectIds = new List<long>();

                        try
                        {
                            foreach (Page pageItem in
                                insertedObjects.Where(p =>
                                ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (ENCODER)"))
                            {
                                foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "ENCODER"))

                                {
                                    objectIds.Clear();
                                    StorableObject[] assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                                    foreach (Placement assignItem in assingItems)
                                    {
                                        objectIds.Add(assignItem.ObjectIdentifier);
                                    }

                                    foreach (var id in objectIds)
                                    {
                                        (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            responseResult.Success = false;
                            responseResult.Message = ex.Message + " INVERTER - SEW MODULAR (ENCODER) 연관된 객체 삭제 오류";

                            return responseResult;
                        }
                    }

                    // 5. encoder control - FORK, FORK General, ddi

                    if (functionType == FunctionType.FORK1 || functionType == FunctionType.FORK2)
                    {
                        try
                        {


                            //
                            if (motorCableType == MotorCableType.GENERAL && inverterType == InverterType.MODULAR)
                            {

                                string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][SEW][ENCODER][GENETAL]TYPE.ema");

                                if (File.Exists(emaMacroPath) == false)
                                {
                                    responseResult.Success = false;
                                    responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                                    return responseResult;
                                }

                                pointD.X = 0;
                                pointD.Y = 0;

                                windowMacro.Open(emaMacroPath, this.targetProject);
                                windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                                windowMacro.Variant = 0;



                                foreach (Page pageItem in
                                    insertedObjects.Where(p =>
                                    //((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (ENCODER)"))
                                    ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___).Contains("(ENCODER)")))
                                {
                                    foreach (var holderItem in insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Relative)
                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "ENCODER"))
                                    {

                                        //string applyText = functionType == FunctionType.FORK1 ? "FORK" : "FORK2";

                                        //if (holderItem.GetRecordNames().Contains(applyText) == true)
                                        //{
                                        //    holderItem.ApplyRecord(applyText);
                                        //}

                                        if (holderItem.GetRecordNames().Contains(functionType.GetStringForPlaceHolder()) == true)
                                        {
                                            holderItem.ApplyRecord(functionType.GetStringForPlaceHolder());
                                        }
                                    }

                                }
                            }
                            //
                            else if (motorCableType == MotorCableType.DDI)
                            {
                                if (insertedObjects.Any(p => ((MultiLangString)(p.Properties.PAGE_NOMINATIOMN)).GetStringToDisplay(ISOCode.Language.L___).Contains("(ENCODER)")))
                                {
                                    deleteeEncoderPage = insertedObjects.Where(p => ((MultiLangString)(p.Properties.PAGE_NOMINATIOMN)).GetStringToDisplay(ISOCode.Language.L___).Contains("(ENCODER)")).First();
                                    //deleteeEncoderPage.Remove();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            responseResult.Success = false;
                            responseResult.Message = ex.Message + " INVERTER - SEW MODULAR (ENCODER) 작업 오류";

                            return responseResult;
                        }
                    }
                }

                // 6. INVERTER - SEW MODULAR (DIO1) 페이지 내에 릴레이보드 회로 국내 or 해외 타입에 따라 삭제되어야 함(구현가능 검토)(LIFT 해당)

                if (functionType == FunctionType.LIFT && inverterMakerType == InverterMakerType.SEW && installSiteType == InstallSiteType.OVERSEAS)
                {
                    List<long> objectIds = new List<long>();

                    foreach (Page pageItem in
                            insertedObjects.Where(p =>
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (DIO1)" ||
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (DIO1)"))
                    {
                        foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "RELAY"))

                        {
                            objectIds.Clear();
                            StorableObject[] assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                            foreach (Placement assignItem in assingItems)
                            {
                                objectIds.Add(assignItem.ObjectIdentifier);
                            }

                            foreach (var id in objectIds)
                            {
                                (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                            }


                        }
                    }
                }

                // 7. (1.3)항목에 따라 SEW SYSTEM 인버터 선택 시  구조별 1 INVERTER - SEW SYSTEM(MOTOR) 페이지 내의 위치 지정객체(REG - INV)에 연관된 객체 삭제: 해당 항목은 SEW SYSTEM 타입 인버터에만 해당함: (1.5)항목에 관한 옵션 선택에 따라 회생 유닛 미사용 시 연관된객체 삭제

                if (inverterMakerType == InverterMakerType.SEW && inverterType == InverterType.SYSTEM)
                {
                    List<long> objectIds = new List<long>();


                    foreach (Page pageItem in
                            insertedObjects.Where(p =>
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (MOTOR)"))
                    {

                        // 7.
                        if (inverterRegenType == InverterRegenType.GENERAL)
                        {
                            foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "REG-INV"))

                            {
                                objectIds.Clear();
                                StorableObject[] assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                                foreach (Placement assignItem in assingItems)
                                {
                                    objectIds.Add(assignItem.ObjectIdentifier);
                                }

                                foreach (var id in objectIds)
                                {
                                    (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                                }
                            }
                        }

                        // 8. 

                        if (installSiteType == InstallSiteType.OVERSEAS)
                        {
                            foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "SHUNT"))

                            {
                                objectIds.Clear();
                                StorableObject[] assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                                foreach (Placement assignItem in assingItems)
                                {
                                    objectIds.Add(assignItem.ObjectIdentifier);
                                }

                                foreach (var id in objectIds)
                                {
                                    (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                                }
                            }
                        }
                    }
                } // SEW SYSTEM

                // 9. DIO FORCONTROLL

                if (inverterMakerType == InverterMakerType.SEW && (inverterType == InverterType.SYSTEM || inverterType == InverterType.MODULAR))
                {
                    foreach (Page pageItem in
                            insertedObjects.Where(p =>
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (DIO1)" ||
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (DIO1)" ||
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (DIO2)" ||
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (DIO2)"))
                    {
                        foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI" || k.Name == "DO"))
                        {
                            if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                            {
                                holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                            }
                        }

                    }

                    // 10. encoder

                    if (encoderType != EncoderType.ETC)
                    {

                        string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][SEW][ENCODER]" + encoderType.ConvertString() + (encoderType == EncoderType.LASER ? "[DL100]" : "[PXV100S]") + "TYPE.ema");

                        if (File.Exists(emaMacroPath) == false)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                            return responseResult;
                        }

                        pointD.X = 264d;
                        pointD.Y = 132d;

                        try
                        {
                            windowMacro.Open(emaMacroPath, this.targetProject);
                            windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                            windowMacro.Variant = 0;



                            foreach (Page pageItem in
                            insertedObjects.Where(p =>
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == $"INVERTER - SEW {inverterType.ToString()} (ENCODER)"))
                            {
                                //insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);

                                foreach (var holderItem in
       insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
            .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "ENCODER"))
                                {


                                    if (holderItem.GetRecordNames().Contains(functionType.GetStringForPlaceHolder()) == true)
                                    {
                                        holderItem.ApplyRecord(functionType.GetStringForPlaceHolder());
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " ENCODER 윈도우 매크로 삽입 오류";

                            return responseResult;
                        }
                    }

                    // 11. (&) PLC I/O 관련 윈도우 매크로 삽입
                    foreach (Page pageItem in
                           insertedObjects.Where(p =>
                           ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == $"INVERTER - SEW {inverterType.ToString()} (MOTOR)"))
                    {
                        string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][SEW][BRAKE][POWER][CB]TYPE.ema");

                        if (File.Exists(emaMacroPath) == false)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                            return responseResult;
                        }

                        pointD.X = 336d;
                        pointD.Y = 280d;

                        try
                        {
                            windowMacro.Open(emaMacroPath, this.targetProject);
                            windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                            windowMacro.Variant = installSiteType == InstallSiteType.DOMESTIC ? 1 : 0;

                            foreach (var holderItem in
   insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "CB"))
                            {


                                if (holderItem.GetRecordNames().Contains(functionType.GetStringForPlaceHolder()) == true)
                                {
                                    holderItem.ApplyRecord(functionType.GetStringForPlaceHolder());
                                }
                            }
                        }


                        catch (Exception ex)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " BRAKE 윈도우 매크로 삽입 오류";

                            return responseResult;
                        }

                        foreach (Page pageItem2 in
                           insertedObjects.Where(p =>
                           ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == $"INVERTER - SEW {inverterType.ToString()} (MOTOR)"))
                        {
                            string emaMacroPath2 = Path.Combine(this.inverterEmaPath, $"[PUBLIC][SEW][BRAKE][MODULE][{brakeOptionType.GetStringForPlaceHolder()}]TYPE.ema");

                            if (File.Exists(emaMacroPath2) == false)
                            {
                                responseResult.Success = false;
                                responseResult.Message = emaMacroPath2 + " 윈도우 매크로가 존재하지 않음";

                                return responseResult;
                            }

                            pointD.X = 0;
                            pointD.Y = 0;

                            try
                            {
                                windowMacro.Open(emaMacroPath2, this.targetProject);
                                windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                                windowMacro.Variant = 0;

                                foreach (var holderItem in
       insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Relative)
            .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "BRAKE-MODULE"))
                                {

                                    holderItem.AddRecord(PlaceholderValueName);
                                    holderItem.set_Value(PlaceholderValueName, "COUNT", count.ToString());
                                    holderItem.set_Value(PlaceholderValueName, "COUNT2", brakeCount.ToString());
                                    holderItem.ApplyRecord(PlaceholderValueName);

                                }
                            }


                            catch (Exception ex)
                            {
                                responseResult.Success = false;
                                responseResult.Message = emaMacroPath2 + " BRAKE 윈도우 매크로 삽입 오류";

                                return responseResult;
                            }

                        }

                    }

                    // inverter count        
                    foreach (var pageItem in insertedObjects)
                    {
                        foreach (var holderItem in
                         pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "INVERTER"))
                        {

                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "COUNT", count.ToString());
                            holderItem.ApplyRecord(PlaceholderValueName);

                        }
                    }

                    if (deleteeEncoderPage != null)
                    {
                        deleteeEncoderPage.Remove();
                    }

                } // using

                // OK

                responseResult.Success = true;
                responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료";

                return responseResult;
            }
        }

        private ResponseModel InsertSiemensMotorPublicEmpMacro(FunctionType functionType, MotorCableType motorCableType, EncoderType encoderType,
          InstallSiteType installSiteType,
          InverterMakerType inverterMakerType,
          InverterType inverterType,
          InverterRegenType inverterRegenType,
          PowerDpType powerDpType,
          ControllerType controllerType,
          ForkType forkType,
          TravelType travelType,
          BrakeOptionType brakeOptionType,
          int count,
          int brakeCount)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.motorEmpPath, $"[PUBLIC]{functionType.ConvertString()}[SIEMENS][DCLINK]INV_CIRCUIT.emp");


            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                WindowMacro windowMacro = new WindowMacro();

                PointD pointD = new PointD();

                Insert insert = new Insert();

                Page[] insertedObjects = null;



                try
                {
                    pageMacro.Open(empMacroPath, this.targetProject);
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

                try
                {
                    insertedObjects = (insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None)).Select(p => p as Page).ToArray();

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }


                //
                string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][SIEMENS][BRAKE][POWER][CB]TYPE.ema");

                if (File.Exists(emaMacroPath) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }

                pointD.X = 204d;
                pointD.Y = 280d;

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = installSiteType == InstallSiteType.OVERSEAS ? 0 : 1;

                    foreach (Page pageItem in
                    insertedObjects.Where(p =>
                    ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SIEMENS S120 SINGLE (MOTOR)"))
                    {
                        foreach (var holderItem in insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute).Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "CB"))
                        {
                            if (holderItem.GetRecordNames().Contains(functionType.GetStringForPlaceHolder()) == true)
                            {
                                holderItem.ApplyRecord(functionType.GetStringForPlaceHolder());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

                // inverter count        


                foreach(var pageItem  in insertedObjects)
                {
                    foreach (var holderItem in
                     pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "INVERTER"))
                    {

                        holderItem.AddRecord(PlaceholderValueName);
                        holderItem.set_Value(PlaceholderValueName, "COUNT", count.ToString());
                        holderItem.ApplyRecord(PlaceholderValueName);

                    }
                }



                // OK

                responseResult.Success = true;
                responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료";

                return responseResult;
            }
        }


        public ResponseModel DeleteSEWModularIINH(FunctionType functionType)
        {

            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string highLevelFunction = string.Empty;

            switch(functionType)
            {
                case FunctionType.FORK1:
                case FunctionType.TRAV1:
                    highLevelFunction = functionType.ToString().Replace("1", "");
                    break;

                default:
                    highLevelFunction = functionType.ToString();
                    break;
            }

            using(new LockingStep())
            {   
                try
                {
                    PagePropertyList pagePropertyList = new PagePropertyList();
                    pagePropertyList.DESIGNATION_PLANT = highLevelFunction;

                    PagesFilter pageFilter = new PagesFilter();
                    pageFilter.SetFilteredPropertyList(pagePropertyList);

                    DMObjectsFinder dmObjectsFinder = new DMObjectsFinder(this.targetProject);
                    var selectedPages = dmObjectsFinder.GetPages(pageFilter).Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                    .GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR (DIO1)" || ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                    .GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW SYSTEM (DIO1)").ToArray();

                    if (selectedPages.Length <= 0)
                    {
                        responseResult.Success = false;
                        responseResult.Message = functionType.ToString() + " INVERTER - SEW MODULAR (DIO1) 또는 INVERTER - SEW SYSTEM (DIO1) 페이지를 찾을수 없음";

                        return responseResult;
                    }

                    List<long> objectIds = new List<long>();    

                    foreach (var holderItem in selectedPages[0].AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "IINH"))

                    {
                        objectIds.Clear();
                        StorableObject[] assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                        foreach (Placement assignItem in assingItems)
                        {
                            objectIds.Add(assignItem.ObjectIdentifier);
                        }

                        foreach (var id in objectIds)
                        {
                            (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                        }
                    }

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message +  functionType.ToString() + " INVERTER - SEW MODULAR (DIO1) 또는 INVERTER - SEW SYSTEM (DIO1) IINH 오류";

                    return responseResult;

                }
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = functionType.ToString() + " SEW  SEW MODULAR (DIO1) 또는 INVERTER - SEW SYSTEM (DIO1) 페이지 (IINH)의 연관된 객체 삭제 완료";

            return responseResult;
        }
    }
}
