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

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {

        public ResponseModel InsertWindowMacorFan(int fanQty)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            if (fanQty <= 0)
            {
                responseResult.Success = false;
                responseResult.Message = "fan 수량: " + fanQty + " 오류";

                return responseResult;
            }


            string emaMacroPath = Path.Combine(this.powerEmaPath, "[PUBLIC][ELEQ][POW][GENERAL][FAN]TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            fanQty = fanQty > 10 ? 10 : fanQty;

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

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "DC POWER - FAN").FirstOrDefault();

                    if (pageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "DC POWER - FAN " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    pointD.X = 32d;
                    pointD.Y = 280d;

                    for (int i = 0; i < fanQty; i++)
                    {
                        holderItem = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k=> k.Name == "FAN_PW").FirstOrDefault();

                        if (i == 4)
                        {
                            pointD.X = 32d;
                            pointD.Y = 152d;
                        }
                        else
                        {
                            pointD.X += 72d;
                        }

                        

                        holderItem.AddRecord(PlaceholderValueName);
                        holderItem.set_Value(PlaceholderValueName, "COUNT", (i + 1).ToString());
                        holderItem.ApplyRecord(PlaceholderValueName);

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
