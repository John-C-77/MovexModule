using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using McnsSchemGenEngine.Models;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.HEServices;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using System.Linq.Expressions;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        private const string EmpBasicPath = "01.AUTOMATION\\01.EMP";
        private const string EmaBasicPath = "01.AUTOMATION\\02.EMA";

        private const string EmpAcPowerDirectory = "1.ACPOWER";
        private const string EmpDcPowerDirectory = "2.DCPOWER";
        private const string EmpInverterDirectory = "3.INVERTER";
        private const string EmpMotorDirectory = "4.MOTOR";
        private const string EmpControllerDirectory = "5.CONTROLLER";
        private const string EmpSystemDirectory = "6.SYSTEM";
        private const string EmpMCageDirectory = "7.MCAGE";
        private const string EmpCfgDirectory = "8.CFG";
        private const string EmpSLdDirectory = "9.SLD";

        private const string EmaPowerDirectory = "1.POW";
        private const string EmaControlDirectory = "2.CTR";
        private const string EmaSafetyDirectory = "3.SAF";
        private const string EmaInverterDirectory = "4.INV";
        private const string EmaPLCDirectory = "5.PLC";
        private const string EmaBitIODirectory = "6.IO";
        private const string EmaOptionDirectory = "7.OPTION";

        private string rootDirectory = string.Empty;

        private string acpowerEmpPath = string.Empty;
        private string dcpowerEmpPath = string.Empty;
        private string inverterEmpPath = string.Empty;
        private string motorEmpPath = string.Empty;
        private string controllerEmpPath = string.Empty;
        private string systemEmpPath = string.Empty;
        private string mCageEmpPath = string.Empty;
        private string cfgEmpPath = string.Empty;
        private string sldEmpPath = string.Empty;

        private string powerEmaPath = string.Empty;
        private string controlEmaPath = string.Empty;
        private string safetyEmaPath = string.Empty;
        private string inverterEmaPath = string.Empty;
        private string plcEmaPath = string.Empty;
        private string bitIOEmaPath = string.Empty;
        private string optoinEmaPath = string.Empty;

        private string basicZw9ProjectPath = string.Empty;
        //private string targetElkProjectPath = string.Empty;

        private List<string> logList = new List<string>();

        private Project targetProject;

        private const string PlaceholderValueName = "SYSTEM-H";

        private void ClearlogList()
        {
            this.logList.Clear();
        }

        public McnsControl()
        {
                
        }


        /// <summary>
        /// 매크로 루트 디렉토리 설정
        /// </summary>
        /// <param name="rootDirectory"></param>
        public void SetMacroRootDirectory(string rootDirectory)
        {
            this.rootDirectory = rootDirectory;

            // emp

            this.acpowerEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpAcPowerDirectory);
            this.dcpowerEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpDcPowerDirectory);
            this.inverterEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpInverterDirectory);
            this.motorEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpMotorDirectory);
            this.controllerEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpControllerDirectory);
            this.systemEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpSystemDirectory);

            this.mCageEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpMCageDirectory);
            this.cfgEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpCfgDirectory);
            this.sldEmpPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmpBasicPath), McnsControl.EmpSLdDirectory);


            // ema

            this.powerEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaPowerDirectory);
            this.controlEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaControlDirectory);
            this.safetyEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaSafetyDirectory);
            this.inverterEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaInverterDirectory);
            this.plcEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaPLCDirectory);
            this.bitIOEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaBitIODirectory);
            this.optoinEmaPath = Path.Combine(Path.Combine(this.rootDirectory, McnsControl.EmaBasicPath), McnsControl.EmaOptionDirectory);

        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ResponseModel CloseProject()
        {
            ResponseModel responseResult = new ResponseModel();

            if(this.targetProject == null)
            {
                return null;
            }

            using(new LockingStep())
            {
                try
                {
                    this.targetProject.Close();
                    this.targetProject.Dispose();
                    this.targetProject = null;
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;

                    return responseResult;
                }
                
            }


            responseResult.Success = true;
            responseResult.Message = "프로젝트가 정상적으로 종료됨";

            return responseResult;
        }
        /// <summary>
        /// #1 Create Project
        /// </summary>
        /// <param name="targetProjectPath">elk 생성 프로젝트 경로</param>
        /// <param name="basicProjectPath">기본프로젝트 zw9 경로</param>
        /// <returns></returns>
        public ResponseModel CreateAndOpenProject(string targetProjectPath, string basicProjectPath)
        {
            ResponseModel responseResult = new ResponseModel();

            if (Directory.Exists(Path.GetDirectoryName(targetProjectPath)) == false)
            {
                responseResult.Success = false;
                responseResult.Message = "출력 디렉토리가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(targetProjectPath) == true)
            {
                responseResult.Success = false;
                responseResult.Message = "출력 프로젝트가 이미 존재함";

                return responseResult;
            }

            if (File.Exists(basicProjectPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = "기본 프로젝트가 존재하지 않음";

                return responseResult;
            }

            this.basicZw9ProjectPath = basicProjectPath;

            using (new LockingStep())
            {
                try
                {
                    ProjectManager projectManager = new ProjectManager();
                    this.targetProject = projectManager.CreateProject(targetProjectPath, this.basicZw9ProjectPath);
                }
                catch
                {
                    responseResult.Success = false;
                    responseResult.Message = "프로젝트 생성 오류";

                    return responseResult;
                }
            }

            responseResult.Success = true;
            responseResult.Message = "프로젝트 생성 완료";

            return responseResult;
        }



        /// <summary>
        /// #2
        /// </summary>
        /// <param name="installSiteType"> 국내 or 해외</param>
        /// <param name="powerDpType"> 전원 COM or 터미널 분배기</param>
        /// <param name="regenType"> 인버터 회생 사용 유무</param>
        /// <param name="brakeOptionType"> 인버터 브레이크 옵션</param>
        /// <param name="brakeCount"> 브레이크 합산 수량</param>
        /// <returns></returns>
        public ResponseModel InsertACPowerEmpMacro(InstallSiteType installSiteType, PowerDpType powerDpType, InverterRegenType regenType, 
            InverterMakerType inverterMakerType, InverterType inverterType,
            ControlVoltageType controlVoltage,
            BrakeOptionType brakeOptionType, 
            int brakeCount)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.acpowerEmpPath, installSiteType.ConvertString() + "[ELEQ]" + powerDpType.ConvertString() + "Type.emp");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }


        string brakeControlMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][INV][BKR][CONTROL][POWER]TYPE.ema");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = brakeControlMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            string brakeSewMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][SEW][INV][BKR][CIRCUIT]TYPE.ema");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = brakeSewMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                WindowMacro windowMacro = new WindowMacro();

                PointD pointD = new PointD();

                Insert insert = new Insert();

                StorableObject[] insertedObjects = null;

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
                    insertedObjects = insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

                // set place holder
                Page[] acPowerPages = insertedObjects.Select(p => p as Page).ToArray();


                foreach (Page pageItem in acPowerPages)
                {
                    var holders = pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "VOLTAGE" || k.Name == "REG_PW");

                    foreach (var holderItem in holders)
                    {
                        //if (holder == null)
                        //{
                        //    continue;
                        //}

                        if (holderItem.GetRecordNames().Contains(controlVoltage.ConvertVoltageString()) == true)
                        {
                            holderItem.ApplyRecord(controlVoltage.ConvertVoltageString());
                        }
                    }
                }
                // delete

                if( (inverterMakerType == InverterMakerType.SEW && inverterType == InverterType.MODULAR && regenType != InverterRegenType.REGENERATIVE) ||
                    (inverterMakerType == InverterMakerType.SEW && inverterType != InverterType.MODULAR))
                {

                    DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                    PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null).Where(p => p.Name == "REG_PW").ToArray();

                    List<long> objectIds = new List<long>();

                    foreach (PlaceHolder holderItem in placeHolders)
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

                // brake option


                var brakeOptionPage = acPowerPages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SMPS").FirstOrDefault();

                if (brakeOptionPage != null)
                {
                    try
                    {
                        windowMacro.Open(brakeControlMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                        pointD.X = 276;
                        pointD.Y = 216;

                        

                        if (inverterMakerType == InverterMakerType.SEW && (brakeOptionType == BrakeOptionType.BME15 || brakeOptionType == BrakeOptionType.BMH15))
                        {
                            windowMacro.Variant = 0;


                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, brakeOptionPage, pointD, Insert.MoveKind.Absolute);
                                

                        }
                        else if (inverterMakerType == InverterMakerType.SIEMENS)
                        {
                            windowMacro.Variant = 1;

                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, brakeOptionPage, pointD, Insert.MoveKind.Absolute);
                           
                        }

                     

                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = brakeControlMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }
                }


                // brake module option

                var brakeModuleOptionPage = acPowerPages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SEW BRAKE MODULE POWER RELAY").FirstOrDefault();


                if (brakeModuleOptionPage != null)
                {
                    try
                    {
                        windowMacro.Open(brakeSewMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                        pointD.X = 32;
                        pointD.Y = 272;

                        if (inverterMakerType == InverterMakerType.SEW)
                        {
                            if (brakeOptionType == BrakeOptionType.BME15 || brakeOptionType == BrakeOptionType.BMH15)
                            {
                                windowMacro.Variant = brakeCount - 1;

                                foreach(var holderItem in insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, brakeModuleOptionPage, pointD, Insert.MoveKind.Absolute)
                                    .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "SEW-BKR"))
                                {
                                    if(holderItem.GetRecordNames().Contains(brakeOptionType.GetStringForPlaceHolder()))
                                    {
                                        holderItem.ApplyRecord(brakeOptionType.GetStringForPlaceHolder());
                                    }

                                }
                            }
                            else
                            {
                                brakeModuleOptionPage.Remove();
                            }
                        }
                        else
                        {
                            brakeModuleOptionPage.Remove();

                        }

                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = brakeSewMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }
                }

            }

            responseResult.Success = true;
            responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료";

            return responseResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="installSiteType">국내 or 해외</param>
        /// <param name="powerDpType">전원 COM or 터미널 분배기</param>
        /// <param name="inverterMakerType">인버터 제조사 SEW or SIEMENS</param>
        /// <param name="inverterType">인버터 타입 MODULAR or SYSTEM</param>
        /// <param name="controllerType">제어기 타입</param>
        /// <returns></returns>
        public ResponseModel InsertDCPowerEmpMacro(InstallSiteType installSiteType, PowerDpType powerDpType, InverterMakerType inverterMakerType, InverterType inverterType, ControllerType controllerType)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            //string empMacroPath = Path.Combine(this.dcpowerEmpPath, installSiteType.ConvertString() + "[ELEQ]" + inverterMakerType.ConvertString() + controllerType.ConvertString() + "Type.emp");
            string empMacroPath = Path.Combine(this.dcpowerEmpPath, installSiteType.ConvertString() + "[ELEQ][INV]"  + (controllerType == ControllerType.MICOM ? "[MICOM]" : "[PLC]")  + "Type.emp");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                Insert insert = new Insert();

                StorableObject[] insertedObjects = null;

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
                    insertedObjects = insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);


                // inv

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null).Where(p => p.Name == "INV" || p.Name == "PLC").ToArray();

                string recordString = inverterMakerType == InverterMakerType.SEW ? inverterMakerType.ToString() + "_" + inverterType.ToString() : inverterMakerType.ToString();

                foreach (PlaceHolder placeHolder in placeHolders.Where(P => P.Name == "INV").ToArray())
                {
                    if (placeHolder.GetRecordNames().Contains(recordString) == true)
                    {
                        placeHolder.ApplyRecord(recordString);
                    }
                }

                // plc
                foreach (PlaceHolder placeHolder in placeHolders.Where(P => P.Name == "PLC").ToArray())
                {
                    if (placeHolder.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                    {
                        placeHolder.ApplyRecord(controllerType.GeStringForPlaceHolder());
                    }
                }


            }

            responseResult.Success = true;
            responseResult.Message = empMacroPath + "페이지매크로 삽입 완료";

            return responseResult;
        }

        public ResponseModel GeneratePdf()
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            CommandLineInterpreter interpreter = new CommandLineInterpreter();
            ActionCallingContext oActionCallingContext = new ActionCallingContext();

            try
            {
                oActionCallingContext = new ActionCallingContext();
                oActionCallingContext.AddParameter("TYPE", "PDFPROJECTSCHEME");
                oActionCallingContext.AddParameter("PROJECTNAME", this.targetProject.ProjectLinkFilePath);
                oActionCallingContext.AddParameter("EXPORTFILE", this.targetProject.ProjectFullName + ".pdf");
                interpreter.Execute("export", oActionCallingContext);
            }
            catch (Exception ex)
            {
                responseResult.Success = false;
                responseResult.Message = ex.Message;
                return responseResult;
            }

            responseResult.Success = true;
            responseResult.Message = "pdf 생성 완료";

            return responseResult;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="inverterMakerType"></param>
        /// <param name="inverter"></param>
        /// <param name="inverterRegenType"></param>
        /// <returns></returns>
        public ResponseModel InsertInverterPublicEmpMacro(InstallSiteType installSiteType,  
            InverterMakerType inverterMakerType, 
            InverterType inverterType, 
            InverterRegenType inverterRegenType, 
            PowerDpType powerDpType, 
            ControllerType controllerType,
            ForkType forkType,
            TravelType travelType,
            ControlVoltageType controlVoltageType)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            //string empMacroPath = Path.Combine(this.inverterEmpPath, "[PUBLIC][ELEQ]" + inverterMakerType.ConvertString() + inverterType.ConvertString() + inverterRegenType.ConvertString() +  "INV_TYPE.emp");
            string empMacroPath = string.Empty;

            switch(inverterMakerType)
            {
                case InverterMakerType.SEW:

                    empMacroPath = Path.Combine(this.inverterEmpPath, "[PUBLIC][ELEQ]" + inverterMakerType.ConvertString() + inverterType.ConvertString() + inverterRegenType.ConvertString() + "INV_TYPE.emp");
                    
                    break;

                case InverterMakerType.SIEMENS:
                    empMacroPath = Path.Combine(this.inverterEmpPath, "[PUBLIC][ELEQ][SIEMENS][DCLINK][CONTROL]INV_TYPE.emp");
                    break;

                default:
                    empMacroPath = Path.Combine(this.inverterEmpPath, "[PUBLIC][ELEQ][SIEMENS][DCLINK][CONTROL]INV_TYPE.emp");
                    break;

            }


            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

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

                // insert power line window macro

                if (inverterMakerType == InverterMakerType.SEW)
                {
                    string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][INV][POWERLINE]TYPE.ema");

                    WindowMacro windowMacro = new WindowMacro();

                    PointD pointD = new PointD(32d, 280d);

                    if (File.Exists(emaMacroPath) == false)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                        return responseResult;
                    }


                    try
                    {
                        windowMacro.Open(emaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = powerDpType == PowerDpType.PDB ? 1 : 0;

                        foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SEW MODULAR POWER" ||
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - POWER REGENERATIVE UNIT")
                        )
                        {
                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }

                    // set di do for regenerative type
                    if (inverterRegenType == InverterRegenType.REGENERATIVE)
                    {
                        foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___).Contains("REGENERATIVE I/O")))
                        {
                            foreach (var holderItem in
                            pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI" || k.Name == "DO"))
                            {
                                if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                                {
                                    holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                                }
                            }
                        }
                    }

                    // set voltage value
                    foreach (Page pageItem in insertedObjects)
                    {
                        var holder = pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "VOLTAGE").FirstOrDefault();

                        if (holder == null)
                        {
                            continue;
                        }

                        if (holder.GetRecordNames().Contains(controlVoltageType.ConvertVoltageString()) == true)
                        {
                            holder.ApplyRecord(controlVoltageType.ConvertVoltageString());
                        }
                    }

                    // (INVERTER - POWER REGENERATIVE UNIT) window macro only sew-system regenerative
                    if (inverterMakerType == InverterMakerType.SEW &&
                        inverterType == InverterType.SYSTEM &&
                        inverterRegenType == InverterRegenType.REGENERATIVE &&
                        (forkType == ForkType.FORK2 || travelType == TravelType.TRAV2))
                    {
                        string forkTravelEmaPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][INV][REG]DC_PW_TYPE.ema");

                        if (File.Exists(forkTravelEmaPath) == false)
                        {
                            responseResult.Success = false;
                            responseResult.Message = forkTravelEmaPath + " 윈도우 매크로가 존재하지 않음";

                            return responseResult;
                        }

                        //

                        try
                        {
                            windowMacro.Open(forkTravelEmaPath, this.targetProject);
                            windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                            windowMacro.Variant = (forkType == ForkType.FORK2 && travelType == TravelType.TRAV2) ? 1 : 0;

                            pointD.X = 0d;
                            pointD.Y = 0d;

                            foreach (Page pageItem in
                            insertedObjects.Where(p =>
                            ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - POWER REGENERATIVE UNIT")
                            )
                            {
                                PlaceHolder holdeerItem = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Relative)
                                     .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "REG").FirstOrDefault();

                                if (holdeerItem == null)
                                {
                                    continue;
                                }

                                if (forkType == ForkType.FORK2 && travelType == TravelType.TRAV1)
                                {
                                    holdeerItem.ApplyRecord(forkType.ToString());
                                }
                                else if (forkType == ForkType.FORK1 && travelType == TravelType.TRAV2)
                                {
                                    holdeerItem.ApplyRecord(travelType.ToString());

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                            return responseResult;
                        }
                    }
                } // inverter maker = sew

                else if (inverterMakerType == InverterMakerType.SIEMENS)
                {
                    foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___).Contains("INVERTER - SIEMENS CONTROL I/O (X122)") || ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___).Contains("INVERTER - SIEMENS CONTROL I/O (X132)")))
                    {
                        foreach (var holderItem in
                        pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI" || k.Name == "DO"))
                        {
                            if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                            {
                                holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                            }
                        }
                    }

                    string emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][SIEMENS][INV][BRAKE][POWER]TYPE.ema");

                    WindowMacro windowMacro = new WindowMacro();

                    PointD pointD = new PointD(60d, 280d);

                    if (File.Exists(emaMacroPath) == false)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                        return responseResult;
                    }


                    try
                    {
                        windowMacro.Open(emaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = 0;

                        foreach (Page pageItem in
                        this.targetProject.Pages.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - FLUORESCENT LAMP")
                        )
                        {
                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }

                    // power line

                    emaMacroPath = Path.Combine(this.inverterEmaPath, "[PUBLIC][ELEQ][INV][POWERLINE]TYPE.ema");

                    pointD.X = 32d;
                    pointD.Y = 280d;

                    if (File.Exists(emaMacroPath) == false)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                        return responseResult;
                    }

                    try
                    {
                        windowMacro.Open(emaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = powerDpType == PowerDpType.PDB ? 1 : 0;

                        foreach (Page pageItem in
                        insertedObjects.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - SIEMENS DCLINK MODULE" ||
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "INVERTER - POWER REGENERATIVE UNIT")
                        )
                        {
                            insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                        return responseResult;
                    }

                    // remove

                    List<long> objectIds = new List<long>();

                    var invbkPage = this.targetProject.Pages.Where(p =>
                        ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - TRANSFORMER 2").FirstOrDefault();


                    if (invbkPage != null)
                    {

                        foreach (PlaceHolder holderItem in invbkPage.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "INVBK"))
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

                } // siense


            } // using

            responseResult.Success = true;
            responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료";

            return responseResult;
        }
    }

}
