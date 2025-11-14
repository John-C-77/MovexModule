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
using System.Text.RegularExpressions;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {

        public ResponseModel InsertWindowMacroSafetyRelay(string itemModel = "SICK")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.safetyEmaPath, $"[OVERSEAS][ELEQ][SAF][{itemModel}][SFR]TYPE.ema");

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

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "SAFETY - RELAY").FirstOrDefault();

                    if (pageItem != null)
                    {
                        insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "SAFETY - RELAY " + "페이지를 찾을수없음";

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

        public ResponseModel InsertWindowMacorSafetyEmergency(InstallSiteType installSiteType,   int itemQty, ForkType forkType, TravelType travelType,  string itemModel = "SICK")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            if (itemQty <= 0)
            {
                responseResult.Success = false;
                responseResult.Message = "emo 수량: " + itemQty + " 오류";

                return responseResult;
            }


            itemModel = installSiteType == InstallSiteType.DOMESTIC ? "GENERAL" : itemModel;

            string emaMacroPath = Path.Combine(this.safetyEmaPath,  installSiteType.ConvertString() + "[ELEQ][SAF]" + $"[{itemModel}][EMO]TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }



            itemQty = itemQty > 6 ? 6 : itemQty;

            using (new LockingStep())
            {
                WindowMacro windowMacro = new WindowMacro();

                Insert insert = new Insert();

                PointD pointD = new PointD(60d, 264d);

                PlaceHolder holderItem = null;


                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "SAFETY - EMERGENCY SWITCH").FirstOrDefault();

                    if (pageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "SAFETY - EMERGENCY SWITCH " + "페이지를 찾을수없음";

                        return responseResult;
                    }


                    insert.WindowMacro(windowMacro, windowMacro.RepresentationType, itemQty - 1, pageItem, pointD, Insert.MoveKind.Absolute);


                    // 
                    if(installSiteType == InstallSiteType.DOMESTIC && (forkType == ForkType.FORK2 || travelType == TravelType.TRAV2))
                    {
                        emaMacroPath = Path.Combine(this.safetyEmaPath, "[DOMESTIC][ELEQ][SAF][GENERAL][SHUNT]TYPE.ema");

                        if (File.Exists(emaMacroPath) == false)
                        {
                            responseResult.Success = false;
                            responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                            return responseResult;
                        }

                        windowMacro.Open(emaMacroPath, this.targetProject);
                        windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                        windowMacro.Variant = (forkType == ForkType.FORK2 && travelType == TravelType.TRAV2) ? 1 : 0;

                        pointD.X = 288d;
                        pointD.Y = 176d;

                        holderItem =insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
                            .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "SHUNT").FirstOrDefault();


                        if (holderItem != null)
                        {
                            if (forkType != ForkType.FORK2 && travelType == TravelType.TRAV2)
                            {
                                holderItem.ApplyRecord("TRAV2");

                            }
                            else if (forkType == ForkType.FORK2 && travelType != TravelType.TRAV2)
                            {
                                holderItem.ApplyRecord("FORK2");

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
            }

            // OK

            responseResult.Success = true;
            responseResult.Message = emaMacroPath + "윈도우 매크로 삽입 완료";

            return responseResult;
        }

        public ResponseModel InsertWindowMacroSafetyReset(string itemModel = "SICK")
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.safetyEmaPath, $"[OVERSEAS][ELEQ][SAF][{itemModel}][RESET]TYPE.ema");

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

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "SAFETY - RESET").FirstOrDefault();

                    if (pageItem != null)
                    {
                        insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute);
                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "SAFETY - RESET " + "페이지를 찾을수없음";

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
