using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    internal class IFBOverviewModel
    {
        private const string PageStrucure = "=ELEQ+MP&PLC";
        private const int lowerPalcemetOffset= 128;

        public static int LowerPalcemetOffset => lowerPalcemetOffset;

        public string IFBName { get; internal set; } = string.Empty;
        public string CardType { get; internal set; } = string.Empty;
        public string CardDT { get; internal set; } = string.Empty;
        public int PageNumber { get; internal set; } = 0;
        public int IFBCounter { get; internal set; } = 0;

        public string MacroPath { get; internal set; } = string.Empty;
        public string PageFullName
        {
            get
            {
                return PageStrucure + "/" + PageNumber.ToString();
            }
        }

        public int PositionX { get; internal set; } = 44;
        public int PositionY {  get; internal set; } = 272;
    }
}
