using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    public class ResponseModel
    {
        public bool Success { get;  internal  set; } = false;
        public string Message { get;  internal  set; } = string.Empty;
    }
}
