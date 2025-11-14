using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.DataModel.MasterData;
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
        public ResponseModel InsertWindowMacorFluorenscentLamp(FluorescentType fluorescentType, InstallSiteType installSiteType, ControlVoltageType controlVoltageType)        
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string emaMacroPath = Path.Combine(this.powerEmaPath, installSiteType.ConvertString() + "[ELEQ][POW]" + fluorescentType.ConvertString() + "[FLUORESCENT]LAMP_TYPE.ema");

            if (File.Exists(emaMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = emaMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            using(new LockingStep())
            {
                WindowMacro windowMacro = new WindowMacro();

                Insert insert = new Insert();

                PlaceHolder holderItem = null;

                PointD pointD = new PointD(32d, 280d);

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);
                    windowMacro.RepresentationType = WindowMacro.Enums.RepresentationType.MultiLine;
                    windowMacro.Variant = 0;

                    Page pageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - FLUORESCENT LAMP").FirstOrDefault();

                    if (pageItem != null)
                    {
                        holderItem = insert.WindowMacro(windowMacro, windowMacro.RepresentationType, windowMacro.Variant, pageItem, pointD, Insert.MoveKind.Absolute)
                            .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "VOLTAGE").FirstOrDefault();
                        
                        if (holderItem != null)
                        {
                            holderItem.ApplyRecord(controlVoltageType.ConvertVoltageString());
                        }
                    }
                    else
                    {
                        responseResult.Success = false;
                        responseResult.Message = "AC POWER - FLUORESCENT LAMP " + "페이지를 찾을수없음";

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
