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
        public ResponseModel InsertSystemEmpMacro(SensorOutputType sensorOutputType, ControllerType controllerType, ControlVoltageType controlVoltageType, InstallSiteType installSiteType)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.systemEmpPath,
                sensorOutputType == SensorOutputType.NPN ? "[PUBLIC][ELEQ][HOKUYO][8BIT][NPN]DMS-HB1-N_TYPE.emp" :
                "[PUBLIC][ELEQ][HOKUYO][8BIT][PNP]DMS-HB1-P_TYPE.emp");


            if (File.Exists(empMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = empMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            //

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                WindowMacro windowMacro = new WindowMacro();
                PointD pointD = new PointD(48d, 172d);


                Insert insert = new Insert();

                Page[] insertedObjects = null;

                PlaceHolder holderObject = null;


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

                foreach (Page pageItem in insertedObjects)
                {
                    foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI" || k.Name == "DO"))
                    {
                        if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                        {
                            holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                        }
                    }
                }

                // 

                if(installSiteType == InstallSiteType.DOMESTIC)
                {

                    responseResult.Success = true;
                    responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료";

                    return responseResult;
                }

                // insert window macko - tr

                string trMacroPath =
                    Path.Combine(this.powerEmaPath,
                controlVoltageType == ControlVoltageType.V120 ? "[OVERSEAS][ELEQ][POW][TR][120V]TYPE.ema" :
                "[OVERSEAS][ELEQ][POW][TR][220V]TYPE.ema");


                if (File.Exists(trMacroPath) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = trMacroPath + " 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }


                try
                {
                    windowMacro.Open(trMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    // tr1
                    Page pageItem1 = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - TRANSFORMER 1").FirstOrDefault();

                    if (pageItem1 == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "AC POWER - TRANSFORMER 1" + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    holderObject = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem1, pointD, Insert.MoveKind.Absolute)
                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "TR").FirstOrDefault(); 


                    if (holderObject != null)
                    {
                        holderObject.ApplyRecord("TR1");
                    }

                    // tr2

                    Page pageItem2 = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - TRANSFORMER 2").FirstOrDefault();

                    if (pageItem2 == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "AC POWER - TRANSFORMER 2" + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    holderObject = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem2, pointD, Insert.MoveKind.Absolute)
                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "TR").FirstOrDefault();

                    if (holderObject != null)
                    {
                        holderObject.ApplyRecord("TR2");
                    }
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = trMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }
            } // using 



            // OK

            responseResult.Success = true;
            responseResult.Message = empMacroPath + "페이지 매크로 삽입 완료" + Environment.NewLine;

            return responseResult;

        }

    }
}
