using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.HEServices;
using McnsSchemGenEngine.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        public ResponseModel InsertMaintenanceOption(bool selectedColdOption)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.mCageEmpPath, "[PUBLIC][MCAG][GENERAL]TYPE.emp");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            using(new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();
                Insert insert = new Insert();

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
                    insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }
            }


            // cold option

            if(selectedColdOption == true)
            {
                empMacroPath = Path.Combine(this.mCageEmpPath, "[PUBLIC][MCAG][COLD]TYPE.emp");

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
                        insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);

                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = ex.Message;
                        return responseResult;
                    }
                }
            }



            // OK

            responseResult.Success = true;
            responseResult.Message = "메인터넌스 케이지 옵션 삽입 완료" + Environment.NewLine;

            return responseResult;

        }

        public ResponseModel InsertColdStorageOption(InstallSiteType installSiteType, ControllerType controllerType)
        {
            ResponseModel responseResult = new ResponseModel();


            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            //

            switch (installSiteType)
            {
                case InstallSiteType.OVERSEAS:
                    responseResult = this.InsertColdStorageOptionForOverseas(installSiteType, controllerType);
                    break;


                case InstallSiteType.DOMESTIC:
                    responseResult = this.InsertColdStorageOptionForDomestic(installSiteType, controllerType);

                    break;


                default:
                    responseResult = this.InsertColdStorageOptionForOverseas(installSiteType, controllerType);

                    break;

            }

            if (responseResult.Success == false)
            {
                return responseResult;
            }
            // OK

            responseResult.Success = true;
            responseResult.Message = "냉동창고 옵션 삽입 완료" + Environment.NewLine;

            return responseResult;
        }

        private ResponseModel InsertColdStorageOptionForOverseas(InstallSiteType installSiteType, ControllerType controllerType)
        {

            ResponseModel responseResult = new ResponseModel();


            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            // page macro

            string empMacroPath = Path.Combine(this.acpowerEmpPath, "[OVERSEAS][ELEQ][COLD]TYPE.emp");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            // window macro 1
            string emaMacroPath1 = Path.Combine(this.powerEmaPath, "[OVERSEAS][ELEQ][POW][CARRIAGE][HEATER]COLD_OPTION.ema");

            if (File.Exists(emaMacroPath1) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath1 + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            // window macro 2
            string emaMacroPath2 = Path.Combine(this.powerEmaPath, "[OVERSEAS][ELEQ][PLC][HANDTOUCH][EMO-N]COLD_OPTION.ema");

            if (File.Exists(emaMacroPath2) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath2 + " 윈도우 매크로가 존재하지 않음";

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

                // placeholder

                foreach (Page pageItem in insertedObjects.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - COLD STORAGE (HAND TOUCH)"))
                {
                    foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI"))
                    {
                        if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                        {
                            holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                        }
                    }
                }

                // in ma 1
                var smpsPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SMPS" 
                    && p.Properties.DESIGNATION_PLANT == "ELEQ"
                    && p.Properties.DESIGNATION_LOCATION == "SB"
                    && p.Properties.DESIGNATION_DOCTYPE == "POW").FirstOrDefault();

                if (smpsPage == null)
                {
                    responseResult.Success = false;
                    responseResult.Message = " =ELEQ+SB&POW AC POWER - SMPS 페이지가 존재하지 않음";

                    return responseResult;
                }

                try
                {
                    windowMacro.Open(emaMacroPath1, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                    pointD.X = 248d;
                    pointD.Y = 280d;

                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, 0, smpsPage, pointD, Insert.MoveKind.Absolute);

                    
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath1 + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }


                // in ma 2
                var plcSwitchPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "PLC I/O - SWITCH").FirstOrDefault();

                if (plcSwitchPage == null)
                {
                    responseResult.Success = false;
                    responseResult.Message = " PLC I/O - SWITCH 페이지가 존재하지 않음";

                    return responseResult;
                }

                try
                {
                    windowMacro.Open(emaMacroPath2, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                    pointD.X = 320d;
                    pointD.Y = 272d;

                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, 0, plcSwitchPage, pointD, Insert.MoveKind.Absolute);

                    
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath2 + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

                // delete fan page

                var fanPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - FAN").FirstOrDefault();

                if (fanPage != null)
                {
                    try
                    {
                        fanPage.Remove();
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = ex.Message + " DC POWER - FAN  페이지 삭제 오류";

                        return responseResult;
                    }
                }
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = empMacroPath + " 해외용 냉동창고 페이지 매크로 삽입 완료" + Environment.NewLine;

            return responseResult;


        }

        private ResponseModel InsertColdStorageOptionForDomestic(InstallSiteType installSiteType, ControllerType controllerType)
        {

            ResponseModel responseResult = new ResponseModel();


            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            // page macro

            string empMacroPath = Path.Combine(this.acpowerEmpPath, "[DOMESTIC][ELEQ][COLD]TYPE.emp");

            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            // window macro 1
            string emaMacroPath1 = Path.Combine(this.powerEmaPath, "[DOMESTIC][ELEQ][POW][CARRIAGE][HEATER]COLD_OPTION.ema");

            if (File.Exists(emaMacroPath1) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath1 + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            // window macro 2
            string emaMacroPath2 = Path.Combine(this.powerEmaPath, "[DOMESTIC][ELEQ][PLC][HANDTOUCH][EMO-N]COLD_OPTION.ema");

            if (File.Exists(emaMacroPath2) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath2 + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            // window macro 3
            string emaMacroPath3 = Path.Combine(this.powerEmaPath, "[DOMESTIC][ELEQ][SAF][HANDTOUCH][EMO-P]COLD_OPTION.ema");

            if (File.Exists(emaMacroPath3) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath3 + " 윈도우 매크로가 존재하지 않음";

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

                // placeholder

                foreach (Page pageItem in insertedObjects.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - COLD STORAGE (HAND TOUCH)"))
                {
                    foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI"))
                    {
                        if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                        {
                            holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                        }
                    }
                }

                // in ma 1
                var smpsPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SMPS"
                    && p.Properties.DESIGNATION_PLANT == "ELEQ"
                    && p.Properties.DESIGNATION_LOCATION == "SB"
                    && p.Properties.DESIGNATION_DOCTYPE == "POW").FirstOrDefault();

                if (smpsPage == null)
                {
                    responseResult.Success = false;
                    responseResult.Message = " AC POWER - SMPS 페이지가 존재하지 않음";

                    return responseResult;
                }

                try
                {
                    windowMacro.Open(emaMacroPath1, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                    pointD.X = 248d;
                    pointD.Y = 280d;

                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, 0, smpsPage, pointD, Insert.MoveKind.Absolute);

                    
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath1 + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }


                // in ma 2
                var plcSwitchPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "PLC I/O - SWITCH").FirstOrDefault();

                if (plcSwitchPage == null)
                {
                    responseResult.Success = false;
                    responseResult.Message = " PLC I/O - SWITCH 페이지가 존재하지 않음";

                    return responseResult;
                }

                try
                {
                    windowMacro.Open(emaMacroPath2, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                    pointD.X = 320d;
                    pointD.Y = 272d;

                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, 0, plcSwitchPage, pointD, Insert.MoveKind.Absolute);

                    
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath2 + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

                // in ma 3
                var emoSwitchPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "SAFETY - EMERGENCY SWITCH").FirstOrDefault();

                if (emoSwitchPage == null)
                {
                    responseResult.Success = false;
                    responseResult.Message = " SAFETY - EMERGENCY SWITCH 페이지가 존재하지 않음";

                    return responseResult;
                }

                try
                {
                    windowMacro.Open(emaMacroPath3, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;

                    pointD.X = 332d;
                    pointD.Y = 280d;

                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, 0, emoSwitchPage, pointD, Insert.MoveKind.Absolute);

                    
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath3 + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }

                // delete fan page

                var fanPage = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN)
                .GetStringToDisplay(ISOCode.Language.L___) == "DC POWER – FAN").FirstOrDefault();

                if (fanPage != null)
                {
                    try
                    {
                        fanPage.Remove();
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = ex.Message + " DC POWER – FAN  페이지 삭제 오류";

                        return responseResult;
                    }
                }
            }


            // OK

            responseResult.Success = true;
            responseResult.Message = empMacroPath + " 국내용 냉동창고 페이지 매크로 삽입 완료" + Environment.NewLine;

            return responseResult;


        }

    }
}
