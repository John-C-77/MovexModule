using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.Graphics;
using McnsSchemGenEngine.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {

        public ResponseModel ApplyPartsName(DataTable partsTable)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            var partsList = new List<PartsInfo>();

            try
            {

                foreach (DataRow item in partsTable.Rows)
                {

                    partsList.Add(new PartsInfo()
                    {
                        FunctionName = item.Field<string>("Function") ?? string.Empty,
                        Mccb = item.Field<string>("Mccb") ?? string.Empty,
                        NoiseFiler = item.Field<string>("NoiseFilter") ?? string.Empty,
                        LineChoke = item.Field<string>("LineChoke") ?? string.Empty,
                        Inverter = item.Field<string>("Inverter") ?? string.Empty,
                        Cable = item.Field<string>("Cable") ?? string.Empty,
                        Wire = item.Field<string>("Wire") ?? string.Empty,
                        Shunt = item.Field<string>("Shunt") ?? string.Empty,
                        Terminal = item.Field<string>("Terminal") ?? string.Empty,
                    });

                }


            }
            catch(Exception ex) 
            {
                responseResult.Success = false;
                responseResult.Message = "부품 지정 테이블 오류 " + ex.Message;

                return responseResult;
            }

            //

            using(new LockingStep())
            {
                try
                {                  

                    var dmObjectsFinder = new DMObjectsFinder(this.targetProject);

                    var placeHolders = dmObjectsFinder.GetPlaceholdersWithFilterScheme(null);

                    foreach (var functionItem in partsList)
                    {                       
                        var filteredHolders = placeHolders.Where(p => p.Page.Properties.DESIGNATION_PLANT.ToString(Eplan.EplApi.Base.ISOCode.Language.L___, string.Empty) == functionItem.FunctionName).ToArray();

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "CB_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Mccb);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "CHOKE_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.LineChoke);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p=>p.Name == "NF_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.NoiseFiler);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "INVERTER_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Inverter);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "SHUNT_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Shunt);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "TB_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Terminal);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "CABLE_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Cable);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }

                        foreach (var holderItem in filteredHolders.Where(p => p.Name == "WIRE_PART"))
                        {
                            holderItem.AddRecord(PlaceholderValueName);
                            holderItem.set_Value(PlaceholderValueName, "PART", functionItem.Wire);

                            holderItem.ApplyRecord(PlaceholderValueName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = " 부붐 지정 오류";

                    return responseResult;
                }
            }


            //

            responseResult.Success = true;
            responseResult.Message = " 부품 지정 완료";
            return responseResult;
        }


    }
}
