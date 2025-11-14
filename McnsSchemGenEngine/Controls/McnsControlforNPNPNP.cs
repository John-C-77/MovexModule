using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.Graphics;
using McnsSchemGenEngine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        public ResponseModel ApplyNpnPnpSensorOption(SensorOutputType sensorOutputType)
        {
            ResponseModel responseResult = new ResponseModel();

            

            string recordValueName = sensorOutputType.ToString();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            using (new LockingStep())
            {
                // 1.

                DMObjectsFinder finder = new DMObjectsFinder(this.targetProject);

                PlaceHolder[] placeHolders = finder.GetPlaceholdersWithFilterScheme(null);


                foreach ( PlaceHolder placeHolder in placeHolders.Where(p => p.Name == "PLC-TYPE"))
                {
                    if (placeHolder.GetRecordNames().Contains(recordValueName) == true)
                    {
                        placeHolder.ApplyRecord(recordValueName);
                    }
                }






                if (sensorOutputType == SensorOutputType.PNP)
                {
                    // 2.

                    try
                    {
                        string intName = string.Empty;

                        foreach (var holderItem in placeHolders.Where(p => p.Name == "AUX-C_CONTROL"))
                        {

                            foreach (var intItem in holderItem.AssignedObjects.Where(p => p is InterruptionPoint).Select(n => n as InterruptionPoint))
                            {
                                intName = intItem.Name;

                                intItem.Name = intName.EndsWith(".N") ? intName.Replace(".N", ".P") : intName;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = " pnp 인터럽트 지정 오류";

                        return responseResult;
                    }
                }

                if (sensorOutputType == SensorOutputType.NPN)
                {
                    // 3.
                    try
                    {
                        foreach (var holderItem in placeHolders.Where(p => p.Name == "LIM-S_CONTROL"))
                        {
                           
                            foreach (Placement movItem in holderItem.AssignedObjects.Where(p => p is Placement))
                            {

                                if (movItem.IsPlaced == true)
                                {
                                    var test = movItem.Location;

                                    test.X += 12;

                                    movItem.Location = test;
                                }

                            }
                        }
                    }

                    catch (Exception ex)
                    {
                        responseResult.Success = false;
                        responseResult.Message = "pnp 센서 이동 오류";

                        return responseResult;
                    }

                }
            }

            responseResult.Success = true;
            responseResult.Message = recordValueName + " npn pnp 옵션 적용 완료";
            return responseResult;

        }


    }
}
