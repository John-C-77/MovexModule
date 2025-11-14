using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EplanOfflineControl
{
    public interface  IEplanInstalledInfo
    {
        string EplanPath { get; }
        string EplanVariant { get; }
        string EplanVersion { get; }
    }
}
