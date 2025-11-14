using McnsSchemGenEngine.Models;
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
using System.IO;


namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="liftLimitPart">리프트 리밋 부품</param>
        /// <param name="TravelLimitPart">트랠벌 리밋 부붐</param>
        /// <param name="mainCBPart">ㅞ인씹이부품</param>
        /// <param name="mainCablePart">메인 케이브ㅡㄹ 부붑</param>
        /// <returns></returns>
        public ResponseModel ApplyGlobalPartsVariable(string liftLimitPart, string travelLimitPart, string mainCBPart, string mainCablePart)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);

                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "LIFT_LIMIT"))
                {
                    placeHolder.AddRecord(PlaceholderValueName);
                    placeHolder.set_Value(PlaceholderValueName, "PART", liftLimitPart);

                    placeHolder.ApplyRecord(PlaceholderValueName);
                }

                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "TRAVEL_LIMIT"))
                {
                    placeHolder.AddRecord(PlaceholderValueName);
                    placeHolder.set_Value(PlaceholderValueName, "PART", travelLimitPart);

                    placeHolder.ApplyRecord(PlaceholderValueName);
                }

                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "MAIN_CB_PART"))
                {
                    placeHolder.AddRecord(PlaceholderValueName);
                    placeHolder.set_Value(PlaceholderValueName, "PART", mainCBPart);

                    placeHolder.ApplyRecord(PlaceholderValueName);
                }

                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "MAIN_CABLE_PART"))
                {
                    placeHolder.AddRecord(PlaceholderValueName);
                    placeHolder.set_Value(PlaceholderValueName, "PART", mainCablePart);

                    placeHolder.ApplyRecord(PlaceholderValueName);
                }

            }

            responseResult.Success = true;
            responseResult.Message = " 전역 부품 지정 완료 값설정 완료";
            return responseResult;
        }

        public ResponseModel ApplyCBMakerlaceHolder(InstallSiteType installSiteType, CBMakerType cbMakerType)
        {
            ResponseModel responseResult = new ResponseModel();

            string recordValueName = installSiteType.ToString() + " " + cbMakerType.ToString();


            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);


                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "CB MAKER"))
                {
                    if (placeHolder.GetRecordNames().Contains(recordValueName) == true)
                    {
                        placeHolder.ApplyRecord(recordValueName);
                    }
                }
            }

            responseResult.Success = true;
            responseResult.Message = recordValueName + " CB MAKER 위치지정 객체 값설정 완료";
            return responseResult;

        }

        public ResponseModel ApplySMPSMMakerlaceHolder(SMPSMakerType smpsMakerType)
        {
            ResponseModel responseResult = new ResponseModel();

            string recordValueName = smpsMakerType.ToString();


            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);


                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "SMPS MAKER"))
                {
                    if (placeHolder.GetRecordNames().Contains(recordValueName) == true)
                    {
                        placeHolder.ApplyRecord(recordValueName);
                    }
                }
            }

            responseResult.Success = true;
            responseResult.Message = recordValueName + " SMPS MAKER 위치지정 객체 값설정 완료";
            return responseResult;

        }

        public ResponseModel ApplyWirePlaceHolder(InstallSiteType installSiteType)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);


                foreach (PlaceHolder placeHolder in placeHolders.Where(p=>p.Name == "WIRE"))
                {
                    if (placeHolder.GetRecordNames().Contains(installSiteType.ToString()) == true)
                    {
                        placeHolder.ApplyRecord(installSiteType.ToString());
                    }
                }
            }

            responseResult.Success = true;
            responseResult.Message = installSiteType.ToString() +  " Wire 위치지정 객체 값설정 완료";
            return responseResult;

        }

        public ResponseModel ApplyCableMMakerlaceHolder(InstallSiteType installSiteType, CableMakerType cableMakerType)
        {
            ResponseModel responseResult = new ResponseModel();

            string recordValueName = installSiteType.ToString() + " " + cableMakerType.ToString();



            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);


                foreach (PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "CABLE MAKER"))
                {
                    if (placeHolder.GetRecordNames().Contains(recordValueName) == true)
                    {
                        placeHolder.ApplyRecord(recordValueName);
                    }
                }
            }

            responseResult.Success = true;
            responseResult.Message = recordValueName + " Cable MAKER 위치지정 객체 값설정 완료";
            return responseResult;

        }

        public ResponseModel InsertPlcIOSwitchWindowMacro(InstallSiteType installSiteType, ControllerType controllerType, int emoQty)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            if (emoQty <= 0)
            {
                responseResult.Success = false;
                responseResult.Message = "emo 수량: " + emoQty + " 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.plcEmaPath, $"{installSiteType.ConvertString()}[ELEQ][PLC][SWITCH]TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            emoQty = emoQty > 6 ? 6 : emoQty;

            using (new LockingStep())
            {
                WindowMacro windowMacro = new WindowMacro();

                Insert insert = new Insert();

                PointD pointD = new PointD();

                PlaceHolder holderItem = null;

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "PLC I/O - SWITCH").FirstOrDefault();

                    if (pageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "PLC I/O - SWITCH " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    pointD.X = 44d;
                    pointD.Y = 256d;

                    holderItem = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, (emoQty - 1), pageItem, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI").FirstOrDefault();

                    if (holderItem != null)
                    {
                        if (holderItem .GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                        {
                            holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                        }
                    }

                }

                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message =  ex.Message + " " + emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

            }



            responseResult.Success = true;
            responseResult.Message = installSiteType.ToString() + " PLC I/O 스위치 매크로 삽입 완료";
            return responseResult;
        }

        public ResponseModel SetProjectProperty(string propertyName, string propertyValue, int protertyIndex = 0)
        {

            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            //try
            //{
            //    CommandLineInterpreter interpreter = new CommandLineInterpreter();
            //    ActionCallingContext oActionCallingContext = new ActionCallingContext();


            //    oActionCallingContext = new ActionCallingContext();

            //    oActionCallingContext.AddParameter("PropertyIdentName", propertyName);
            //    oActionCallingContext.AddParameter("PropertyIndex", protertyIndex.ToString());
            //    oActionCallingContext.AddParameter("PropertyValue", propertyValue);
            //    interpreter.Execute("XEsSetProjectPropertyAction", oActionCallingContext);

            //}

            try
            {
                using (new LockingStep())
                {
                    this.targetProject.SmartLock();


                    this.targetProject.Properties[propertyName][protertyIndex].Set(propertyValue);
                }
            }
            catch (Exception ex)
            {

                responseResult.Success = false;
                responseResult.Message = $"속성:{propertyName} 의 값:{propertyValue} 프로젝트 속성 지정 오류" + ex.Message;

                return responseResult;

            }


            responseResult.Success = true;
            responseResult.Message = $"속성:{propertyName} 의 값:{propertyValue} 프로젝트 속성 설정 완료";
            return responseResult;
        }

        public ResponseModel GenerateReport()
        {

            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            try
            {
                CommandLineInterpreter interpreter = new CommandLineInterpreter();
                ActionCallingContext oActionCallingContext = new ActionCallingContext();


                oActionCallingContext.AddParameter("TYPE", "PROJECT");
                oActionCallingContext.AddParameter("PROJECTNAME", this.targetProject.ProjectLinkFilePath);
                interpreter.Execute("reports", oActionCallingContext);

            }
            catch (Exception ex)
            {

                responseResult.Success = false;
                responseResult.Message = $"프로젝트 보고서 생성 오류" + ex.Message;

                return responseResult;

            }


            responseResult.Success = true;
            responseResult.Message = $"프로젝트 보고서 생성 완료";
            return responseResult;
        }

        public ResponseModel InsertPlcTowerLampWindowMacro(ControllerType controllerType, TowerLampType towerLampType)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }


            if (towerLampType == TowerLampType.ETC)
            {
                responseResult.Success = false;
                responseResult.Message = "타워램프 종류선택 에러" + towerLampType.ToString();

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.plcEmaPath, 
                towerLampType == TowerLampType.COLOR3? "[PUBLIC][ELEQ][PLC][TOWERLAMP][3COLOR]TYPE.ema" : "[PUBLIC][ELEQ][PLC][TOWERLAMP][4COLOR]TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            using (new LockingStep())
            {
                WindowMacro windowMacro = new WindowMacro();

                Insert insert = new Insert();

                PointD pointD = new PointD();

                PlaceHolder[] holderItems = null;

                PlaceHolder holderItem = null;

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "PLC I/O - TOWERLAMP").FirstOrDefault();

                    if (pageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "PLC I/O - SWITCH " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    pointD.X = 28;
                    pointD.Y = 96;

                    holderItems = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                    //

                    StorableObject[] assingItems = null;

                    if (controllerType  == ControllerType.MICOM)
                    {
                        if (holderItems.Any(p => p.Name == "MICOM"))
                        {
                            holderItem = holderItems.First(p => p.Name == "MICOM");
                        }
                    }
                    else
                    {
                        if (holderItems.Any(p => p.Name == "PLC"))
                        {
                            holderItem = holderItems.First(p => p.Name == "PLC");
                        }
                    }

                    if (holderItem != null)
                    {
                        assingItems = holderItem.AssignedObjects.Where(p => p is Placement).ToArray();

                        List<long> objectIds = new List<long>();

                        foreach (Placement assignItem in assingItems)
                        {
                            objectIds.Add(assignItem.ObjectIdentifier);
                        }

                        foreach (var id in objectIds)
                        {
                            (assingItems.Where(p => p.ObjectIdentifier == id).First() as Placement).Remove();
                        }

                    }


                    //

                    if (holderItems.Any(p=> p.Name == "DO"))
                    {
                        holderItem = holderItems.First(p => p.Name == "DO");

                        if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                        {
                            holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                        }
                    }

                }

                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message + " " + emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

            }

            responseResult.Success = true;
            responseResult.Message = towerLampType.ToString() + " PLC I/O 타워램프 매크로 삽입 완료";
            return responseResult;
        }
    }
}
