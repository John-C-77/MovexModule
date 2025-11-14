using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    public class CardModel
    {
        //private int number = 0;
        //private string location = string.Empty;
        //private string type1 = string.Empty;
        //private string parts = string.Empty;
        //private int point = 0;
        //private string deviceTag = string.Empty;

        //private int maxpoint

        private string parts = string.Empty;
        private string location = string.Empty;
        private string deviceTag = string.Empty;
        private string type1   = string.Empty;
        private int pointQty = 0;
        
        private CardType cardType = CardType.NONE;

        public CardModel(string parts, string location, string deviceTag, string type1, int pointQty, CardType cardType)
        {
            this.parts = parts;
            this.location = location;
            this.deviceTag = deviceTag;
            this.type1 = type1;
            this.pointQty = pointQty;
            this.cardType = cardType;
        }

        
        public bool HasIFB1 {  get; set; } = false;
        public bool HasIFB2 {  get; set; } = false ;
        public bool HasIFB3 { get; set; } = false;
        public bool HasIFB4 { get; set; } = false;
        public bool Is8BIT { get; set; } = false;

        public string Parts { get => parts;  }
        public string Location { get => location; }
        public string DeviceTag { get => deviceTag;  }
        public string Type1 { get => type1; }
        public int PointQty { get => pointQty; }

        public string MacroPath { get; set; } = string.Empty;
        public int Pagenumber { get; set; }
        public CardType CardType { get => cardType; }
    }
}
