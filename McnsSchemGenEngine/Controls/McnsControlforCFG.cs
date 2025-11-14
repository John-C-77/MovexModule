using Eplan.EplApi.DataModel;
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

        public ResponseModel InsertCfgPageMacro(InverterMakerType inverterMaker, ControllerType controller)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.cfgEmpPath, $"[PUBLIC][CFG]{inverterMaker.ConvertString()}{controller.ConvertString()}TYPE.emp");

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
                    responseResult.Message = ex.Message + "  " + empMacroPath + "오류";
                    return responseResult;
                }

                try
                {
                    insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message + "  " + empMacroPath + "오류";
                    return responseResult;
                }
            }

            responseResult.Success = true;
            responseResult.Message = " CCTV OPTION 회로 생성 완료";
            return responseResult;
        }

    }
}
