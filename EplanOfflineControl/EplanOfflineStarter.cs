using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Eplan.EplApi.Starter;
using System.IO;
using Eplan.EplApi.System;
using System.Diagnostics;

namespace EplanOfflineControl
{
    public class EplanOfflineStarter
    {
        private EplApplication eplanApplcation;
        //private static EplApplication eplanApplcation = new EplApplication();

        private bool isEplanAlreadyInitialized = false;
        private string eplanBinPath = string.Empty;

        public bool IsEplanAlreadyInitialized { get => isEplanAlreadyInitialized; /*set => isEplanAlreadyInitialized = value;*/ }

        /// <summary>
        /// only 64bit eplan
        /// eplanVersion ex) 2.9 or 2024
        /// eplanVersion == string.empy is retuen all version
        /// </summary>
        /// <param name="eplanVersion"></param>
        public IEnumerable<IEplanInstalledInfo> GetInstalledEplanVersions(string eplanVersion)
        {
            EplanFinder eplanFinder = new EplanFinder();

            List<EplanData> eplanInfoList = new List<EplanData>();
            eplanFinder.GetInstalledEplanVersions(ref eplanInfoList, true);

            List<IEplanInstalledInfo> returnList = new List<IEplanInstalledInfo>();

            if (string.IsNullOrEmpty(eplanVersion) == true)
            {
                eplanInfoList.ForEach(p => returnList.Add(new EplanInstalledInfo
                {
                    EplanPath = p.EplanPath,
                    EplanVariant = p.EplanVariant,
                    EplanVersion = p.EplanVersion
                }));
            }
            else
            {
                eplanInfoList.Where(p => p.EplanVersion.StartsWith(eplanVersion)).ToList()
                    .ForEach(n => returnList.Add(new EplanInstalledInfo
                    {
                        EplanPath = n.EplanPath,
                        EplanVariant = n.EplanVariant,
                        EplanVersion = n.EplanVersion
                    }));
            }

            return returnList;
        }

        public bool SetInitEplanApiOfflineBinPath(string eplanPath)
        {
            if (File.Exists(eplanPath) == false)
            {
                return false;
            }

            if (this.isEplanAlreadyInitialized == true)
            {
                return true;
            }

            string binPath = Path.GetDirectoryName(eplanPath);

            try
            {
                AssemblyResolver oResolver = new AssemblyResolver();
                oResolver.SetEplanBinPath(binPath);
                oResolver.PinToEplan();

                this.eplanBinPath = oResolver.GetEplanBinPath();
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool InitEplanApplicationOffline()
        {
            try
            {
                if (isEplanAlreadyInitialized == false)
                {
                    if (Directory.Exists(eplanBinPath) == false)
                    {
                        return false;
                    }

                    eplanApplcation = new EplApplication();

                    eplanApplcation.EplanBinFolder = eplanBinPath;

                    eplanApplcation.QuietMode = EplApplication.QuietModes.ShowAllDialogs;
                    eplanApplcation.Init("", true, true);
                    //eplanApplcation.Init("");

                    isEplanAlreadyInitialized = true;

                }
            }
            catch (Exception e)
            {
                Debug.Print(e.Message);
                return false;

            }

            return true;

        }

        public bool ExitEplanApplicationOffline()
        {
            try
            {
                if (isEplanAlreadyInitialized == true)
                {
                    eplanApplcation.Exit();
                    isEplanAlreadyInitialized = false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                //ToDo add an exception handling code here

                return false;
            }

            return true;
        }
    }
}
