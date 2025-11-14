using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using McnsSchemGenEngine.Models;
using Eplan.EplApi.DataModel;
using Eplan.EplApi.DataModel.MasterData;
using Eplan.EplApi.HEServices;
using Eplan.EplApi.DataModel.Graphics;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using System.Data;

namespace McnsSchemGenEngine.Controls
{
    public partial class McnsControl
    {
        private const string CategoryColumn = "구분";
        private const string ExcludeConditionColumn = "포함조건";
        private const string IncludeConditionColumn = "제외조건";
        private const string FunctionColumn = "기능";
        private const string MacroTypeColumn = "타입";

        private const string IFBColumn = "IFBNo";
        private const string IFBUseColumn = "UseIFB";

        private const string PageCountColumn = "PageCount";
        private const string PlaceCountColumn = "PlaceCount";

        private const string UpperPathColumn = "UpperPath";
        private const string LowerlPathColumn = "LowerlPath";
        private const string PositionX1Column = "PositionX1";
        private const string PositionY1Column = "PositionY1";
        private const string PositionX2Column = "PositionX2";
        private const string PositionY2Column = "PositionY2";

        private const string ConnectionTypeColumn = "ConnectionType";



        public ResponseModel InsertControllerBitIOMacro(ControllerType controllerType, DataTable cardTable, DataTable ioTable, BrakeOptionType brakeOptionType, DataTable brakeTable)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }

            if (ioTable == null)
            {
                responseResult.Success = false;
                responseResult.Message = " i/o 데이터가 존재하지 않음";

                return responseResult;
            }

            if (cardTable == null)
            {
                responseResult.Success = false;
                responseResult.Message = " i/o 데이터가 존재하지 않음";

                return responseResult;
            }

            if (ioTable.Rows.Count <= 0)
            {
                responseResult.Success = false;
                responseResult.Message = " i/o 데이터가 존재하지 않음";

                return responseResult;
            }

            if (cardTable.Rows.Count <= 0)
            {
                responseResult.Success = false;
                responseResult.Message = " i/o 데이터가 존재하지 않음";

                return responseResult;
            }

            DataTable extentionIoTable = null;


            switch (controllerType)
            {
                case ControllerType.MICOM:
                    extentionIoTable = SetExtensionIoTableForMicom(cardTable, ioTable);
                    break;

                case ControllerType.MITSUBISHI_Q_IOLINK:
                case ControllerType.MITSUBISHI_R_IOLINK:
                    extentionIoTable = SetExtensionIoTableForMitsubish(cardTable, ioTable);

                    break;

                case ControllerType.SIEMENS_ET200SP:
                    extentionIoTable = SetExtensionIoTableForSiemens(cardTable, ioTable);
                    break;


                default:
                    extentionIoTable = SetExtensionIoTableForMitsubish(cardTable, ioTable);
                    break;

            }

            //

            

            extentionIoTable.Columns.Add(McnsControl.PageCountColumn, typeof(int));
            extentionIoTable.Columns.Add(McnsControl.PlaceCountColumn, typeof(int));

            extentionIoTable.Columns.Add(McnsControl.PositionX1Column, typeof(int));
            extentionIoTable.Columns.Add(McnsControl.PositionY1Column, typeof(int));

            extentionIoTable.Columns.Add(McnsControl.UpperPathColumn, typeof(string));

            extentionIoTable.Columns.Add(McnsControl.PositionX2Column, typeof(int));
            extentionIoTable.Columns.Add(McnsControl.PositionY2Column, typeof(int));

            extentionIoTable.Columns.Add(McnsControl.LowerlPathColumn, typeof(string));
            extentionIoTable.Columns.Add(McnsControl.ConnectionTypeColumn, typeof(int));


            string[] connectoinTypeSymbols = { "LIM-S", "PHO-G", "PHO-T" };


            DataTable diTable =
            extentionIoTable.AsEnumerable().Where(p => p.Field<string>("TYPE2").StartsWith("DI")
            && string.IsNullOrEmpty(p.Field<string>(McnsControl.MacroTypeColumn)) == false
            && string.IsNullOrEmpty(p.Field<string>(McnsControl.FunctionColumn)) == false
            && p.Field<string>(McnsControl.MacroTypeColumn) != "PHO-T").CopyToDataTable();

            int pageCount = 0;

   

            foreach (var functionItem in diTable.AsEnumerable().Select(p => p.Field<string>(McnsControl.FunctionColumn)).Distinct())
            {
                pageCount = 1;

                foreach (var locationItem in diTable.AsEnumerable().Select(p => p.Field<string>("LOCATION")).Distinct())                    
                {                   

                    int placeCount = 0;

                    foreach (var rowItem in
                    diTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>(McnsControl.FunctionColumn) == functionItem))
                    {
                        placeCount++;

                        //

                        rowItem.SetField<int>(McnsControl.PageCountColumn, pageCount);
                        rowItem.SetField<int>(McnsControl.PlaceCountColumn, placeCount);

                        rowItem.SetField<string>(McnsControl.UpperPathColumn, Path.Combine(this.bitIOEmaPath, $"[PUBLIC][IO][DI][{rowItem.Field<string>(McnsControl.MacroTypeColumn)}]TYPE.ema"));
                        rowItem.SetField<string>(McnsControl.LowerlPathColumn, Path.Combine(this.bitIOEmaPath,
                            controllerType != ControllerType.MICOM ? "[PUBLIC][IO][DI][WIRE]TYPE.ema" :
                            locationItem == "SB" ? "[PUBLIC][IO][DI][CABLE]TYPE.ema" : "[PUBLIC][IO][DI][WIRE]TYPE.ema"));

                        rowItem.SetField<int>(McnsControl.PositionX1Column, 44 + (48 * (placeCount - 1)));
                        rowItem.SetField<int>(McnsControl.PositionY1Column, 256);

                        rowItem.SetField<int>(McnsControl.PositionX2Column, 44 + (48 * (placeCount - 1)));
                        rowItem.SetField<int>(McnsControl.PositionY2Column, 60);

                        if (connectoinTypeSymbols.Contains(rowItem.Field<string>(McnsControl.MacroTypeColumn)) == true)
                        {
                            rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, rowItem.Field<bool>(McnsControl.IFBUseColumn) ? 0 : 1);
                        }
                        else
                        {
                            rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, 0);

                            //if (rowItem.Field<string>(McnsControl.MacroTypeColumn) == "AUX-C")
                            //{
                            //    if(brakeOptionType == BrakeOptionType.BME15)
                            //    {
                            //        rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, 1);

                            //    }
                            //    else
                            //    {
                            //        rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, 0);

                            //    }
                            //}
                            //else
                            //{

                            //    rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, 0);
                            //}
                        }

                        //

                        if (placeCount >= 8)
                        {
                            placeCount = 0;
                            pageCount++;
                        }
                    }
                }
            }

            //

            foreach(var item in diTable.AsEnumerable().Select(P => P.Field<string>(McnsControl.UpperPathColumn)).Distinct())
            {
                if (File.Exists(item) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = item + " 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }
            }

            foreach (var item in diTable.AsEnumerable().Select(P => P.Field<string>(McnsControl.LowerlPathColumn)).Distinct())
            {
                if (File.Exists(item) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = item + " 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }
            }



            ///////////////////////////
            ///


            DataTable phoTTable =
           extentionIoTable.AsEnumerable().Where(p => p.Field<string>("TYPE2").StartsWith("DI")
           && string.IsNullOrEmpty(p.Field<string>(McnsControl.MacroTypeColumn)) == false
           && string.IsNullOrEmpty(p.Field<string>(McnsControl.FunctionColumn)) == false
           && p.Field<string>(McnsControl.MacroTypeColumn) == "PHO-T").CopyToDataTable();


            int photoTPageCount = 50;


            foreach (var functionItem in phoTTable.AsEnumerable().Select(p => p.Field<string>(McnsControl.FunctionColumn)).Distinct())
            {

                photoTPageCount = 51;
                foreach (var locationItem in phoTTable.AsEnumerable().Where(n=> n.Field<string>(McnsControl.FunctionColumn) == functionItem).Select(p => p.Field<string>("LOCATION")).Distinct())
                {
                    photoTPageCount = 51;


                    foreach (var dtItem in phoTTable.AsEnumerable().Where(n => n.Field<string>(McnsControl.FunctionColumn) == functionItem)
                        .Where(k => k.Field<string>("LOCATION") == locationItem)
                        .Select(p => p.Field<string>("DT")).Distinct())
                    {
                        
                        int placeCount = 0;

                        var test = phoTTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem
                        && p.Field<string>(McnsControl.FunctionColumn) == functionItem
                        && p.Field<string>("DT") == dtItem);

                        foreach (var rowItem in
                        phoTTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem 
                        && p.Field<string>(McnsControl.FunctionColumn) == functionItem
                        && p.Field<string>("DT") == dtItem))
                        {                            placeCount++;

                            //

                            rowItem.SetField<int>(McnsControl.PageCountColumn, photoTPageCount);
                            rowItem.SetField<int>(McnsControl.PlaceCountColumn, placeCount);

                            rowItem.SetField<string>(McnsControl.UpperPathColumn, Path.Combine(this.bitIOEmaPath, $"[PUBLIC][IO][DI][{rowItem.Field<string>(McnsControl.MacroTypeColumn)}][REC]TYPE.ema"));
                            rowItem.SetField<string>(McnsControl.LowerlPathColumn, Path.Combine(this.bitIOEmaPath,
                                controllerType != ControllerType.MICOM ? "[PUBLIC][IO][DI][WIRE]TYPE.ema" :
                                locationItem == "SB" ? "[PUBLIC][IO][DI][CABLE]TYPE.ema" : "[PUBLIC][IO][DI][WIRE]TYPE.ema"));

                            rowItem.SetField<int>(McnsControl.PositionX1Column, 44 + (48 * (placeCount - 1)));
                            rowItem.SetField<int>(McnsControl.PositionY1Column, 256);

                            rowItem.SetField<int>(McnsControl.PositionX2Column, 44 + (48 * (placeCount - 1)));
                            rowItem.SetField<int>(McnsControl.PositionY2Column, 60);

                            if (connectoinTypeSymbols.Contains(rowItem.Field<string>(McnsControl.MacroTypeColumn)) == true)
                            {
                                rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, rowItem.Field<bool>(McnsControl.IFBUseColumn) ? 0 : 1);
                            }
                            else
                            {
                                rowItem.SetField<int>(McnsControl.ConnectionTypeColumn, 0);
                            }

                            //

                            if (placeCount >= 8)
                            {
                                placeCount = 0;

                                photoTPageCount++;
                            }
                        } // device tag

                        photoTPageCount++;

                    } // location
                } // function
            }


            foreach (var item in phoTTable.AsEnumerable().Select(P => P.Field<string>(McnsControl.UpperPathColumn)).Distinct())
            {
                if (File.Exists(item) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = item + " 수광부 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }

                if (File.Exists(item.Replace("[REC]", "[TRA]")) == false)
                {
                    responseResult.Success = false;
                    responseResult.Message = item + " 발광부 윈도우 매크로가 존재하지 않음";

                    return responseResult;
                }
            }


            //

            if (diTable.Rows.Count > 0)
            {
                responseResult = this.InsertDIMacro(controllerType, diTable, brakeOptionType, brakeTable);
            }


            if (responseResult.Success == true && phoTTable.Rows.Count > 0)
            {
                responseResult = this.InsertPhotoTDIMacro(controllerType, phoTTable);
            }



            //

            if (responseResult.Success == false)
            {
                return responseResult;
            }

            responseResult.Success = true;
            responseResult.Message = controllerType.ToString() + "I/O 매크로 삽입 완료";

            return responseResult;

        }

        private DataTable SetExtensionIoTableForSiemens(DataTable cardTable, DataTable ioTable)
        {
            DataTable extIoTable = ioTable.Copy();

            extIoTable.Columns.Add(McnsControl.IFBColumn, typeof(string));
            extIoTable.Columns.Add(McnsControl.IFBUseColumn, typeof(bool));

            bool useIFB1 = false;
            bool useIFB2 = false;
            bool useIFB3 = false;
            bool useIFB4 = false;

            foreach (var locationItem in extIoTable.AsEnumerable().Select(p => p.Field<string>("LOCATION")).Distinct())
            {
                foreach (var dtItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem).Select(n => n.Field<string>("DT")).Distinct())
                {

                    if (cardTable.AsEnumerable().Any(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem))
                    {
                        var rowItem = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem).First();
                        useIFB1 = rowItem.Field<bool>(IFBType.IFB1.ToString());
                        useIFB2 = rowItem.Field<bool>(IFBType.IFB2.ToString());
                        useIFB3 = rowItem.Field<bool>(IFBType.IFB3.ToString());
                        useIFB4 = rowItem.Field<bool>(IFBType.IFB4.ToString());
                    }

                    int rowCnt = 0;

                    foreach (var rowItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem))
                    {
                        rowCnt++;

                        if (rowItem.Field<string>("TYPE2").StartsWith("DI"))
                        {
                            if (rowCnt <= 8)
                            {
                                rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB1.ToString());
                                rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB1);

                            }
                            else if (rowCnt <= 16)
                            {
                                rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB2.ToString());
                                rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB2);
                            }
                        }

                        else if (rowItem.Field<string>("TYPE2").StartsWith("DO"))
                        {
                            if (rowCnt <= 8)
                            {
                                rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB3.ToString());
                                rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB3);


                            }
                            else if (rowCnt <= 16)
                            {
                                rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB4.ToString());
                                rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB4);
                            }
                        }
                    }
                }
            }

            return extIoTable;
        }

        private DataTable SetExtensionIoTableForMitsubish(DataTable cardTable, DataTable ioTable)
        {
            DataTable extIoTable = ioTable.Copy();

            extIoTable.Columns.Add(McnsControl.IFBColumn, typeof(string));
            extIoTable.Columns.Add(McnsControl.IFBUseColumn, typeof(bool));

            bool useIFB1 = false;
            bool useIFB2 = false;
            bool useIFB3 = false;
            bool useIFB4 = false;

            foreach (var locationItem in extIoTable.AsEnumerable().Select(p => p.Field<string>("LOCATION")).Distinct())
            {
                foreach (var dtItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem).Select(n => n.Field<string>("DT")).Distinct())
                {

                    if (cardTable.AsEnumerable().Any(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem))
                    {
                        var rowItem = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem).First();
                        useIFB1 = rowItem.Field<bool>(IFBType.IFB1.ToString());
                        useIFB2 = rowItem.Field<bool>(IFBType.IFB2.ToString());
                        useIFB3 = rowItem.Field<bool>(IFBType.IFB3.ToString());
                        useIFB4 = rowItem.Field<bool>(IFBType.IFB4.ToString());
                    }

                    int rowCnt = 0;

                    foreach (var rowItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem))
                    {
                        rowCnt++;

                        if (rowCnt <= 8)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB1.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB1);

                        }
                        else if (rowCnt <= 16)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB2.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB2);


                        }
                        else if (rowCnt <= 24)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB3.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB3);


                        }
                        else if (rowCnt <= 32)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB4.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB4);
                        }
                    }
                }
            }


            return extIoTable;

        }

        private DataTable SetExtensionIoTableForMicom(DataTable cardTable, DataTable ioTable)
        {
            DataTable extIoTable = ioTable.Copy();

            extIoTable.Columns.Add(McnsControl.IFBColumn, typeof(string));
            extIoTable.Columns.Add(McnsControl.IFBUseColumn, typeof(bool));


            bool useIFB1 = false;
            bool useIFB2 = false;
            bool useIFB3 = false;
            bool useIFB4 = false;


            if (cardTable.AsEnumerable().Any(p=> p.Field<string>("LOCATION") == "MP" && p.Field<string>("DT") == "KE1" && p.Field<string>("PARTS").Contains("-MCU-")))
            {
                var rowItem = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == "MP" && p.Field<string>("DT") == "KE1" && p.Field<string>("PARTS").Contains("-MCU-")).First();
                useIFB1 = rowItem.Field<bool>(IFBType.IFB1.ToString());
                useIFB3 = rowItem.Field<bool>(IFBType.IFB3.ToString());
            }

            foreach(var item in extIoTable.AsEnumerable()
                .Where(p=>p.Field<string>("PARTS").Contains("-MCU-") && p.Field<string>("LOCATION") == "MP" && p.Field<string>("DT") == "KE1"))
                
            {
                if (item.Field<string>("TYPE2") == "DI1")
                {
                    item.SetField<string>(McnsControl.IFBColumn, IFBType.IFB1.ToString());
                    item.SetField<bool>(McnsControl.IFBUseColumn, useIFB1);
                }
                else
                {
                    item.SetField<string>(McnsControl.IFBColumn, IFBType.IFB3.ToString());
                    item.SetField<bool>(McnsControl.IFBUseColumn, useIFB3);

                }
            }

            // mp
            foreach (var locationItem in extIoTable.AsEnumerable().Select(p => p.Field<string>("LOCATION")).Distinct())
            {
                foreach (var dtItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("PARTS").Contains("-DIO-")).Select(n => n.Field<string>("DT")).Distinct())
                {

                    if (cardTable.AsEnumerable().Any(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("DT") == dtItem && p.Field<string>("PARTS").Contains("-DIO-")))
                    {
                        var rowItem = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem  && p.Field<string>("DT") == dtItem && p.Field<string>("PARTS").Contains("-DIO-")).First();
                        useIFB1 = rowItem.Field<bool>(IFBType.IFB1.ToString());
                        useIFB2 = rowItem.Field<bool>(IFBType.IFB2.ToString());
                        useIFB3 = rowItem.Field<bool>(IFBType.IFB3.ToString());
                        useIFB4 = rowItem.Field<bool>(IFBType.IFB4.ToString());
                    }

                    int rowCnt = 0;

                    foreach (var rowItem in extIoTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == locationItem && p.Field<string>("PARTS").Contains("-DIO-") && p.Field<string>("DT") == dtItem))
                    {
                        rowCnt++;

                        if (rowCnt <= 8)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB1.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB1);

                        }
                        else if (rowCnt <= 16)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB2.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB2);


                        }
                        else if (rowCnt <= 24)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB3.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB3);


                        }
                        else if (rowCnt <= 32)
                        {
                            rowItem.SetField<string>(McnsControl.IFBColumn, IFBType.IFB4.ToString());
                            rowItem.SetField<bool>(McnsControl.IFBUseColumn, useIFB4);
                        }
                    }
                }
            }

            return extIoTable;
        }

        private ResponseModel InsertDIMacro(ControllerType controllerType, DataTable extIoTable, BrakeOptionType brakeOptionType, DataTable brakeTable)
        {
            ResponseModel responseResult = new ResponseModel();

            string pageName = string.Empty;


            var qurey = from item in extIoTable.AsEnumerable()
                        group item by new
                        {
                            HighLevelFunction = item.Field<string>(McnsControl.FunctionColumn),
                            Location = item.Field<string>("LOCATION"),
                            PageNumber = item.Field<int>(McnsControl.PageCountColumn)
                        } into ItemGroup
                        select new
                        {
                            HighLevelFunction = ItemGroup.Key.HighLevelFunction,
                            Location = ItemGroup.Key.Location,
                            PageNumber = (ItemGroup.Key.PageNumber + 4).ToString(),
                            PageDescription = "PLC I/O " + ItemGroup.Key.PageNumber.ToString(),
                            DocuType = "PLC",
                            Items = ItemGroup.AsEnumerable() 
                        };

            using (new LockingStep())
            {
                try
                {
                    PagePropertyList pList = new PagePropertyList();
                    Insert insert = new Insert();
                    PointD pointD = new PointD();

                    PlaceHolder[] holderItems = null;
                    PlaceHolder holderItem = null;

                    PlaceHolder sensorPartholder = null;
                    PlaceHolder sansorCalbeholder = null;



                    MultiLangString mlString = new MultiLangString();

                    int auxCbtypeCount = 1;

                    foreach (var pageItem in qurey)
                    {
                        pList.DESIGNATION_PLANT = pageItem.HighLevelFunction;
                        pList.DESIGNATION_LOCATION = pageItem.Location;
                        pList.DESIGNATION_DOCTYPE = pageItem.DocuType;
                        pList.PAGE_COUNTER = pageItem.PageNumber;

                        Page newPage = new Page(this.targetProject, DocumentTypeManager.DocumentType.Circuit, pList);

                        pageName = newPage.Name;

                        mlString.Clear();
                        mlString.SetAsString(pageItem.PageDescription);
                        newPage.Properties.PAGE_NOMINATIOMN = mlString;

                        foreach (var item in pageItem.Items)
                        {
                            holderItem = null;

                            // upper
                            pointD.X = item.Field<int>(McnsControl.PositionX1Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY1Column);


                            holderItems = insert.WindowMacro(item.Field<string>(McnsControl.UpperPathColumn), item.Field<int>(McnsControl.ConnectionTypeColumn), newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == item.Field<string>(McnsControl.MacroTypeColumn)).FirstOrDefault();

                            // sensor part

                            string senserPartNumber = item.Field<string>("센서") ?? string.Empty;

                            sensorPartholder = holderItems.Where(p => p.Name == "SENSOR_PART").FirstOrDefault();
                            
                            if (sensorPartholder != null)
                            {

                                sensorPartholder.AddRecord(PlaceholderValueName);
                                sensorPartholder.set_Value(PlaceholderValueName, "PART", senserPartNumber);

                                sensorPartholder.ApplyRecord(PlaceholderValueName);
                            }
                            // cable part

                            sansorCalbeholder =  holderItems.Where(p => p.Name == "SENSOR CABLE").FirstOrDefault();

                            if (sansorCalbeholder != null)
                            {
                                if (sansorCalbeholder.GetRecordNames().Contains(senserPartNumber) == true)
                                {
                                    sansorCalbeholder.ApplyRecord(senserPartNumber);

                                }
                                else
                                {
                                    sansorCalbeholder.AddRecord(PlaceholderValueName);
                                    sansorCalbeholder.set_Value(PlaceholderValueName, "SENSOR CABLE", senserPartNumber);

                                    sansorCalbeholder.ApplyRecord(PlaceholderValueName);
                                }
                            }
                            //

                            if (holderItem != null)
                            {
                                holderItem.ApplyRecord(item.Field<string>("SIGNAL"));
                            }                            

                            if (item.Field<string>(McnsControl.MacroTypeColumn) == "AUX-C")
                            {

                                var brakeRow =brakeTable.AsEnumerable().Where(p => p.Field<string>("FunctionTxt") == item.Field<string>(McnsControl.FunctionColumn)).FirstOrDefault();

                                if (brakeRow != null)
                                {
                                    
                                    if (brakeRow.Field<bool>("valueBool") == true)
                                        {

                                        holderItem = insert.WindowMacro(item.Field<string>(McnsControl.UpperPathColumn), 1, newPage, pointD, Insert.MoveKind.Absolute)
                                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(p => p.Name == "BRAKE-MODULE").FirstOrDefault();

                                        if (holderItem != null)
                                        {
                                            holderItem.AddRecord(PlaceholderValueName);
                                            holderItem.set_Value(PlaceholderValueName, "COUNT", auxCbtypeCount.ToString());

                                            holderItem.ApplyRecord(PlaceholderValueName);

                                            auxCbtypeCount++;

                                        }
                                    }
                                }

                            }

                            // lower

                            pointD.X = item.Field<int>(McnsControl.PositionX2Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY2Column);
                            
                            holderItems = insert.WindowMacro(item.Field<string>(McnsControl.LowerlPathColumn), 0, newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == "DI").FirstOrDefault();

                            if (holderItem != null)
                            {
                                holderItem.AddRecord(PlaceholderValueName);
                                holderItem.set_Value(PlaceholderValueName, "DT1", item.Field<string>("DT"));
                                holderItem.set_Value(PlaceholderValueName, "POINT1", item.Field<string>("NO."));
                                holderItem.set_Value(PlaceholderValueName, "PLUGDT1", item.Field<string>("CN."));

                                holderItem.ApplyRecord(PlaceholderValueName);

                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message + "  " + pageName + "bit di 삽입 오류";
                    return responseResult;

                }
            }           

            responseResult.Success = true;
            responseResult.Message = controllerType.ToString() + "I/O DI 매크로 삽입 완료";

            return responseResult;

        }

        private ResponseModel InsertPhotoTDIMacro(ControllerType controllerType, DataTable extIoTable)
        {
            ResponseModel responseResult = new ResponseModel();


            string pageName = string.Empty;




            var qurey = from item in extIoTable.AsEnumerable()
                        group item by new
                        {
                            HighLevelFunction = item.Field<string>(McnsControl.FunctionColumn),
                            Location = item.Field<string>("LOCATION"),
                            PageNumber = item.Field<int>(McnsControl.PageCountColumn),
                            DeviceTag = item.Field<string>("DT")
                        } into ItemGroup
                        select new
                        {
                            HighLevelFunction = ItemGroup.Key.HighLevelFunction,
                            Location = ItemGroup.Key.Location,
                            PageNumber = (ItemGroup.Key.PageNumber).ToString(),
                            PageDescription = "PLC I/O PHOTO-T " + ItemGroup.Key.DeviceTag.ToString(),
                            DocuType = "PLC",
                            Items = ItemGroup.AsEnumerable()
                        };

            using (new LockingStep())
            {
                try
                {
                    PagePropertyList pList = new PagePropertyList();
                    Insert insert = new Insert();
                    PointD pointD = new PointD();

                    PlaceHolder[] holderItems = null;
                    PlaceHolder holderItem = null;

                    PlaceHolder sensorPartholder = null;
                    PlaceHolder sansorCalbeholder = null;

                    MultiLangString mlString = new MultiLangString();

                    foreach (var pageItem in qurey)
                    {
                        pList.DESIGNATION_PLANT = pageItem.HighLevelFunction;
                        pList.DESIGNATION_LOCATION = pageItem.Location;
                        pList.DESIGNATION_DOCTYPE = pageItem.DocuType;
                        pList.PAGE_COUNTER = pageItem.PageNumber;

                        Page newPage = new Page(this.targetProject, DocumentTypeManager.DocumentType.Circuit, pList);

                        pageName = newPage.Name;

                        mlString.Clear();
                        mlString.SetAsString(pageItem.PageDescription + " [REC]");
                        newPage.Properties.PAGE_NOMINATIOMN = mlString;

                        foreach (var item in pageItem.Items)
                        {
                            holderItem = null;

                            // upper
                            pointD.X = item.Field<int>(McnsControl.PositionX1Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY1Column);

                            holderItems = insert.WindowMacro(item.Field<string>(McnsControl.UpperPathColumn), 0, newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == item.Field<string>(McnsControl.MacroTypeColumn)).FirstOrDefault();

                            if (holderItem != null)
                            {
                                holderItem.ApplyRecord(item.Field<string>("SIGNAL"));
                            }

                            // sensor part

                            string senserPartNumber = item.Field<string>("센서") ?? string.Empty;

                            sensorPartholder = holderItems.Where(p => p.Name == "SENSOR_PART").FirstOrDefault();

                            if (sensorPartholder != null)
                            {

                                sensorPartholder.AddRecord(PlaceholderValueName);
                                sensorPartholder.set_Value(PlaceholderValueName, "PART", senserPartNumber);

                                sensorPartholder.ApplyRecord(PlaceholderValueName);
                            }
                            // cable part

                            sansorCalbeholder = holderItems.Where(p => p.Name == "SENSOR CABLE").FirstOrDefault();

                            if (sansorCalbeholder != null)
                            {
                                if (sansorCalbeholder.GetRecordNames().Contains(senserPartNumber) == true)
                                {
                                    sansorCalbeholder.ApplyRecord(senserPartNumber);

                                }
                                else
                                {
                                    sansorCalbeholder.AddRecord(PlaceholderValueName);
                                    sansorCalbeholder.set_Value(PlaceholderValueName, "SENSOR CABLE", senserPartNumber);

                                    sansorCalbeholder.ApplyRecord(PlaceholderValueName);
                                }
                            }

                            // lower

                            pointD.X = item.Field<int>(McnsControl.PositionX2Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY2Column);

                            holderItems = insert.WindowMacro(item.Field<string>(McnsControl.LowerlPathColumn), 0, newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == "DI").FirstOrDefault();

                            if (holderItem != null)
                            {
                                holderItem.AddRecord(PlaceholderValueName);
                                holderItem.set_Value(PlaceholderValueName, "DT1", item.Field<string>("DT"));
                                holderItem.set_Value(PlaceholderValueName, "POINT1", item.Field<string>("NO."));
                                holderItem.set_Value(PlaceholderValueName, "PLUGDT1", item.Field<string>("CN."));

                                holderItem.ApplyRecord(PlaceholderValueName);

                            }

                        }
                    } // fro each

                    string photoTransmeterMacroPath = qurey.First().Items.First().Field<string>(McnsControl.UpperPathColumn).Replace("[REC]","[TRA]");

                    foreach (var pageItem in qurey)
                    {
                        pList.DESIGNATION_PLANT = pageItem.HighLevelFunction;
                        pList.DESIGNATION_LOCATION = pageItem.Location;
                        pList.DESIGNATION_DOCTYPE = pageItem.DocuType;
                        pList.PAGE_COUNTER = pageItem.PageNumber + ".a";

                        Page newPage = new Page(this.targetProject, DocumentTypeManager.DocumentType.Circuit, pList);

                        pageName = newPage.Name;

                        mlString.Clear();
                        mlString.SetAsString(pageItem.PageDescription + " [TRA]");
                        newPage.Properties.PAGE_NOMINATIOMN = mlString;

                        foreach (var item in pageItem.Items)
                        {
                            holderItem = null;

                            // upper
                            pointD.X = item.Field<int>(McnsControl.PositionX1Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY1Column);

                            holderItems = insert.WindowMacro(photoTransmeterMacroPath, 0, newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == item.Field<string>(McnsControl.MacroTypeColumn)).FirstOrDefault();

                            if (holderItem != null)
                            {
                                holderItem.ApplyRecord(item.Field<string>("SIGNAL"));
                            }

                            // sensor part

                            string senserPartNumber = item.Field<string>("센서") ?? string.Empty;

                            sensorPartholder = holderItems.Where(p => p.Name == "SENSOR_PART").FirstOrDefault();

                            if (sensorPartholder != null)
                            {

                                sensorPartholder.AddRecord(PlaceholderValueName);
                                sensorPartholder.set_Value(PlaceholderValueName, "PART", senserPartNumber);

                                sensorPartholder.ApplyRecord(PlaceholderValueName);
                            }
                            // cable part

                            sansorCalbeholder = holderItems.Where(p => p.Name == "SENSOR CABLE").FirstOrDefault();

                            if (sansorCalbeholder != null)
                            {
                                if (sansorCalbeholder.GetRecordNames().Contains(senserPartNumber) == true)
                                {
                                    sansorCalbeholder.ApplyRecord(senserPartNumber);

                                }
                                else
                                {
                                    sansorCalbeholder.AddRecord(PlaceholderValueName);
                                    sansorCalbeholder.set_Value(PlaceholderValueName, "SENSOR CABLE", senserPartNumber);

                                    sansorCalbeholder.ApplyRecord(PlaceholderValueName);
                                }
                            }

                            continue;

                            // lower

                            pointD.X = item.Field<int>(McnsControl.PositionX2Column);
                            pointD.Y = item.Field<int>(McnsControl.PositionY2Column);

                            holderItems = insert.WindowMacro(item.Field<string>(McnsControl.LowerlPathColumn), 0, newPage, pointD, Insert.MoveKind.Absolute)
                                .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).ToArray();

                            holderItem = holderItems.Where(p => p.Name == "DI").FirstOrDefault();

                            if (holderItem != null)
                            {
                                holderItem.AddRecord(PlaceholderValueName);
                                holderItem.set_Value(PlaceholderValueName, "DT1", item.Field<string>("DT"));
                                holderItem.set_Value(PlaceholderValueName, "POINT1", item.Field<string>("NO."));
                                holderItem.set_Value(PlaceholderValueName, "PLUGDT1", item.Field<string>("CN."));

                                holderItem.ApplyRecord(PlaceholderValueName);

                            }

                        }
                    } // fro each




                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message + "  " + pageName + " bit di 삽입 오류";
                    return responseResult;

                }
            }




            responseResult.Success = true;
            responseResult.Message = controllerType.ToString() + "I/O PHTO-T 매크로 삽입 완료";

            return responseResult;

        }
    }
}
