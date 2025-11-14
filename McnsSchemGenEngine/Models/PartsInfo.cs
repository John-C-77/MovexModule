using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    public class PartsInfo
    {
        public string FunctionName {  get; set; } = string.Empty;
        public string Mccb {  get; set; } = string.Empty;
        public string NoiseFiler {  get; set; } = string.Empty;
        public string LineChoke {  get; set; } = string.Empty;
        public string Inverter {  get; set; } = string.Empty;
        public string Cable {  get; set; } = string.Empty;
        public string Wire {  get; set; } = string.Empty;
        public string Shunt {  get; set; } = string.Empty;
        public string Terminal {  get; set; } = string.Empty;
    }
}
