using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    /// <summary>
    ///  설치 위치 국내/해외
    /// </summary>
    public enum InstallSiteType
    {
        /// <summary>
        /// 해외용
        /// </summary>
        OVERSEAS,
        /// <summary>
        /// 국내용
        /// </summary>
        DOMESTIC,
        /// <summary>
        /// 기타
        /// </summary>
        ETC
    }
}
