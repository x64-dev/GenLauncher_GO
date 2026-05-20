using System.Collections.Generic;

namespace GenLauncherNet.DataClasses
{
    public class ReposModsData
    {
        public List<AdvertisingData> AdvData = new List<AdvertisingData>();

        public List<string> globalAddonsData = new List<string>();

        public List<ModAddonsAndPatches> modDatas = new List<ModAddonsAndPatches>();
        public List<string> originalGameAddons = new List<string>();
        public List<string> originalGamePatches = new List<string>();
        public string LauncherVersion { get; set; }
        public string DownloadLink { get; set; }
        public string VulkanReposData { get; set; }
    }

    public class ModAddonsAndPatches
    {
        public ModAddonsAndPatches()
        {
            ModPatches = new List<string>();
            ModAddons = new List<string>();
        }

        public string ModName { get; set; }
        public string ModLink { get; set; }
        public List<string> ModPatches { get; set; }

        public List<string> ModAddons { get; set; }
    }

    public class AdvertisingData
    {
        public AdvertisingData()
        {
            ImagesData = new List<string>();
        }

        public string ModName { get; set; }
        public string ModLink { get; set; }
        public List<string> ImagesData { get; set; }
    }
}