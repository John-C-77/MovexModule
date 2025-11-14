using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.HEServices;
using McnsSchemGenEngine.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Eplan.EplApi.DataModel.Graphics;
using System.Data;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        public ResponseModel InsertWindowMacorHMI(string hmiModel = "PROFACE")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.controlEmaPath, $"[PUBLIC][ELEQ][CTR][{hmiModel}][HMI]TYPE.ema");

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

                PointD pointD = new PointD(32d, 280d);

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - HMI").FirstOrDefault();

                    if (pageItem != null)
                    {
                        insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "DC POWER - HMI " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = emaMacroPath + "윈도우 매크로 삽입 완료";

            return responseResult;
        }

        public ResponseModel InsertWindowMacorHub(string hubModel = "PHOENIX")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.controlEmaPath, $"[PUBLIC][ELEQ][CTR][{hubModel}][HUB]TYPE.ema");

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

                PointD pointD = new PointD(32d, 280d);

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - HUB").FirstOrDefault();

                    if (pageItem != null)
                    {
                        insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "DC POWER - HUB " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = emaMacroPath + "윈도우 매크로 삽입 완료";

            return responseResult;
        }

        public ResponseModel InsertWindowMacorOPT(InstallSiteType installSiteType, ControllerType controllerType, DataTable cardTable, SensorOutputType sensorOutputType, string optModel = "P+F")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.controlEmaPath, $"[PUBLIC][ELEQ][CTR][{optModel}][OPT]TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            string[] cardDts = { "KE2", "KE8", "KE4" };


            bool isRamainOption = false;


            try
            {
                isRamainOption = cardTable.AsEnumerable().Where(p => cardDts.Contains(p.Field<string>("DT"))).Where(n => n.Field<bool>("IFB2") == true).Any();
            }
            catch (Exception ex)
            {
                responseResult.Success = false;
                responseResult.Message = ex.Message + " PLC 카드 데이터 오류";

                return responseResult;
            }


            using (new LockingStep())
            {
                WindowMacro windowMacro = new WindowMacro();

                Insert insert = new Insert();

                PointD pointD = new PointD(32d, 280d);

                StorableObject[] assingItems = null;

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = sensorOutputType == SensorOutputType.NPN ? 0 : 1;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - OPT").FirstOrDefault();

                    if (pageItem != null)
                    {
                        

                        var holderItmes = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
                            .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder);

                        foreach (var holderItem in holderItmes.Where(k => k.Name == "DI"))
                        {
                            if (holderItem.GetRecordNames().Contains(controllerType.GeStringForPlaceHolder()) == true)
                            {
                                holderItem.ApplyRecord(controllerType.GeStringForPlaceHolder());
                            }
                        }

                        // remove

                        if (isRamainOption == false)
                        {
                            foreach (var holderItem in holderItmes.Where(k => k.Name == "IFB"))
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
                        }


                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "DC POWER - OPT " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = emaMacroPath + "윈도우 매크로 삽입 완료";

            return responseResult;
        }
    }

}

