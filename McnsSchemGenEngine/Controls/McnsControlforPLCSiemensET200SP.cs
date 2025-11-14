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
        private ResponseModel InsertSiemensET200SPControllerMacro(DataTable cardTable, DataTable ioTable, int startPageNumber = 51)
        {
            ResponseModel responseResult = new ResponseModel();

            if (this.targetProject == null)
            {
                responseResult.Success = false;
                responseResult.Message = "프로젝트 생성 오류";

                return responseResult;
            }


            string cfgEmpMacroPath = Path.Combine(this.controllerEmpPath, "[PUBLIC][ELEQ][SIE][ET200SP][CFG]PLC_TYPE.emp");
            string dioDIEmpMacroPath = Path.Combine(this.controllerEmpPath, "[PUBLIC][ELEQ][SIE][ET200SP][DIO-DI]PLC_TYPE.emp");
            string dioDOEmpMacroPath = Path.Combine(this.controllerEmpPath, "[PUBLIC][ELEQ][SIE][ET200SP][DIO-DO]PLC_TYPE.emp");
            string rioDIEmpMacroPath = Path.Combine(this.controllerEmpPath, "[PUBLIC][ELEQ][SIE][ET200SP][RIO-DI]PLC_TYPE.emp");

            string ifbDIMacroPath = Path.Combine(this.plcEmaPath, "[PUBLIC][ELEQ][PLC][IFB][DI]MULTILINE_TYPE.ema");
            string ifbDOMacroPath = Path.Combine(this.plcEmaPath, "[PUBLIC][ELEQ][PLC][IFB][DO]MULTILINE_TYPE.ema");

            string ifb8DIMacroPath = Path.Combine(this.plcEmaPath, "[PUBLIC][ELEQ][PLC][8BIT-IFB][DI]MULTILINE_TYPE.ema");
            string ifb8DOMacroPath = Path.Combine(this.plcEmaPath, "[PUBLIC][ELEQ][PLC][8BIT-IFB][DO]MULTILINE_TYPE.ema");

            /////////////////
            ///
            if (File.Exists(ifb8DIMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = ifb8DIMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(ifb8DOMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = ifb8DOMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(cfgEmpMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = cfgEmpMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(dioDIEmpMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = dioDIEmpMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(dioDOEmpMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = dioDOEmpMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(rioDIEmpMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = rioDIEmpMacroPath + " 페이지 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(ifbDIMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = ifbDIMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }

            if (File.Exists(ifbDOMacroPath) == false)
            {
                responseResult.Success = false;
                responseResult.Message = ifbDOMacroPath + " 윈도우 매크로가 존재하지 않음";

                return responseResult;
            }
            ////////////////////
            ///
            var query = from item in ioTable.AsEnumerable()
                        group item by new
                        {
                            Parts = item.Field<string>("PARTS"),
                            Location = item.Field<string>("LOCATION"),
                            DeviceTag = item.Field<string>("DT"),
                            Type1 = item.Field<string>("TYPE1"),
                        }
                        into groupItme
                        select new CardModel(groupItme.Key.Parts, groupItme.Key.Location, groupItme.Key.DeviceTag, groupItme.Key.Type1, groupItme.Count(),

                        groupItme.Key.Type1 == "DIO" ? groupItme.First().Field<string>("TYPE2").StartsWith("DI") ? CardType.DI : CardType.DO : CardType.RIO

                        );

            //var dioCardList = query.Where(p => p.CardType == CardType.DI || p.CardType == CardType.DO).OrderBy(n => n.DeviceTag).ToArray();
            //var rioCardList = query.Where(p => p.CardType == CardType.RIO).OrderBy(n => n.DeviceTag).ToArray();

            var dioCardList = query.Where(p => p.CardType == CardType.DI || p.CardType == CardType.DO).ToArray();
            var rioCardList = query.Where(p => p.CardType == CardType.RIO).ToArray();

            foreach (var item in dioCardList)
            {
                if (item.CardType == CardType.DO)
                {

                    item.MacroPath = dioDOEmpMacroPath;
                }
                else
                {
                    item.MacroPath = dioDIEmpMacroPath;

                }


                var cardRow = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == item.Location
                && p.Field<string>("DT") == item.DeviceTag && p.Field<string>("TYPE1") == item.Type1).FirstOrDefault();

                if (cardRow == null)
                {
                    continue;
                }

                item.HasIFB1 = cardRow.Field<bool>("IFB1");
                item.HasIFB2 = cardRow.Field<bool>("IFB2");
                item.HasIFB3 = cardRow.Field<bool>("IFB3");
                item.HasIFB4 = cardRow.Field<bool>("IFB4");
                item.Is8BIT = cardRow.Field<bool>("8BIT");
            }

            foreach (var item in rioCardList)
            {
                
                
                item.MacroPath = rioDIEmpMacroPath;

                var cardRow = cardTable.AsEnumerable().Where(p => p.Field<string>("LOCATION") == item.Location
                && p.Field<string>("DT") == item.DeviceTag && p.Field<string>("TYPE1") == item.Type1).FirstOrDefault();

                if (cardRow == null)
                {
                    continue;
                }

                item.HasIFB1 = cardRow.Field<bool>("IFB1");
                item.HasIFB2 = cardRow.Field<bool>("IFB2");
                item.HasIFB3 = cardRow.Field<bool>("IFB3");
                item.HasIFB4 = cardRow.Field<bool>("IFB4");
                item.Is8BIT = cardRow.Field<bool>("8BIT");
            }

            int dioPageNumber = 0;
            int rioPageNumber = 0;

            using (new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                startPageNumber++;

                try
                {

                    foreach (var item in dioCardList)
                    {
                        item.Pagenumber = startPageNumber + dioPageNumber;

                        pageMacro.Open(item.MacroPath, this.targetProject);
                        //var holders = pageMacro.Pages.Where(p => p.AllPlacements.Where(n => n is PlaceHolder).Select(k => k as PlaceHolder).Where(m => m.Name == "PLC-DT").Count() > 0);

                        dioPageNumber += pageMacro.Pages.Count();
                    }

                    foreach (var item in rioCardList)
                    {
                        item.Pagenumber = startPageNumber + rioPageNumber;

                        pageMacro.Open(item.MacroPath, this.targetProject);
                        //var holders = pageMacro.Pages.Where(p => p.AllPlacements.Where(n => n is PlaceHolder).Select(k => k as PlaceHolder).Where(m => m.Name == "PLC-DT").Count() > 0);

                        rioPageNumber += pageMacro.Pages.Count();
                    }
                }

                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }

            }

            //

            using(new LockingStep())
            {
                PageMacro pageMacro = new PageMacro();

                WindowMacro ifbDIMacro = new WindowMacro();
                WindowMacro ifbDOMacro = new WindowMacro();

                WindowMacro ifb8bitDIMacro = new WindowMacro();
                WindowMacro ifb8bitDOMacro = new WindowMacro();

                PointD pointD = new PointD();

                PlaceHolder emaHolderItem = null;

                Insert insert = new Insert();

                Page[] pageObjets = null;


                // for cfg

                try
                {
                    pageMacro.Open(cfgEmpMacroPath, this.targetProject);
                    insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None);
                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message + cfgEmpMacroPath + "페이지 매크로 삽입 오류";
                    return responseResult;
                }

                // dio rio
                try
                {
                    ifbDIMacro.Open(ifbDIMacroPath, this.targetProject, WindowMacro.Enums.RepresentationType.MultiLine, 0);
                    ifbDOMacro.Open(ifbDOMacroPath, this.targetProject, WindowMacro.Enums.RepresentationType.MultiLine, 0);

                    ifb8bitDIMacro.Open(ifb8DIMacroPath, this.targetProject, WindowMacro.Enums.RepresentationType.MultiLine, 0);
                    ifb8bitDOMacro.Open(ifb8DOMacroPath, this.targetProject, WindowMacro.Enums.RepresentationType.MultiLine, 0);

                    int auxCount = 1;

                    int ifbCount = 0;

                    int cardCount = 0;

                    foreach (var item in dioCardList)
                    {
                        pageMacro.Open(item.MacroPath, this.targetProject);

                        for (int i = 0; i < pageMacro.Pages.Length; i++)
                        {
                            pageMacro.Pages[i].Properties.PAGE_NAME = (item.Pagenumber + i).ToString();
                        }

                        pageObjets = insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None)
                        .Where(p => p is Page).Select(n => n as Page).ToArray();

                        //
                        cardCount++;
                        foreach (var pageItem in pageObjets)
                        {

                            string pageDescriptionSuffix = pageItem.Properties.PAGE_NOMINATIOMN.ToString(ISOCode.Language.L___);

                            if (pageDescriptionSuffix.Contains("DIO") == true)
                            {
                                pageItem.Properties.PAGE_NOMINATIOMN = pageDescriptionSuffix + " " + (cardCount).ToString();
                            }
                        }

                        //

                        foreach (var pageitem in pageObjets.Where(p => p.AllPlacements.Where(n => n is PlaceHolder).Select(k => k as PlaceHolder).Where(m => m.Name == "PLC-DT").Count() > 0))
                        {

                            foreach (var holderItem in
                            pageitem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "PLC-DT"))
                            {
                                holderItem.AddRecord(PlaceholderValueName);


                                holderItem.set_Value(PlaceholderValueName, "DT", item.DeviceTag);

                                if (holderItem.GetVariableNames().Contains("COUNT"))
                                {
                                    holderItem.set_Value(PlaceholderValueName, "COUNT", auxCount.ToString());

                                    auxCount++;

                                }

                                //
                                int rowCount = 1;

                                foreach (var rowItem in ioTable.AsEnumerable().Where(P => P.Field<string>("PARTS") == item.Parts &&
                             P.Field<string>("LOCATION") == item.Location &&
                             P.Field<string>("DT") == item.DeviceTag &&
                             P.Field<string>("TYPE1") == item.Type1))
                                {
                                    holderItem.set_Value(PlaceholderValueName, "ADDRESS" + rowCount, rowItem["ADD."].ToString());
                                    holderItem.set_Value(PlaceholderValueName, "F-TEXT" + rowCount, rowItem["DESCRIPTION"].ToString());
                                    holderItem.set_Value(PlaceholderValueName, "SYMBOL" + rowCount, rowItem["SIGNAL"].ToString());

                                    rowCount++;
                                }



                                holderItem.ApplyRecord(PlaceholderValueName);

                            }

                            // IFB
                            // 
                            string pageDescription = pageitem.Properties.PAGE_NOMINATIOMN;

                            if (pageDescription.Contains("DIO : DI") == true)
                            {
                                if (item.HasIFB1 == true && item.Is8BIT ==false)
                                {
                                    ifbCount++;
                                    pointD.X = 72d;
                                    pointD.Y = 280d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.HasIFB2 == true)
                                {
                                    ifbCount++;
                                    pointD.X = 72d + 160;
                                    pointD.Y = 280d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                    .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());
                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.Is8BIT == true)
                                {

                                    pointD.X = 72d;
                                    pointD.Y = 280d;

                                    insert.WindowMacro(ifb8bitDIMacro, ifb8bitDIMacro.RepresentationType, ifb8bitDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute);
                                }
                            }

                            else if (pageDescription.Contains("DIO : DO") == true)
                            {
                                if (item.HasIFB3 == true && item.Is8BIT == false)
                                {
                                    ifbCount++;
                                    pointD.X = 72d;
                                    pointD.Y = 88d;
                                    emaHolderItem = insert.WindowMacro(ifbDOMacro, ifbDOMacro.RepresentationType, ifbDOMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DO-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.HasIFB4 == true)
                                {
                                    ifbCount++;
                                    pointD.X = 72d + 160d;
                                    pointD.Y = 88d;
                                    emaHolderItem = insert.WindowMacro(ifbDOMacro, ifbDOMacro.RepresentationType, ifbDOMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                    .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DO-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.Is8BIT == true)
                                {

                                    pointD.X = 72d;
                                    pointD.Y = 88d;

                                    insert.WindowMacro(ifb8bitDOMacro, ifb8bitDOMacro.RepresentationType, ifb8bitDOMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute);
                                }
                            }
                        } // FOR PAGE

                    }

                    auxCount = 1;
                    ifbCount = 0;
                    cardCount = 0;
                    foreach (var item in rioCardList)
                    {
                        pageMacro.Open(item.MacroPath, this.targetProject);

                        for (int i = 0; i < pageMacro.Pages.Length; i++)
                        {
                            pageMacro.Pages[i].Properties.PAGE_NAME = (item.Pagenumber + i).ToString();
                        }

                        pageObjets = insert.PageMacro(pageMacro, this.targetProject, null, PageMacro.Enums.NumerationMode.None)
                        .Where(p => p is Page).Select(n => n as Page).ToArray();

                        //
                        cardCount++;
                        foreach (var pageItem in pageObjets)
                        {

                            string pageDescriptionSuffix = pageItem.Properties.PAGE_NOMINATIOMN.ToString(ISOCode.Language.L___);

                            if (pageDescriptionSuffix.Contains("RIO") == true)
                            {
                                pageItem.Properties.PAGE_NOMINATIOMN = pageDescriptionSuffix + " " + (cardCount).ToString();
                            }
                        }

                        //

                        foreach (var pageitem in pageObjets.Where(p => p.AllPlacements.Where(n => n is PlaceHolder).Select(k => k as PlaceHolder).Where(m => m.Name == "PLC-DT").Count() > 0))
                        {
                            foreach (var holderItem in
                            pageitem.AllPlacements.Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "PLC-DT"))
                            {
                                holderItem.AddRecord(PlaceholderValueName);

                                //if(holderItem.GetVariableNames().Contains("DT"))

                                holderItem.set_Value(PlaceholderValueName, "DT", item.DeviceTag);

                                if (holderItem.GetVariableNames().Contains("COUNT"))
                                {
                                    holderItem.set_Value(PlaceholderValueName, "COUNT", auxCount.ToString());
                                    auxCount++;

                                }

                                //
                                int rowCount = 1;

                                foreach (var rowItem in ioTable.AsEnumerable().Where(P => P.Field<string>("PARTS") == item.Parts &&
                             P.Field<string>("LOCATION") == item.Location &&
                             P.Field<string>("DT") == item.DeviceTag &&
                             P.Field<string>("TYPE1") == item.Type1))
                                {
                                    holderItem.set_Value(PlaceholderValueName, "ADDRESS" + rowCount, rowItem["ADD."].ToString());
                                    holderItem.set_Value(PlaceholderValueName, "F-TEXT" + rowCount, rowItem["DESCRIPTION"].ToString());
                                    holderItem.set_Value(PlaceholderValueName, "SYMBOL" + rowCount, rowItem["SIGNAL"].ToString());

                                    rowCount++;
                                }

                                holderItem.ApplyRecord(PlaceholderValueName);

                            }

                            // IFB                           

                            // IFB  rio only di card                         

                            string pageDescription = pageitem.Properties.PAGE_NOMINATIOMN;

                            if (pageDescription.Contains("RIO : DI") == true)
                            {
                                if (item.HasIFB1 == true && item.Is8BIT == false)
                                {
                                    ifbCount++;
                                    pointD.X = 72d;
                                    pointD.Y = 280d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.HasIFB2 == true)
                                {
                                    ifbCount++;
                                    pointD.X = 72d + 160;
                                    pointD.Y = 280d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                    .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());
                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.Is8BIT == true)
                                {

                                    pointD.X = 72d;
                                    pointD.Y = 280d;

                                    insert.WindowMacro(ifb8bitDIMacro, ifb8bitDIMacro.RepresentationType, ifb8bitDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute);
                                }
                            }

                            else if (pageDescription.Contains("RIO : DO") == true)
                            {
                                if (item.HasIFB3 == true && item.Is8BIT == false)
                                {
                                    ifbCount++;
                                    pointD.X = 72d;
                                    pointD.Y = 88d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                        .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.HasIFB4 == true)
                                {
                                    ifbCount++;
                                    pointD.X = 72d + 160d;
                                    pointD.Y = 88d;
                                    emaHolderItem = insert.WindowMacro(ifbDIMacro, ifbDIMacro.RepresentationType, ifbDIMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute)
                                    .Where(p => p is PlaceHolder).Select(n => n as PlaceHolder).Where(k => k.Name == "DI-IFB").FirstOrDefault();
                                    if (emaHolderItem != null)
                                    {
                                        emaHolderItem.AddRecord(PlaceholderValueName);
                                        emaHolderItem.set_Value(PlaceholderValueName, "COUNT1", ifbCount.ToString());

                                        emaHolderItem.ApplyRecord(PlaceholderValueName);
                                    }
                                }

                                if (item.Is8BIT == true)
                                {

                                    pointD.X = 72d;
                                    pointD.Y = 88d;

                                    insert.WindowMacro(ifb8bitDOMacro, ifb8bitDOMacro.RepresentationType, ifb8bitDOMacro.Variant, pageitem, pointD, Insert.MoveKind.Absolute);
                                }

                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    responseResult.Success = false;
                    responseResult.Message = ex.Message;
                    return responseResult;
                }
            }

            //

            responseResult.Success = true;
            responseResult.Message = "매크로 삽입 완료";

            return responseResult;
        }




    }
}
