using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EplanOfflineControl
{
    public class EplanInstalledInfo : IEplanInstalledInfo
    {
        public string EplanPath { get; internal set; }

        public string EplanVariant { get; internal set; }

        public string EplanVersion { get; internal set; }
    }
}
