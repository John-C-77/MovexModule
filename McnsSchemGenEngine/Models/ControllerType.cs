using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    /// <summary>
    /// 제어기 선택
    /// </summary>
    public enum ControllerType
    {

        MICOM,

        /// <summary>
        /// MITSUBISH Q
        /// </summary>
        MITSUBISHI_Q,

        /// <summary>
        /// MITSUBISH R
        /// </summary>
        MITSUBISHI_R,

        /// <summary>
        ///  MITSUBISH Q PLC + IOLINK
        /// </summary>
        MITSUBISHI_Q_IOLINK,

        /// <summary>
        ///  MITSUBISH R PLC + IOLINK
        /// </summary>
        MITSUBISHI_R_IOLINK,
        
        /// <summary>
        /// SIEMENS ET200SP
        /// </summary>
        SIEMENS_ET200SP,

        /// <summary>
        /// SIEMENS S7-1500
        /// </summary>
        SIEMENS_S7_1500,

        ETC
    }
}
