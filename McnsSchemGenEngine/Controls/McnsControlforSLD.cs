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

        public ResponseModel InsertSLDPageMacro(InstallSiteType installSite, InverterMakerType inverterMaker, InverterType inverterType, ControllerType controller)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            string empMacroPath = Path.Combine(this.sldEmpPath,


                inverterMaker == InverterMakerType.SIEMENS ? $"{installSite.ConvertString()}[SLD]{inverterMaker.ConvertString()}[DCLINK]TYPE.emp" :
                $"{installSite.ConvertString()}[SLD]{inverterMaker.ConvertString()}{inverterType.ConvertString()}TYPE.emp");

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

                Page[] pages = null;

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
                    pages = (insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None)).Select(p => p as Page).ToArray();


                    foreach (Page pageItem in pages)
                    {
                        foreach (var holderItem in pageItem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DIO" || k.Name == "RIO"))
                        {
                            if (holderItem.GetRecordNames().Contains(controller.GeStringForPlaceHolder()) == true)
                            {
                                holderItem.ApplyRecord(controller.GeStringForPlaceHolder());
                            }
                        }
                    }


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
