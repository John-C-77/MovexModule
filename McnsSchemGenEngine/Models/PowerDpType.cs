using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McnsSchemGenEngine.Models
{
    /// <summary>
    /// 메인전원 분배 타입
    /// </summary>
    public enum PowerDpType
    {
        /// <summary>
        /// 일반 전원
        /// </summary>
        GENERAL,
        /// <summary>
        /// 터미널 분배기
        /// </summary>
        PDB,
        /// <summary>
        /// 기타
        /// </summary>
        ETC

    }
}
