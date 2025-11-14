using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    public static class EnumExtention
    {
        public static string ConvertString(this InstallSiteType enumValue)
        {
            return "[" + enumValue.ToString() + "]";
        }

        public static string ConvertString(this PowerDpType enumValue)
        {
            return "[" + enumValue.ToString() + "]";
        }

        public static string ConvertString(this InverterMakerType enumValue)
        {
            return "[" + enumValue.ToString() + "]";
        }

        public static string ConvertString(this ControllerType enumValue)
        {
            string macroName = string.Empty;

            switch (enumValue)
            {
                case ControllerType.MICOM:
                    macroName = "[MICOM]";
                    break;

                case ControllerType.MITSUBISHI_Q:
                    macroName = "[MIT-Q]";
                    break;

                case ControllerType.MITSUBISHI_R:
                    macroName = "[MIT-R]";
                    break;

                case ControllerType.MITSUBISHI_Q_IOLINK:
                    macroName = "[MIT-Q_IOLINK]";
                    break;

                case ControllerType.MITSUBISHI_R_IOLINK:
                    macroName = "[MIT-R_IOLINK]";
                    break;

                case ControllerType.SIEMENS_ET200SP:
                    macroName = "[SIE-ET200SP]";
                    break;

                case ControllerType.SIEMENS_S7_1500:
                    macroName = "[SIE-S7_1500]";
                    break;

                default:
                    macroName = "[]";
                    break;
            }

            return macroName;
        }

        public static string GeStringForPlaceHolder(this ControllerType enumValue)
        {
            string macroName = string.Empty;

            switch (enumValue)
            {
                case ControllerType.MICOM:
                    macroName = "HMX_MICOM";
                    break;

                case ControllerType.MITSUBISHI_Q:
                    macroName = "MIT_Q_AJ";
                    break;

                case ControllerType.MITSUBISHI_R:
                    macroName = "MIT_R_AJ";
                    break;

                case ControllerType.MITSUBISHI_Q_IOLINK:
                    macroName = "MIT_Q_IOLINK";
                    break;

                case ControllerType.MITSUBISHI_R_IOLINK:
                    macroName = "MIT_R_IOLINK";
                    break;

                case ControllerType.SIEMENS_ET200SP:
                    macroName = "SIE_ET200SP";
                    break;

                case ControllerType.SIEMENS_S7_1500:
                    macroName = "SIE_S7_1500";
                    break;

                default:
                    macroName = "TBD";
                    break;
            }

            return macroName;
        }

        public static string GetStringForPlaceHolder(this FunctionType enumValue)
        {
            string macroName = string.Empty;

            switch (enumValue)
            {
                case FunctionType.LIFT:
                    macroName = "LIFT";
                    break;

                case FunctionType.TRAV1:
                    macroName = "TRAVEL1";
                    break;

                case FunctionType.TRAV2:
                    macroName = "TRAVEL2";
                    break;

                case FunctionType.FORK1:
                    macroName = "FORK1";
                    break;

                case FunctionType.FORK2:
                    macroName = "FORK2";
                    break;

              
                default:
                    macroName = "TBD";
                    break;
            }

            return macroName;
        }

        public static string ConvertString(this InverterRegenType enumValue)
        {
            return "[" + enumValue.ToString() + "]";
            
        }

        public static string ConvertString(this InverterType enumValue)
        {
            return "[" + enumValue.ToString() + "]";

        }

        public static string ConvertString<T>(this T enumValue) where T : Enum
        {
            return "[" + enumValue.ToString() + "]";
        }

        public static string ConvertVoltageString(this ControlVoltageType enumValue)
        {
            string voltageString = string.Empty;

            switch (enumValue)
            {
                case ControlVoltageType.V120:
                    voltageString = "120V";
                    break;

                case ControlVoltageType.V220:
                    voltageString = "220V";
                    break;

                default:
                    voltageString = "120V";
                    break;
            }


            return voltageString;
        }

        public static string GetStringForPlaceHolder(this BrakeOptionType enumValue)
        {
            string macroName = string.Empty;

            switch (enumValue)
            {
                case BrakeOptionType.BMBK15:
                    macroName = "BMKB1.5";
                    break;

                case BrakeOptionType.BMV5:
                    macroName = "BMV5";
                    break;

                case BrakeOptionType.BME15:
                    macroName = "BME1.5";
                    break;

                case BrakeOptionType.BMH15:
                    macroName = "BMH1.5";
                    break;

                default:
                    macroName = "TBD";
                    break;
            }

            return macroName;
        }
    }
}
