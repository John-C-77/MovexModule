

using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.HEServices;
using McnsSchemGenEngine.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Controls
{
    public  partial class McnsControl
    {

        public ResponseModel InsertOptionCCTV()
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {

                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
     

                }

            string emaMacroPath = Path.Combine(this.optoinEmaPath, "[PUBLIC][OPTION][GENERAL][CCTV]TYPE.ema");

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

                try
                {
                    windowMacro.Open(emaMacroPath, this.targetProject);

                    //

                    Page mpPageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SMPS"
                    && p.Properties.DESIGNATION_PLANT == "ELEQ"
                    && p.Properties.DESIGNATION_LOCATION == "MP"
                    && p.Properties.DESIGNATION_DOCTYPE == "POW").FirstOrDefault();

                    if (mpPageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "=ELEQ+MP&POW  AC POWER - SMPS " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    pointD.X = 204d;
                    pointD.Y = 216;

                    insert.WindowMacro(windowMacro, WindowMacro.Enums.RepresentationType.MultiLine, 0, mpPageItem, pointD, Insert.MoveKind.Absolute);


                    //
                    Page sbPageItem = this.targetProject.Pages.Where(p => ((MultiLangString)p.Properties.PAGE_NOMINATIOMN).GetStringToDisplay(ISOCode.Language.L___) == "AC POWER - SMPS"
                    && p.Properties.DESIGNATION_PLANT == "ELEQ"
                    && p.Properties.DESIGNATION_LOCATION == "SB"
                    && p.Properties.DESIGNATION_DOCTYPE == "POW").FirstOrDefault();

                    if (sbPageItem == null)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "=ELEQ+SB&POW  AC POWER - SMPS " + "페이지를 찾을수없음";

                        return responseResult;
                    }

                    pointD.X = 156d;
                    pointD.Y = 156d;

                    insert.WindowMacro(windowMacro, WindowMacro.Enums.RepresentationType.MultiLine, 1, sbPageItem, pointD, Insert.MoveKind.Absolute);


                    //
                    PagePropertyList pList = new PagePropertyList();

                    pList.DESIGNATION_PLANT = "ELEQ";
                    pList.DESIGNATION_LOCATION = "SB";
                    pList.DESIGNATION_DOCTYPE = "CTR";
                    pList.PAGE_COUNTER = 21;

                    Page newPage = new Page(this.targetProject, DocumentTypeManager.DocumentType.Circuit, pList);

                    newPage.Properties.PAGE_NOMINATIOMN = "AC POWER – CCTV";

                    pointD.X = 32d;
                    pointD.Y = 280d;

                    insert.WindowMacro(windowMacro, WindowMacro.Enums.RepresentationType.MultiLine, 2, newPage, pointD, Insert.MoveKind.Absolute);

                }
                catch (Exception ex)
                {

                    responseResult.Success = false;
                    responseResult.Message = ex.Message + " " + emaMacroPath + " 윈도우 매크로 삽입 오류";

                    return responseResult;
                }
            }

            responseResult.Success = true;
            responseResult.Message = " CCTV OPTION 회로 생성 완료";
            return responseResult;

        }
    }
}
