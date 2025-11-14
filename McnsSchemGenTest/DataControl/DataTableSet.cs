using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DevExpress.Internal.WinApi.Windows.UI.Notifications;
using McnsSchemGenEngine.Models;

namespace McnsSchemGenTest.DataControl
{
    public class DataTableSet
    {
        private DataTable controllerCardTable = new DataTable();
        private DataTable controllerIoTable = new DataTable();

        private DataTable brakeTalbe = new DataTable();


        private DataTable partsTable = new DataTable();


        public DataTable ControllerCardTable { get => controllerCardTable;  }
        public DataTable ControllerIoTable { get => controllerIoTable; }
        public DataTable BrakeTalbe { get => brakeTalbe; /*set => brakeTalbe = value;*/ }
        public DataTable PartsTable { get => partsTable; /*set => partsTable = value; */}

        public DataTableSet()
        {
            this.IntitDataTable();
        }

        private void IntitDataTable()
        {
            this.InitCardTable();
            this.InitCardIOTable();

            //this.InitCardTableDataRow();
            //this.InitCardIOTableDataRow();

            this.InitBrakeTable();

            this.InitPartsTable();

        }

        private void InitPartsTable()
        {
            this.partsTable.Columns.Add(new DataColumn("Function", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Mccb", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("NoiseFilter", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("LineChoke", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Inverter", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Cable", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Wire", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Shunt", typeof(string)));
            this.partsTable.Columns.Add(new DataColumn("Terminal", typeof(string)));
                
            this.partsTable.Rows.Add("ELEQ", "AA1", "BB1", "CC1", "DD1", "EE1", "FF1", "GG1", "HH1");
            this.partsTable.Rows.Add("LIFT", "AA2", "BB2", "CC2", "DD2", "EE2", "FF2", "GG2", "HH2");
            this.partsTable.Rows.Add("TRAV", "AA3", "BB3", "CC3", "DD3", "EE3", "FF3", "GG3", "HH3");
            this.partsTable.Rows.Add("TRAV2", "AA4", "BB4", "CC4", "DD4", "EE4", "FF4", "GG4", "HH4");
            this.partsTable.Rows.Add("FORK", "AA5", "BB5", "CC5", "DD5", "EE5", "FF5", "GG5", "HH5");
            this.partsTable.Rows.Add("FORK2", "AA6", "BB6", "CC6", "DD6", "EE6", "FF6", "GG6", "HH6");
        }

        public void SetControllerType(ControllerType controllerType)
        {
            switch (controllerType)
            {
                case ControllerType.MICOM:
                    this.InitMovexMicomTable();
                    break;

                case ControllerType.MITSUBISHI_Q:
                case ControllerType.MITSUBISHI_R:
                case ControllerType.MITSUBISHI_Q_IOLINK:
                case ControllerType.MITSUBISHI_R_IOLINK:
                    this.InitMitsubishMelsecTable();
                    break;

                case ControllerType.SIEMENS_ET200SP:
                    this.InitSiemensET200SPTable();
                    break;

                default:
                    break;
            }
        }


        //private void InitCardIOTableDataRow()
        //{
        //    this.controllerCardTable.Rows.Clear();

        //    this.controllerCardTable.Rows.Add(1, "MP", "DIO", "MX-MCU-102", 16, "KE1", false, false, false, false, false);
        //    this.controllerCardTable.Rows.Add(2, "MP", "DIO", "MX-MCU-202", 32, "KE2", false, false, false, false, false);
        //    this.controllerCardTable.Rows.Add(3, "MP", "DIO", "MX-MCU-202", 32, "KE3", false, false, false, false, false);
        //    this.controllerCardTable.Rows.Add(4, "MP", "DIO", "MX-MCU-202", 32, "KE4", false, false, false, false, false);
            
        //    this.controllerCardTable.Rows.Add(5, "SB", "RIO", "MX-MCU-102", 32, "KE1", false, false, false, false, false);
        //    this.controllerCardTable.Rows.Add(6, "SB", "RIO", "MX-MCU-102", 32, "KE2", false, false, false, false, false);
        //    this.controllerCardTable.Rows.Add(7, "SB", "RIO", "MX-MCU-102", 32, "KE3", false, false, false, false, false);
        //}

        //private void InitCardTableDataRow()
        //{

        //    this.controllerIoTable.Rows.Clear();

        //    //

        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN13", "2", "X00", "EM", "MAIN PANEL EMO SWITCH", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI2", "CN13", "3", "X01", "AUTO", "MAIN PANEL KEY SWITCH (AUTO)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI3", "CN13", "5", "X02", "MAN", "MAIN PANEL KEY SWITCH (MANUAL)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI4", "CN13", "6", "X03", "RDF", "EQIUPMENT READY FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI5", "CN12", "2", "X04", "LST", "LIFT LIMIT SWITCH", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI6", "CN12", "3", "X05", "TST", "TRAVEL LIMIT SWITCH", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI7", "CN12", "5", "X06", "MFLT", "OPT STATE CHECK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI8", "CN12", "6", "X07", "GOV", "HOIST SAFETY DEVICE", "모델명", "SM", "", "LIFT");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN10", "3", "Y00", "IINH", "TRAVEL, HOIST INHIBIT", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO2", "CN10", "4", "Y01", "IRST", "INVERTER RESET", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO3", "CN10", "7", "Y32", "FCD", "FORCIBLE MODE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO4", "CN10", "8", "Y33", "RDE", "", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO5", "CN11", "3", "Y04", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO6", "CN11", "4", "Y05", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO7", "CN11", "7", "Y06", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO8", "CN11", "8", "Y07", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "7", "X00", "CVOK1", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "8", "X01", "CVOK2", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "9", "X02", "CVOK3", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "10", "X03", "CVOK4", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "11", "X04", "CVOK5", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "12", "X05", "CVOK6", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "13", "X06", "CVOK7", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "14", "X07", "CVOK8", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "7", "X08", "LBMMSF1", "HOIST1 BRAKE MMS TRIP DETECT", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "8", "X09", "TBMMSF1", "TRAVEL1 BRAKE MMS TRIP DETECT", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "9", "X10", "FBMMSF1", "FORK1 BRAKE MMS TRIP DETECT", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "10", "X11", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "모델명", "UCX", "", "TRAV2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "11", "X12", "TD", "TRAVELING DECELERATE", "공통", "", "", "TRAV");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "12", "X13", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "13", "X14", "THP", "TRAVEL HOME POSITION", "공통", "", "", "TRAV");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "14", "X15", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "7", "Y00", "CVNO1", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "8", "Y01", "CVNO2", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "9", "Y32", "CVNO3", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "10", "Y33", "CVNO4", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "11", "Y04", "CVNO5", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "12", "Y05", "CVNO6", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "13", "Y06", "CVNO7", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "14", "Y07", "CVNO8", "STATION 8BIT INTERLOCK", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "7", "Y08", "RED", "TOWER LAMP (RED)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "8", "Y09", "YEL", "TOWER LAMP (YELLOW)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "9", "Y10", "GRN", "TOWER LAMP (GREEN)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "10", "Y11", "BLU", "TOWER LAMP (BLUE)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "11", "Y12", "WHI", "TOWER LAMP (WHITE)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "12", "Y13", "SUD", "TOWER LAMP (BUZZER)", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "13", "Y14", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "14", "Y15", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "7", "X00", "MCF", "OPERATION POWER FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "8", "X01", "MC1F", "MC1 FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "9", "X02", "MCTMF", "TRAVEL MOTOR MC FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "10", "X03", "MCFMF", "FORK1 MOTOR MC FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "11", "X04", "T1PSF", "TRAVEL, FORK1 MOTOR SELECTION STATE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "12", "X05", "T1OSO", "TRAVEL, FORK1 INVERTER OUTPUT STATE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "13", "X06", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "14", "X07", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "7", "X08", "CFLT", "CONVERTER FAULT", "옵션", "회생 유닛", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "8", "X09", "CRD", "CONVERTER READY", "옵션", "회생 유닛", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "9", "X10", "MCF", "MDR MC FEEDBACK", "옵션", "회생 유닛", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "10", "X11", "MCLMF", "HOIST MOTOR MC FEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "11", "X12", "MCFM2F", "FORK2 MOTOR MC FEEEDBACK", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "12", "X13", "T1PSF", "HOIST, FORK2 MOTOR SELECTION STATE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "13", "X14", "T1OSO", "TRAVEL, FORK2 INVERTER OUTPUT STATE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "14", "X15", "FBMMSF2", "FORK2 BRAKE MMS TRIP DETECT", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "7", "Y00", "MCE", "OPERATION POWER MC (MC1, MC2) ON", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "8", "Y01", "MCUB", "UPPER BRAKE MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "9", "Y32", "PLAMP", "PANEL LAMP ON", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "10", "Y33", "PFAN", "PANEL FAN ON", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "11", "Y04", "MCTM", "TRAVEL MOTOR MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "12", "Y05", "MCFM1", "FORK1 MOTOR MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "13", "Y06", "T1FSPC", "FORK1 DIRECTION", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "14", "Y07", "T1SPO", "SPARE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "7", "Y08", "COSE", "CONVERTER / REGENERATIVE UNIT OUTPUT STAGE ENABLE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "8", "Y09", "CENB", "CONVERTER / REGENERATIVE UNIT ENABLE", "옵션", "회생 유닛", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "9", "Y10", "CRST", "CONVERTER / REGENERATIVE UNIT RESET", "옵션", "회생 유닛", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "10", "Y11", "MCLM", "HOIST MOTOR MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "11", "Y12", "MCFM2", "FORK2 MOTOR MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "12", "Y13", "LFSPC", "FORK2 DIRECTION", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "13", "Y14", "LSPO", "SPARE", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "14", "Y15", "MCFB2", "FORK2 BRAKE MC", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "7", "X00", "LBMMSF2", "HOIST2 BRAKE MMS TRIP DETECT", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "8", "X01", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "9", "X02", "PDR", "PANEL DOOR", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "10", "X03", "PTH", "PANEL TEMP", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "11", "X04", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "12", "X05", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "13", "X06", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "14", "X07", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "7", "X08", "GRA", "TILT SENSOR ERROR", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "8", "X09", "DEVICE_FLT", "DEVICE FAULT", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "9", "X10", "TS1-ENB", "Mobile HMI Enabling button", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "10", "X11", "TS2-ENB", "Mobile HMI Enabling button", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "11", "X12", "M_EST", "M-CAGE EMERGENCY SWITCH", "옵션", "M", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "12", "X13", "M_KEYSW", "M-CAGE KEY SWITCH", "옵션", "M", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "13", "X14", "M_FLT", "M-CAGE FAULT", "옵션", "M", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "14", "X15", "M_DOORSW", "M-CAGE DOOR SWITCH", "옵션", "M", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "7", "Y00", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "8", "Y01", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "9", "Y32", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "10", "Y33", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "11", "Y04", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "12", "Y05", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "13", "Y06", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "14", "Y07", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "7", "Y08", "GRA_RST", "TILT SENSOR RESET", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "8", "Y09", "DEVICE_RST", "DEVICE RESET", "미사용", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "9", "Y10", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "10", "Y11", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "11", "Y12", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "12", "Y13", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "13", "Y14", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "14", "Y15", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "7", "X00", "GOX1", "GOODS SENSOR (O, X)", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "8", "X01", "GOXH1", "GOODS SENSOR (O, X) HIGH", "이종화물", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "9", "X02", "GOXM1", "GOODS SENSOR (O, X) MIDDLE", "이종화물", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "10", "X03", "GOXS1", "GOODS SENSOR (O, X) SMALL", "이종화물", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "11", "X04", "GWL1", "GOODS WIDTH LEAVE LEFT", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "12", "X05", "GWR1", "GOODS WIDTH LEAVE RIGHT", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "13", "X06", "RTF", "ROPE TENTION FRONT", "공통", "", "", "LIFT");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "14", "X07", "RTR", "ROPE TENTION REAR", "모델명", "", "SM", "LIFT");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "7", "X08", "GDFL1", "GOODS DEPTH LEAVE FRONT LEFT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "8", "X09", "GDFR1", "GOODS DEPTH LEAVE REAR LEFT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "9", "X10", "GDRL1", "GOODS DEPTH LEAVE FRONT RIGHT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "10", "X11", "GDRR1", "GOODS DEPTH LEAVE REAR RIGHT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "11", "X12", "GHL1", "GOODS HIGHT LEAVE LEFT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "12", "X13", "GHR1", "GOODS HIGHT LEAVE RIGHT", "모델명", "", "UC,UCX", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "13", "X14", "FOKL1", "FORK DETECTOR LEFT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "14", "X15", "FOKR1", "FORK DETECTOR RIGHT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "7", "X16", "FEL1", "FORK END LEFT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "8", "X17", "FER1", "FORK END RIGHT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "9", "X18", "FCL1", "FORK CENTER LEFT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "10", "X19", "FCR1", "FORK CENTER RIGHT", "공통", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "11", "X20", "DSTL1", "GOODS DISTANCE LEFT", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "12", "X21", "DSTR1", "GOODS DISTANCE RIGHT", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "13", "X22", "DSTLE1", "GOODS DISTANCE LEFT EXTENTION", "옵션", "", "D", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "14", "X23", "DSTRE1", "GOODS DISTANCE RIGHT EXTENTION", "옵션", "", "D", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "7", "X24", "RVDR1", "RACK VERTICALITY DETECT RIGHT1", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "8", "X25", "RVDR2", "RACK VERTICALITY DETECT RIGHT2", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "9", "X26", "RVDL1", "RACK VERTICALITY DETECT LEFT1", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "10", "X27", "RVDL2", "RACK VERTICALITY DETECT LEFT2", "공통", "", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "11", "X28", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "12", "X29", "LD", "LIFTING POSITION DECELRATION", "공통", "", "", "LIFT");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "13", "X30", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "14", "X31", "LHP", "LIFTING HOME POSITION", "공통", "", "", "LIFT");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "7", "X00", "GOX2", "FORK2 GOODS SENSOR (O, X)", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "8", "X01", "GOXH2", "FORK2 GOODS SENSOR (O, X) HIGH", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "9", "X02", "GOXM2", "FORK2 GOODS SENSOR (O, X) MIDDLE", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "10", "X03", "GOXS2", "FORK2 GOODS SENSOR (O, X) SMALL", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "11", "X04", "GWL2", "FORK2 GOODS WIDTH LEAVE LEFT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "12", "X05", "GWR2", "FORK2 GOODS WIDTH LEAVE RIGHT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "13", "X06", "GWLe2", "FORK2 GOODS WIDTH LEAVE LEFT EXTENTION", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "14", "X07", "GWRe2", "FORK2 GOODS WIDTH LEAVE RIGHT EXTENTION", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "7", "X08", "GDFL2", "FORK2 GOODS DEPTH LEAVE FRONT LEFT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "8", "X09", "GDFR2", "FORK2 GOODS DEPTH LEAVE REAR LEFT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "9", "X10", "GDRL2", "FORK2 GOODS DEPTH LEAVE FRONT RIGHT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "10", "X11", "GDRR2", "FORK2 GOODS DEPTH LEAVE REAR RIGHT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "11", "X12", "GHL2", "FORK2 GOODS HIGHT LEAVE LEFT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "12", "X13", "GHR2", "FORK2 GOODS HIGHT LEAVE RIGHT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "13", "X14", "FOKL2", "FORK2 DETECTOR LEFT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "14", "X15", "FOKR2", "FORK2 DETECTOR RIGHT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "7", "X16", "FEL2", "FORK2 END LEFT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "8", "X17", "FER2", "FORK2 END RIGHT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "9", "X18", "FCL2", "FORK2 CENTER LEFT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "10", "X19", "FCR2", "FORK2 CENTER RIGHT", "옵션", "x2", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "11", "X20", "DSTL2", "FORK2 GOODS DISTANCE LEFT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "12", "X21", "DSTR2", "FORK2 GOODS DISTANCE RIGHT", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "13", "X22", "DSTLe2", "FORK2 GOODS DISTANCE LEFT EXTENTION", "옵션", "x2", "D", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "14", "X23", "DSTRe2", "FORK2 GOODS DISTANCE RIGHT EXTENTION", "옵션", "x2", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "7", "X24", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "8", "X25", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "9", "X26", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "10", "X27", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "11", "X28", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "12", "X29", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "13", "X30", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "14", "X31", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "7", "X00", "FML1", "FORK1 MIDDLE LEFT", "3POS", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "8", "X01", "FMR1", "FORK1 MIDDLE RIGHT", "3POS", "", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "9", "X02", "FHL1", "FORK HALF LEFT", "옵션", "D", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "10", "X03", "FHR1", "FORK HALF RIGHT", "옵션", "D", "", "FORK");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "11", "X04", "FML2", "FORK2 MIDDLE LEFT", "3POS", "", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "12", "X05", "FMR2", "FORK2 MIDDLE RIGHT", "3POS", "", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "13", "X06", "FHL2", "FORK2 HALF LEFT", "옵션", "x2,D", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "14", "X07", "FHR2", "FORK2 HALF RIGHT", "옵션", "x2,D", "", "FORK2");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "7", "X08", "ODSTL1", "GOODS OUT DISTANCE LEFET", "옵션", "D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "8", "X09", "ODSTR1", "GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "9", "X10", "DSTLR1", "GOODS DISTANCE LEFT REAR", "옵션", "D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "10", "X11", "DSTRR1", "GOODS DISTANCE RIGHT REAR", "옵션", "D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "11", "X12", "ODSTL2", "FORK2 GOODS OUT DISTANCE LEFET", "옵션", "x2,D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "12", "X13", "ODSTR2", "FORK2 GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "x2,D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "13", "X14", "DSTLR2", "FORK2 GOODS DISTANCE LEFT REAR", "옵션", "x2,D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "14", "X15", "DSTRR2", "FORK2 GOODS DISTANCE RIGHT REAR", "옵션", "x2,D", "", "CARR");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "7", "X16", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "8", "X17", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "9", "X18", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "10", "X19", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "11", "X20", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "12", "X21", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "13", "X22", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "14", "X23", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "7", "X24", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "8", "X25", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "9", "X26", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "10", "X27", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "11", "X28", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "12", "X29", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "13", "X30", "", "", "", "", "", "");
        //    this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "14", "X31", "", "", "", "", "", "");

        //}


        private void InitBrakeTable()
        {
            this.brakeTalbe.Columns.Add(new DataColumn("functionTxt", typeof(string)));
            this.brakeTalbe.Columns.Add(new DataColumn("valueBool", typeof(bool)));


            this.brakeTalbe.Rows.Add("LIFT", true);
            this.brakeTalbe.Rows.Add("TRAV", false);
            this.brakeTalbe.Rows.Add("TRAV2", false);
            this.brakeTalbe.Rows.Add("FORK", false);
            this.brakeTalbe.Rows.Add("FORK2", false);
        }


        private void InitCardTable()
        {
            this.controllerCardTable.Columns.Add(new DataColumn("NO", typeof(int)));
            this.controllerCardTable.Columns.Add(new DataColumn("LOCATION", typeof(string)));
            this.controllerCardTable.Columns.Add(new DataColumn("TYPE1", typeof(string)));
            this.controllerCardTable.Columns.Add(new DataColumn("PARTS", typeof(string)));
            this.controllerCardTable.Columns.Add(new DataColumn("POINT", typeof(int)));
            this.controllerCardTable.Columns.Add(new DataColumn("DT", typeof(string)));

            this.controllerCardTable.Columns.Add(new DataColumn("IFB1", typeof(bool)));
            this.controllerCardTable.Columns.Add(new DataColumn("IFB2", typeof(bool)));
            this.controllerCardTable.Columns.Add(new DataColumn("IFB3", typeof(bool)));
            this.controllerCardTable.Columns.Add(new DataColumn("IFB4", typeof(bool)));
            this.controllerCardTable.Columns.Add(new DataColumn("8BIT", typeof(bool)));

        }

        private void InitCardIOTable()
        {
            this.controllerIoTable.Columns.Add(new DataColumn("PARTS", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("LOCATION", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("DT", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("TYPE1", typeof(string)));

            this.controllerIoTable.Columns.Add(new DataColumn("TYPE2", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("CN.", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("NO.", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("ADD.", typeof(string)));


            this.controllerIoTable.Columns.Add(new DataColumn("SIGNAL", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("DESCRIPTION", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("구분", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("포함조건", typeof(string)));

            this.controllerIoTable.Columns.Add(new DataColumn("제외조건", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("기능", typeof(string)));
            this.controllerIoTable.Columns.Add(new DataColumn("타입", typeof(string)));

            this.controllerIoTable.Columns.Add(new DataColumn("센서", typeof(string)));

        }

        private void InitMitsubishMelsecTable()
        {
            this.controllerIoTable.Rows.Clear();

            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "1", "X1000", "EM", "MAIN PANEL EMO SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "2", "X1001", "AUTO", "MAIN PANEL KEY SWITCH (AUTO)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "3", "X1002", "MAN", "MAIN PANEL KEY SWITCH (MANUAL)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "4", "X1003", "RDF", "EQIUPMENT READY FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "5", "X1004", "LST", "LIFT LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "6", "X1005", "TST", "TRAVEL LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "7", "X1006", "MFLT", "OPT STATE CHECK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "8", "X1007", "GOV", "HOIST SAFETY DEVICE", "모델명", "SM", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "9", "X1008", " ", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "10", "X1009", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "11", "X100A", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "12", "X100B", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "13", "X100C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "14", "X100D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "15", "X100E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DI1", "", "16", "X100F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "17", "Y1010", "IINH", "TRAVEL, HOIST INHIBIT", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "18", "Y1011", "IRST", "INVERTER RESET", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "19", "Y1012", "FCD", "FORCIBLE MODE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "20", "Y1013", "RDE", "EQIUPMENT READY", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "21", "Y1014", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "22", "Y1015", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "23", "Y1016", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "24", "Y1017", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "25", "Y1018", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "26", "Y1019", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "27", "Y101A", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "28", "Y101B", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "29", "Y101C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "30", "Y101D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "31", "Y101E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE6", "DIO", "DO1", "", "32", "Y101F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "1", "X1020", "CVOK1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "2", "X1021", "CVOK2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "3", "X1022", "CVOK3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "4", "X1023", "CVOK4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "5", "X1024", "CVOK5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "6", "X1025", "CVOK6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "7", "X1026", "CVOK7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "8", "X1027", "CVOK8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "9", "X1028", "LBMMSF1", "HOIST1 BRAKE MMS TRIP DETECT", "", "", "", "LIFT", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "10", "X1029", "TBMMSF1", "TRAVEL1 BRAKE MMS TRIP DETECT", "", "", "", "TRAV", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "11", "X102A", "FBMMSF1", "FORK1 BRAKE MMS TRIP DETECT", "", "", "", "FORK", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "12", "X102B", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "모델명", "UCX", "", "TRAV2", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "13", "X102C", "TD", "TRAVELING DECELERATE", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "14", "X102D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "15", "X102E", "THP", "TRAVEL HOME POSITION", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DI2", "", "16", "X102F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "17", "Y1030", "CVNO1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "18", "Y1031", "CVNO2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "19", "Y1032", "CVNO3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "20", "Y1033", "CVNO4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "21", "Y1034", "CVNO5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "22", "Y1035", "CVNO6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "23", "Y1036", "CVNO7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "24", "Y1037", "CVNO8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "25", "Y1038", "RED", "TOWER LAMP (RED)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "26", "Y1039", "YEL", "TOWER LAMP (YELLOW)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "27", "Y103A", "GRN", "TOWER LAMP (GREEN)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "28", "Y103B", "BLU", "TOWER LAMP (BLUE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "29", "Y103C", "WHI", "TOWER LAMP (WHITE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "30", "Y103D", "SUD", "TOWER LAMP (BUZZER)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "31", "Y103E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE7", "DIO", "DO2", "", "32", "Y103F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "1", "X1040", "MCF", "OPERATION POWER FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "2", "X1041", "MC1F", "MC1 FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "3", "X1042", "MCTMF", "TRAVEL MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "4", "X1043", "MCFMF", "FORK1 MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "5", "X1044", "T1PSF", "TRAVEL, FORK1 MOTOR SELECTION STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "6", "X1045", "T1OSO", "TRAVEL, FORK1 INVERTER OUTPUT STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "7", "X1046", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "8", "X1047", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "9", "X1048", "CFLT", "CONVERTER FAULT", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "10", "X1049", "CRD", "CONVERTER READY", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "11", "X104A", "MCF", "MDR MC FEEDBACK", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "12", "X104B", "MCLMF", "HOIST MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "13", "X104C", "MCFM2F", "FORK2 MOTOR MC FEEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "14", "X104D", "T1PSF", "HOIST, FORK2 MOTOR SELECTION STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "15", "X104E", "T1OSO", "TRAVEL, FORK2 INVERTER OUTPUT STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DI3", "", "16", "X104F", "FBMMSF2", "FORK2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "17", "Y1050", "MCE", "OPERATION POWER MC (MC1, MC2) ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "18", "Y1051", "MCUB", "UPPER BRAKE MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "19", "Y1052", "PLAMP", "PANEL LAMP ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "20", "Y1053", "PFAN", "PANEL FAN ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "21", "Y1054", "MCTM", "TRAVEL MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "22", "Y1055", "MCFM1", "FORK1 MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "23", "Y1056", "T1FSPC", "FORK1 DIRECTION", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "24", "Y1057", "T1SPO", "SPARE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "25", "Y1058", "COSE", "CONVERTER / REGENERATIVE UNIT OUTPUT STAGE ENABLE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "26", "Y1059", "CENB", "CONVERTER / REGENERATIVE UNIT ENABLE", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "27", "Y105A", "CRST", "CONVERTER / REGENERATIVE UNIT RESET", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "28", "Y105B", "MCLM", "HOIST MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "29", "Y105C", "MCFM2", "FORK2 MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "30", "Y105D", "LFSPC", "FORK2 DIRECTION", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "31", "Y105E", "LSPO", "SPARE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE8", "DIO", "DO3", "", "32", "Y105F", "MCFB2", "FORK2 BRAKE MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "1", "X1060", "LBMMSF2", "HOIST2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "2", "X1061", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "3", "X1062", "PDR", "PANEL DOOR", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "4", "X1063", "PTH", "PANEL TEMP", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "5", "X1064", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "6", "X1065", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "7", "X1066", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "8", "X1067", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "9", "X1068", "GRA", "TILT SENSOR ERROR", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "10", "X1069", "DEVICE_FLT", "DEVICE FAULT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "11", "X106A", "TS1-ENB", "Mobile HMI Enabling button", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "12", "X106B", "TS2-ENB", "Mobile HMI Enabling button", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "13", "X106C", "M_EST", "M-CAGE EMERGENCY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "14", "X106D", "M_KEYSW", "M-CAGE KEY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "15", "X106E", "M_FLT", "M-CAGE FAULT", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DI4", "", "16", "X106F", "M_DOORSW", "M-CAGE DOOR SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "17", "Y1070", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "18", "Y1071", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "19", "Y1072", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "20", "Y1073", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "21", "Y1074", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "22", "Y1075", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "23", "Y1076", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "24", "Y1077", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "25", "Y1078", "GRA_RST", "TILT SENSOR RESET", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "26", "Y1079", "DEVICE_RST", "DEVICE RESET", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "27", "Y107A", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "28", "Y107B", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "29", "Y107C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "30", "Y107D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "31", "Y107E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DHT32N", "MP", "KE9", "DIO", "DO4", "", "32", "Y107F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "1", "X1100", "GOX1", "GOODS SENSOR (O, X)", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "2", "X1101", "GOXH1", "GOODS SENSOR (O, X) HIGH", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "3", "X1102", "GOXM1", "GOODS SENSOR (O, X) MIDDLE", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "4", "X1103", "GOXS1", "GOODS SENSOR (O, X) SMALL", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "5", "X1104", "GWL1", "GOODS WIDTH LEAVE LEFT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "6", "X1105", "GWR1", "GOODS WIDTH LEAVE RIGHT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "7", "X1106", "RTF", "ROPE TENTION FRONT", "공통", "", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "8", "X1107", "RTR", "ROPE TENTION REAR", "모델명", "", "SM", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "9", "X1108", "GDFL1", "GOODS DEPTH LEAVE FRONT LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "10", "X1109", "GDFR1", "GOODS DEPTH LEAVE REAR LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "11", "X110A", "GDRL1", "GOODS DEPTH LEAVE FRONT RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "12", "X110B", "GDRR1", "GOODS DEPTH LEAVE REAR RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "13", "X110C", "GHL1", "GOODS HIGHT LEAVE LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "14", "X110D", "GHR1", "GOODS HIGHT LEAVE RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "15", "X110E", "FOKL1", "FORK DETECTOR LEFT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI1", "", "16", "X110F", "FOKR1", "FORK DETECTOR RIGHT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "17", "X1110", "FEL1", "FORK END LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "18", "X1111", "FER1", "FORK END RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "19", "X1112", "FCL1", "FORK CENTER LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "20", "X1113", "FCR1", "FORK CENTER RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "21", "X1114", "DSTL1", "GOODS DISTANCE LEFT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "22", "X1115", "DSTR1", "GOODS DISTANCE RIGHT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "23", "X1116", "DSTLE1", "GOODS DISTANCE LEFT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "24", "X1117", "DSTRE1", "GOODS DISTANCE RIGHT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "25", "X1118", "RVDR1", "RACK VERTICALITY DETECT RIGHT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "26", "X1119", "RVDR2", "RACK VERTICALITY DETECT RIGHT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "27", "X111A", "RVDL1", "RACK VERTICALITY DETECT LEFT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "28", "X111B", "RVDL2", "RACK VERTICALITY DETECT LEFT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "29", "X111C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "30", "X111D", "LD", "LIFTING POSITION DECELRATION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "31", "X111E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE1", "RIO", "DI2", "", "32", "X111F", "LHP", "LIFTING HOME POSITION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "1", "X1120", "GOX2", "FORK2 GOODS SENSOR (O, X)", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "2", "X1121", "GOXH2", "FORK2 GOODS SENSOR (O, X) HIGH", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "3", "X1122", "GOXM2", "FORK2 GOODS SENSOR (O, X) MIDDLE", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "4", "X1123", "GOXS2", "FORK2 GOODS SENSOR (O, X) SMALL", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "5", "X1124", "GWL2", "FORK2 GOODS WIDTH LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "6", "X1125", "GWR2", "FORK2 GOODS WIDTH LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "7", "X1126", "GWLe2", "FORK2 GOODS WIDTH LEAVE LEFT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "8", "X1127", "GWRe2", "FORK2 GOODS WIDTH LEAVE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "9", "X1128", "GDFL2", "FORK2 GOODS DEPTH LEAVE FRONT LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "10", "X1129", "GDFR2", "FORK2 GOODS DEPTH LEAVE REAR LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "11", "X112A", "GDRL2", "FORK2 GOODS DEPTH LEAVE FRONT RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "12", "X112B", "GDRR2", "FORK2 GOODS DEPTH LEAVE REAR RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "13", "X112C", "GHL2", "FORK2 GOODS HIGHT LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "14", "X112D", "GHR2", "FORK2 GOODS HIGHT LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "15", "X112E", "FOKL2", "FORK2 DETECTOR LEFT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI3", "", "16", "X112F", "FOKR2", "FORK2 DETECTOR RIGHT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "17", "X1130", "FEL2", "FORK2 END LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "18", "X1131", "FER2", "FORK2 END RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "19", "X1132", "FCL2", "FORK2 CENTER LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "20", "X1133", "FCR2", "FORK2 CENTER RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "21", "X1134", "DSTL2", "FORK2 GOODS DISTANCE LEFT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "22", "X1135", "DSTR2", "FORK2 GOODS DISTANCE RIGHT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "23", "X1136", "DSTLe2", "FORK2 GOODS DISTANCE LEFT EXTENTION", "옵션", "x2", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "24", "X1137", "DSTRe2", "FORK2 GOODS DISTANCE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "25", "X1138", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "26", "X1139", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "27", "X113A", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "28", "X113B", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "29", "X113C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "30", "X113D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "31", "X113E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE2", "RIO", "DI4", "", "32", "X113F", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "1", "X1140", "FML1", "FORK1 MIDDLE LEFT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "2", "X1141", "FMR1", "FORK1 MIDDLE RIGHT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "3", "X1142", "FHL1", "FORK HALF LEFT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "4", "X1143", "FHR1", "FORK HALF RIGHT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "5", "X1144", "FML2", "FORK2 MIDDLE LEFT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "6", "X1145", "FMR2", "FORK2 MIDDLE RIGHT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "7", "X1146", "FHL2", "FORK2 HALF LEFT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "8", "X1147", "FHR2", "FORK2 HALF RIGHT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "9", "X1148", "ODSTL1", "GOODS OUT DISTANCE LEFET", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "10", "X1149", "ODSTR1", "GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "11", "X114A", "DSTLR1", "GOODS DISTANCE LEFT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "12", "X114B", "DSTRR1", "GOODS DISTANCE RIGHT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "13", "X114C", "ODSTL2", "FORK2 GOODS OUT DISTANCE LEFET", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "14", "X114D", "ODSTR2", "FORK2 GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "15", "X114E", "DSTLR2", "FORK2 GOODS DISTANCE LEFT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI5", "", "16", "X114F", "DSTRR2", "FORK2 GOODS DISTANCE RIGHT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "17", "X1150", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "18", "X1151", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "19", "X1152", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "20", "X1153", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "21", "X1154", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "22", "X1155", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "23", "X1156", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "24", "X1157", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "25", "X1158", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "26", "X1159", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "27", "X115A", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "28", "X115B", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "29", "X115C", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "30", "X115D", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "31", "X115E", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("CRT-DIT32N", "SB", "KE3", "RIO", "DI4", "", "32", "X115F", "", "", "", "", "", "", "", "sen");


            //
            this.controllerCardTable.Rows.Clear();

            var qury = from item in this.controllerIoTable.AsEnumerable()
                       group item by new
                       {
                           Location = item.Field<string>("LOCATION"),
                           Type1 = item.Field<string>("TYPE1"),
                           Parts = item.Field<string>("PARTS"),
                           Dt = item.Field<string>("DT"),

                       } into itemGoup
                       select new
                       {
                           Location = itemGoup.Key.Location,
                           Type1 = itemGoup.Key.Type1,
                           Parts = itemGoup.Key.Parts,
                           Dt = itemGoup.Key.Dt,
                           Point = itemGoup.Count()
                       };

            int i = 1;
            foreach(var item in qury)
            {
                this.controllerCardTable.Rows.Add(i++, item.Location, item.Type1, item.Parts, item.Point, item.Dt, false, false, false, false, false);
            }
        }

        private void InitMovexMicomTable()
        {
            this.controllerIoTable.Rows.Clear();

            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN13", "2", "X00", "EM", "MAIN PANEL EMO SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN13", "3", "X01", "AUTO", "MAIN PANEL KEY SWITCH (AUTO)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN13", "5", "X02", "MAN", "MAIN PANEL KEY SWITCH (MANUAL)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN13", "6", "X03", "RDF", "EQIUPMENT READY FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN12", "2", "X04", "LST", "LIFT LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN12", "3", "X05", "TST", "TRAVEL LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN12", "5", "X06", "MFLT", "OPT STATE CHECK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DI1", "CN12", "6", "X07", "GOV", "HOIST SAFETY DEVICE", "모델명", "SM", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN10", "3", "Y00", "IINH", "TRAVEL, HOIST INHIBIT", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN10", "4", "Y01", "IRST", "INVERTER RESET", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN10", "7", "Y32", "FCD", "FORCIBLE MODE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN10", "8", "Y33", "RDE", "EQIUPMENT READY", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN11", "3", "Y04", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN11", "4", "Y05", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN11", "7", "Y06", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-MCU-102", "MP", "KE1", "DIO", "DO1", "CN11", "8", "Y07", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "7", "X00", "CVOK1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "8", "X01", "CVOK2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "9", "X02", "CVOK3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "10", "X03", "CVOK4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "11", "X04", "CVOK5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "12", "X05", "CVOK6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "13", "X06", "CVOK7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN4", "14", "X07", "CVOK8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "7", "X08", "LBMMSF1", "HOIST1 BRAKE MMS TRIP DETECT", "", "", "", "LIFT", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "8", "X09", "TBMMSF1", "TRAVEL1 BRAKE MMS TRIP DETECT", "", "", "", "TRAV", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "9", "X10", "FBMMSF1", "FORK1 BRAKE MMS TRIP DETECT", "", "", "", "FORK", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "10", "X11", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "모델명", "UCX", "", "TRAV2", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "11", "X12", "TD", "TRAVELING DECELERATE", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "12", "X13", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "13", "X14", "THP", "TRAVEL HOME POSITION", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DI2", "CN5", "14", "X15", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "7", "Y00", "CVNO1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "8", "Y01", "CVNO2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "9", "Y32", "CVNO3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "10", "Y33", "CVNO4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "11", "Y04", "CVNO5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "12", "Y05", "CVNO6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "13", "Y06", "CVNO7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN6", "14", "Y07", "CVNO8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "7", "Y08", "RED", "TOWER LAMP (RED)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "8", "Y09", "YEL", "TOWER LAMP (YELLOW)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "9", "Y10", "GRN", "TOWER LAMP (GREEN)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "10", "Y11", "BLU", "TOWER LAMP (BLUE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "11", "Y12", "WHI", "TOWER LAMP (WHITE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "12", "Y13", "SUD", "TOWER LAMP (BUZZER)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "13", "Y14", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE2", "DIO", "DO2", "CN7", "14", "Y15", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "7", "X00", "MCF", "OPERATION POWER FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "8", "X01", "MC1F", "MC1 FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "9", "X02", "MCTMF", "TRAVEL MOTOR MC FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "10", "X03", "MCFMF", "FORK1 MOTOR MC FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "11", "X04", "T1PSF", "TRAVEL, FORK1 MOTOR SELECTION STATE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "12", "X05", "T1OSO", "TRAVEL, FORK1 INVERTER OUTPUT STATE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "13", "X06", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN4", "14", "X07", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "7", "X08", "CFLT", "CONVERTER FAULT", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "8", "X09", "CRD", "CONVERTER READY", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "9", "X10", "MCF", "MDR MC FEEDBACK", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "10", "X11", "MCLMF", "HOIST MOTOR MC FEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "11", "X12", "MCFM2F", "FORK2 MOTOR MC FEEEDBACK", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "12", "X13", "T1PSF", "HOIST, FORK2 MOTOR SELECTION STATE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "13", "X14", "T1OSO", "TRAVEL, FORK2 INVERTER OUTPUT STATE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DI3", "CN5", "14", "X15", "FBMMSF2", "FORK2 BRAKE MMS TRIP DETECT", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "7", "Y00", "MCE", "OPERATION POWER MC (MC1, MC2) ON", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "8", "Y01", "MCUB", "UPPER BRAKE MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "9", "Y32", "PLAMP", "PANEL LAMP ON", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "10", "Y33", "PFAN", "PANEL FAN ON", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "11", "Y04", "MCTM", "TRAVEL MOTOR MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "12", "Y05", "MCFM1", "FORK1 MOTOR MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "13", "Y06", "T1FSPC", "FORK1 DIRECTION", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN6", "14", "Y07", "T1SPO", "SPARE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "7", "Y08", "COSE", "CONVERTER / REGENERATIVE UNIT OUTPUT STAGE ENABLE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "8", "Y09", "CENB", "CONVERTER / REGENERATIVE UNIT ENABLE", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "9", "Y10", "CRST", "CONVERTER / REGENERATIVE UNIT RESET", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "10", "Y11", "MCLM", "HOIST MOTOR MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "11", "Y12", "MCFM2", "FORK2 MOTOR MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "12", "Y13", "LFSPC", "FORK2 DIRECTION", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "13", "Y14", "LSPO", "SPARE", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE3", "DIO", "DO3", "CN7", "14", "Y15", "MCFB2", "FORK2 BRAKE MC", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "7", "X00", "LBMMSF2", "HOIST2 BRAKE MMS TRIP DETECT", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "8", "X01", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "9", "X02", "PDR", "PANEL DOOR", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "10", "X03", "PTH", "PANEL TEMP", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "11", "X04", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "12", "X05", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "13", "X06", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN4", "14", "X07", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "7", "X08", "GRA", "TILT SENSOR ERROR", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "8", "X09", "DEVICE_FLT", "DEVICE FAULT", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "9", "X10", "TS1-ENB", "Mobile HMI Enabling button", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "10", "X11", "TS2-ENB", "Mobile HMI Enabling button", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "11", "X12", "M_EST", "M-CAGE EMERGENCY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "12", "X13", "M_KEYSW", "M-CAGE KEY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "13", "X14", "M_FLT", "M-CAGE FAULT", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DI4", "CN5", "14", "X15", "M_DOORSW", "M-CAGE DOOR SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "7", "Y00", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "8", "Y01", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "9", "Y32", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "10", "Y33", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "11", "Y04", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "12", "Y05", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "13", "Y06", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN6", "14", "Y07", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "7", "Y08", "GRA_RST", "TILT SENSOR RESET", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "8", "Y09", "DEVICE_RST", "DEVICE RESET", "미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "9", "Y10", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "10", "Y11", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "11", "Y12", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "12", "Y13", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "13", "Y14", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-202", "MP", "KE4", "DIO", "DO4", "CN7", "14", "Y15", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "7", "X00", "GOX1", "GOODS SENSOR (O, X)", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "8", "X01", "GOXH1", "GOODS SENSOR (O, X) HIGH", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "9", "X02", "GOXM1", "GOODS SENSOR (O, X) MIDDLE", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "10", "X03", "GOXS1", "GOODS SENSOR (O, X) SMALL", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "11", "X04", "GWL1", "GOODS WIDTH LEAVE LEFT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "12", "X05", "GWR1", "GOODS WIDTH LEAVE RIGHT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "13", "X06", "RTF", "ROPE TENTION FRONT", "공통", "", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN4", "14", "X07", "RTR", "ROPE TENTION REAR", "모델명", "", "SM", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "7", "X08", "GDFL1", "GOODS DEPTH LEAVE FRONT LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "8", "X09", "GDFR1", "GOODS DEPTH LEAVE REAR LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "9", "X10", "GDRL1", "GOODS DEPTH LEAVE FRONT RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "10", "X11", "GDRR1", "GOODS DEPTH LEAVE REAR RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "11", "X12", "GHL1", "GOODS HIGHT LEAVE LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "12", "X13", "GHR1", "GOODS HIGHT LEAVE RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "13", "X14", "FOKL1", "FORK DETECTOR LEFT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DI1", "CN5", "14", "X15", "FOKR1", "FORK DETECTOR RIGHT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "7", "X16", "FEL1", "FORK END LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "8", "X17", "FER1", "FORK END RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "9", "X18", "FCL1", "FORK CENTER LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "10", "X19", "FCR1", "FORK CENTER RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "11", "X20", "DSTL1", "GOODS DISTANCE LEFT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "12", "X21", "DSTR1", "GOODS DISTANCE RIGHT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "13", "X22", "DSTLE1", "GOODS DISTANCE LEFT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN6", "14", "X23", "DSTRE1", "GOODS DISTANCE RIGHT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "7", "X24", "RVDR1", "RACK VERTICALITY DETECT RIGHT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "8", "X25", "RVDR2", "RACK VERTICALITY DETECT RIGHT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "9", "X26", "RVDL1", "RACK VERTICALITY DETECT LEFT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "10", "X27", "RVDL2", "RACK VERTICALITY DETECT LEFT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "11", "X28", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "12", "X29", "LD", "LIFTING POSITION DECELRATION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "13", "X30", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE1", "RIO", "DO1", "CN7", "14", "X31", "LHP", "LIFTING HOME POSITION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "7", "X00", "GOX2", "FORK2 GOODS SENSOR (O, X)", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "8", "X01", "GOXH2", "FORK2 GOODS SENSOR (O, X) HIGH", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "9", "X02", "GOXM2", "FORK2 GOODS SENSOR (O, X) MIDDLE", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "10", "X03", "GOXS2", "FORK2 GOODS SENSOR (O, X) SMALL", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "11", "X04", "GWL2", "FORK2 GOODS WIDTH LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "12", "X05", "GWR2", "FORK2 GOODS WIDTH LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "13", "X06", "GWLe2", "FORK2 GOODS WIDTH LEAVE LEFT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN4", "14", "X07", "GWRe2", "FORK2 GOODS WIDTH LEAVE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "7", "X08", "GDFL2", "FORK2 GOODS DEPTH LEAVE FRONT LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "8", "X09", "GDFR2", "FORK2 GOODS DEPTH LEAVE REAR LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "9", "X10", "GDRL2", "FORK2 GOODS DEPTH LEAVE FRONT RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "10", "X11", "GDRR2", "FORK2 GOODS DEPTH LEAVE REAR RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "11", "X12", "GHL2", "FORK2 GOODS HIGHT LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "12", "X13", "GHR2", "FORK2 GOODS HIGHT LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "13", "X14", "FOKL2", "FORK2 DETECTOR LEFT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DI2", "CN5", "14", "X15", "FOKR2", "FORK2 DETECTOR RIGHT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "7", "X16", "FEL2", "FORK2 END LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "8", "X17", "FER2", "FORK2 END RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "9", "X18", "FCL2", "FORK2 CENTER LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "10", "X19", "FCR2", "FORK2 CENTER RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "11", "X20", "DSTL2", "FORK2 GOODS DISTANCE LEFT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "12", "X21", "DSTR2", "FORK2 GOODS DISTANCE RIGHT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "13", "X22", "DSTLe2", "FORK2 GOODS DISTANCE LEFT EXTENTION", "옵션", "x2", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN6", "14", "X23", "DSTRe2", "FORK2 GOODS DISTANCE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "7", "X24", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "8", "X25", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "9", "X26", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "10", "X27", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "11", "X28", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "12", "X29", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "13", "X30", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE2", "RIO", "DO2", "CN7", "14", "X31", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "7", "X00", "FML1", "FORK1 MIDDLE LEFT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "8", "X01", "FMR1", "FORK1 MIDDLE RIGHT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "9", "X02", "FHL1", "FORK HALF LEFT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "10", "X03", "FHR1", "FORK HALF RIGHT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "11", "X04", "FML2", "FORK2 MIDDLE LEFT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "12", "X05", "FMR2", "FORK2 MIDDLE RIGHT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "13", "X06", "FHL2", "FORK2 HALF LEFT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN4", "14", "X07", "FHR2", "FORK2 HALF RIGHT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "7", "X08", "ODSTL1", "GOODS OUT DISTANCE LEFET", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "8", "X09", "ODSTR1", "GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "9", "X10", "DSTLR1", "GOODS DISTANCE LEFT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "10", "X11", "DSTRR1", "GOODS DISTANCE RIGHT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "11", "X12", "ODSTL2", "FORK2 GOODS OUT DISTANCE LEFET", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "12", "X13", "ODSTR2", "FORK2 GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "13", "X14", "DSTLR2", "FORK2 GOODS DISTANCE LEFT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DI3", "CN5", "14", "X15", "DSTRR2", "FORK2 GOODS DISTANCE RIGHT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "7", "X16", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "8", "X17", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "9", "X18", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "10", "X19", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "11", "X20", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "12", "X21", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "13", "X22", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN6", "14", "X23", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "7", "X24", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "8", "X25", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "9", "X26", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "10", "X27", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "11", "X28", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "12", "X29", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "13", "X30", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("MX-DIO-102", "SB", "KE3", "RIO", "DO3", "CN7", "14", "X31", "", "", "", "", "", "", "", "sen");




            //
            this.controllerCardTable.Rows.Clear();

            var qury = from item in this.controllerIoTable.AsEnumerable()
                       group item by new
                       {
                           Location = item.Field<string>("LOCATION"),
                           Type1 = item.Field<string>("TYPE1"),
                           Parts = item.Field<string>("PARTS"),
                           Dt = item.Field<string>("DT"),

                       } into itemGoup
                       select new
                       {
                           Location = itemGoup.Key.Location,
                           Type1 = itemGoup.Key.Type1,
                           Parts = itemGoup.Key.Parts,
                           Dt = itemGoup.Key.Dt,
                           Point = itemGoup.Count()
                       };

            int i = 1;
            foreach (var item in qury)
            {
                this.controllerCardTable.Rows.Add(i++, item.Location, item.Type1, item.Parts, item.Point, item.Dt, false, false, false, false, false);
            }
        }

        private void InitSiemensET200SPTable()
        {
            this.controllerIoTable.Rows.Clear();

            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "1", "I0.0", "EM", "MAIN PANEL EMO SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "2", "I0.1", "AUTO", "MAIN PANEL KEY SWITCH (AUTO)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "3", "I0.2", "MAN", "MAIN PANEL KEY SWITCH (MANUAL)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "4", "I0.3", "RDF", "EQIUPMENT READY FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "5", "I0.4", "LST", "LIFT LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "6", "I0.5", "TST", "TRAVEL LIMIT SWITCH", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "7", "I0.6", "MFLT", "OPT STATE CHECK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "8", "I0.7", "GOV", "HOIST SAFETY DEVICE", "모델명", "SM", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "9", "I1.0", " ", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "10", "I1.1", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "11", "I1.2", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "12", "I1.3", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "13", "I1.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "14", "I1.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "15", "I1.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE2", "DIO", "DI1", "", "16", "I1.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "1", "Q0.0", "IINH", "TRAVEL, HOIST INHIBIT", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "2", "Q0.1", "IRST", "INVERTER RESET", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "3", "Q0.2", "FCD", "FORCIBLE MODE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "4", "Q0.3", "RDE", "EQIUPMENT READY", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "5", "Q0.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "6", "Q0.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "7", "Q0.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "8", "Q0.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "9", "Q1.0", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "10", "Q1.1", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "11", "Q1.2", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "12", "Q1.3", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "13", "Q1.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "14", "Q1.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "15", "Q1.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE3", "DIO", "DO1", "", "16", "Q1.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "1", "I2.0", "CVOK1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "2", "I2.1", "CVOK2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "3", "I2.2", "CVOK3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "4", "I2.3", "CVOK4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "5", "I2.4", "CVOK5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "6", "I2.5", "CVOK6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "7", "I2.6", "CVOK7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "8", "I2.7", "CVOK8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "9", "I3.0", "LBMMSF1", "HOIST1 BRAKE MMS TRIP DETECT", "", "", "", "LIFT", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "10", "I3.1", "TBMMSF1", "TRAVEL1 BRAKE MMS TRIP DETECT", "", "", "", "TRAV", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "11", "I3.2", "FBMMSF1", "FORK1 BRAKE MMS TRIP DETECT", "", "", "", "FORK", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "12", "I3.3", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "모델명", "UCX", "", "TRAV2", "AUX-C", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "13", "I3.4", "TD", "TRAVELING DECELERATE", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "14", "I3.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "15", "I3.6", "THP", "TRAVEL HOME POSITION", "공통", "", "", "TRAV", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE4", "DIO", "DI2", "", "16", "I3.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "1", "Q2.0", "CVNO1", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "2", "Q2.1", "CVNO2", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "3", "Q2.2", "CVNO3", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "4", "Q2.3", "CVNO4", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "5", "Q2.4", "CVNO5", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "6", "Q2.5", "CVNO6", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "7", "Q2.6", "CVNO7", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "8", "Q2.7", "CVNO8", "STATION 8BIT INTERLOCK", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "9", "Q3.0", "RED", "TOWER LAMP (RED)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "10", "Q3.1", "YEL", "TOWER LAMP (YELLOW)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "11", "Q3.2", "GRN", "TOWER LAMP (GREEN)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "12", "Q3.3", "BLU", "TOWER LAMP (BLUE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "13", "Q3.4", "WHI", "TOWER LAMP (WHITE)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "14", "Q3.5", "SUD", "TOWER LAMP (BUZZER)", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "15", "Q3.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE5", "DIO", "DO2", "", "16", "Q3.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "1", "I4.0", "MCF", "OPERATION POWER FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "2", "I4.1", "MC1F", "MC1 FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "3", "I4.2", "MCTMF", "TRAVEL MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "4", "I4.3", "MCFMF", "FORK1 MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "5", "I4.4", "T1PSF", "TRAVEL, FORK1 MOTOR SELECTION STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "6", "I4.5", "T1OSO", "TRAVEL, FORK1 INVERTER OUTPUT STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "7", "I4.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "8", "I4.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "9", "I5.0", "CFLT", "CONVERTER FAULT", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "10", "I5.1", "CRD", "CONVERTER READY", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "11", "I5.2", "MCF", "MDR MC FEEDBACK", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "12", "I5.3", "MCLMF", "HOIST MOTOR MC FEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "13", "I5.4", "MCFM2F", "FORK2 MOTOR MC FEEEDBACK", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "14", "I5.5", "T1PSF", "HOIST, FORK2 MOTOR SELECTION STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "15", "I5.6", "T1OSO", "TRAVEL, FORK2 INVERTER OUTPUT STATE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE6", "DIO", "DI3", "", "16", "I5.7", "FBMMSF2", "FORK2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "1", "Q4.0", "MCE", "OPERATION POWER MC (MC1, MC2) ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "2", "Q4.1", "MCUB", "UPPER BRAKE MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "3", "Q4.2", "PLAMP", "PANEL LAMP ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "4", "Q4.3", "PFAN", "PANEL FAN ON", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "5", "Q4.4", "MCTM", "TRAVEL MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "6", "Q4.5", "MCFM1", "FORK1 MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "7", "Q4.6", "T1FSPC", "FORK1 DIRECTION", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "8", "Q4.7", "T1SPO", "SPARE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "9", "Q5.0", "COSE", "CONVERTER / REGENERATIVE UNIT OUTPUT STAGE ENABLE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "10", "Q5.1", "CENB", "CONVERTER / REGENERATIVE UNIT ENABLE", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "11", "Q5.2", "CRST", "CONVERTER / REGENERATIVE UNIT RESET", "옵션", "회생 유닛", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "12", "Q5.3", "MCLM", "HOIST MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "13", "Q5.4", "MCFM2", "FORK2 MOTOR MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "14", "Q5.5", "LFSPC", "FORK2 DIRECTION", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "15", "Q5.6", "LSPO", "SPARE", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE7", "DIO", "DO3", "", "16", "Q5.7", "MCFB2", "FORK2 BRAKE MC", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "1", "I6.0", "LBMMSF2", "HOIST2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "2", "I6.1", "TBMMSF2", "TRAVEL2 BRAKE MMS TRIP DETECT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "3", "I6.2", "PDR", "PANEL DOOR", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "4", "I6.3", "PTH", "PANEL TEMP", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "5", "I6.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "6", "I6.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "7", "I6.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "8", "I6.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "9", "I7.0", "GRA", "TILT SENSOR ERROR", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "10", "I7.1", "DEVICE_FLT", "DEVICE FAULT", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "11", "I7.2", "TS1-ENB", "Mobile HMI Enabling button", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "12", "I7.3", "TS2-ENB", "Mobile HMI Enabling button", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "13", "I7.4", "M_EST", "M-CAGE EMERGENCY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "14", "I7.5", "M_KEYSW", "M-CAGE KEY SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "15", "I7.6", "M_FLT", "M-CAGE FAULT", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "MP", "KE8", "DIO", "DI4", "", "16", "I7.7", "M_DOORSW", "M-CAGE DOOR SWITCH", "옵션", "M", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "1", "Q6.0", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "2", "Q6.1", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "3", "Q6.2", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "4", "Q6.3", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "5", "Q6.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "6", "Q6.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "7", "Q6.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "8", "Q6.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "9", "Q7.0", "GRA_RST", "TILT SENSOR RESET", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "10", "Q7.1", "DEVICE_RST", "DEVICE RESET", "현재 미사용", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "11", "Q7.2", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "12", "Q7.3", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "13", "Q7.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "14", "Q7.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "15", "Q7.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7132-6BH00-0AA0", "MP", "KE9", "DIO", "DO4", "", "16", "Q7.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "1", "I8.0", "GOX1", "GOODS SENSOR (O, X)", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "2", "I8.1", "GOXH1", "GOODS SENSOR (O, X) HIGH", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "3", "I8.2", "GOXM1", "GOODS SENSOR (O, X) MIDDLE", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "4", "I8.3", "GOXS1", "GOODS SENSOR (O, X) SMALL", "이종화물", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "5", "I8.4", "GWL1", "GOODS WIDTH LEAVE LEFT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "6", "I8.5", "GWR1", "GOODS WIDTH LEAVE RIGHT", "공통", "", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "7", "I8.6", "RTF", "ROPE TENTION FRONT", "공통", "", "", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "8", "I8.7", "RTR", "ROPE TENTION REAR", "모델명", "", "SM", "LIFT", "LIM-S", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "9", "I9.0", "GDFL1", "GOODS DEPTH LEAVE FRONT LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "10", "I9.1", "GDFR1", "GOODS DEPTH LEAVE REAR LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "11", "I9.2", "GDRL1", "GOODS DEPTH LEAVE FRONT RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "12", "I9.3", "GDRR1", "GOODS DEPTH LEAVE REAR RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "13", "I9.4", "GHL1", "GOODS HIGHT LEAVE LEFT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "14", "I9.5", "GHR1", "GOODS HIGHT LEAVE RIGHT", "모델명", "", "UC,UCX", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "15", "I9.6", "FOKL1", "FORK DETECTOR LEFT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE2", "RIO", "DI1", "", "16", "I9.7", "FOKR1", "FORK DETECTOR RIGHT", "공통", "", "", "FORK", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "1", "I10.0", "FEL1", "FORK END LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "2", "I10.1", "FER1", "FORK END RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "3", "I10.2", "FCL1", "FORK CENTER LEFT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "4", "I10.3", "FCR1", "FORK CENTER RIGHT", "공통", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "5", "I10.4", "DSTL1", "GOODS DISTANCE LEFT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "6", "I10.5", "DSTR1", "GOODS DISTANCE RIGHT", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "7", "I10.6", "DSTLE1", "GOODS DISTANCE LEFT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "8", "I10.7", "DSTRE1", "GOODS DISTANCE RIGHT EXTENTION", "옵션", "", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "9", "I11.0", "RVDR1", "RACK VERTICALITY DETECT RIGHT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "10", "I11.1", "RVDR2", "RACK VERTICALITY DETECT RIGHT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "11", "I11.2", "RVDL1", "RACK VERTICALITY DETECT LEFT1", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "12", "I11.3", "RVDL2", "RACK VERTICALITY DETECT LEFT2", "공통", "", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "13", "I11.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "14", "I11.5", "LD", "LIFTING POSITION DECELRATION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "15", "I11.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE3", "RIO", "DI2", "", "16", "I11.7", "LHP", "LIFTING HOME POSITION", "공통", "", "", "LIFT", "PHO-G", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "1", "I12.0", "GOX2", "FORK2 GOODS SENSOR (O, X)", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "2", "I12.1", "GOXH2", "FORK2 GOODS SENSOR (O, X) HIGH", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "3", "I12.2", "GOXM2", "FORK2 GOODS SENSOR (O, X) MIDDLE", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "4", "I12.3", "GOXS2", "FORK2 GOODS SENSOR (O, X) SMALL", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "5", "I12.4", "GWL2", "FORK2 GOODS WIDTH LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "6", "I12.5", "GWR2", "FORK2 GOODS WIDTH LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "7", "I12.6", "GWLe2", "FORK2 GOODS WIDTH LEAVE LEFT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "8", "I12.7", "GWRe2", "FORK2 GOODS WIDTH LEAVE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "9", "I13.0", "GDFL2", "FORK2 GOODS DEPTH LEAVE FRONT LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "10", "I13.1", "GDFR2", "FORK2 GOODS DEPTH LEAVE REAR LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "11", "I13.2", "GDRL2", "FORK2 GOODS DEPTH LEAVE FRONT RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "12", "I13.3", "GDRR2", "FORK2 GOODS DEPTH LEAVE REAR RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "13", "I13.4", "GHL2", "FORK2 GOODS HIGHT LEAVE LEFT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "14", "I13.5", "GHR2", "FORK2 GOODS HIGHT LEAVE RIGHT", "옵션", "x2", "", "CARR", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "15", "I13.6", "FOKL2", "FORK2 DETECTOR LEFT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE4", "RIO", "DI3", "", "16", "I13.7", "FOKR2", "FORK2 DETECTOR RIGHT", "옵션", "x2", "", "FORK2", "PHO-T", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "1", "I14.0", "FEL2", "FORK2 END LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "2", "I14.1", "FER2", "FORK2 END RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "3", "I14.2", "FCL2", "FORK2 CENTER LEFT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "4", "I14.3", "FCR2", "FORK2 CENTER RIGHT", "옵션", "x2", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "5", "I14.4", "DSTL2", "FORK2 GOODS DISTANCE LEFT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "6", "I14.5", "DSTR2", "FORK2 GOODS DISTANCE RIGHT", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "7", "I14.6", "DSTLe2", "FORK2 GOODS DISTANCE LEFT EXTENTION", "옵션", "x2", "D", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "8", "I14.7", "DSTRe2", "FORK2 GOODS DISTANCE RIGHT EXTENTION", "옵션", "x2", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "9", "I15.0", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "10", "I15.1", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "11", "I15.2", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "12", "I15.3", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "13", "I15.4", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "14", "I15.5", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "15", "I15.6", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE5", "RIO", "DI4", "", "16", "I15.7", "", "", "", "", "", "", "", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "1", "I16.0", "FML1", "FORK1 MIDDLE LEFT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "2", "I16.1", "FMR1", "FORK1 MIDDLE RIGHT", "3POS", "", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "3", "I16.2", "FHL1", "FORK HALF LEFT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "4", "I16.3", "FHR1", "FORK HALF RIGHT", "옵션", "D", "", "FORK", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "5", "I16.4", "FML2", "FORK2 MIDDLE LEFT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "6", "I16.5", "FMR2", "FORK2 MIDDLE RIGHT", "3POS", "", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "7", "I16.6", "FHL2", "FORK2 HALF LEFT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "8", "I16.7", "FHR2", "FORK2 HALF RIGHT", "옵션", "x2,D", "", "FORK2", "PRO-X", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "9", "I17.0", "ODSTL1", "GOODS OUT DISTANCE LEFET", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "10", "I17.1", "ODSTR1", "GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "11", "I17.2", "DSTLR1", "GOODS DISTANCE LEFT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "12", "I17.3", "DSTRR1", "GOODS DISTANCE RIGHT REAR", "옵션", "D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "13", "I17.4", "ODSTL2", "FORK2 GOODS OUT DISTANCE LEFET", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "14", "I17.5", "ODSTR2", "FORK2 GOODS OUT DISTANCE RIGHT LGHIT", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "15", "I17.6", "DSTLR2", "FORK2 GOODS DISTANCE LEFT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");
            this.controllerIoTable.Rows.Add("6ES7131-6BH01-0BA0", "SB", "KE6", "RIO", "DI5", "", "16", "I17.7", "DSTRR2", "FORK2 GOODS DISTANCE RIGHT REAR", "옵션", "x2,D", "", "CARR", "PHO-D", "sen");


            //
            this.controllerCardTable.Rows.Clear();

            var qury = from item in this.controllerIoTable.AsEnumerable()
                       group item by new
                       {
                           Location = item.Field<string>("LOCATION"),
                           Type1 = item.Field<string>("TYPE1"),
                           Parts = item.Field<string>("PARTS"),
                           Dt = item.Field<string>("DT"),

                       } into itemGoup
                       select new
                       {
                           Location = itemGoup.Key.Location,
                           Type1 = itemGoup.Key.Type1,
                           Parts = itemGoup.Key.Parts,
                           Dt = itemGoup.Key.Dt,
                           Point = itemGoup.Count()
                       };

            int i = 1;
            foreach (var item in qury)
            {
                this.controllerCardTable.Rows.Add(i++, item.Location, item.Type1, item.Parts, item.Point, item.Dt, false, false, false, false, false);
            }
        }
    }
}
