namespace GenLauncherNet.DataClasses
{
    public class ComboBoxData
    {
        public ComboBoxData(ModificationVersion SelectedModification, string version, ModificationViewModel modBoxData)
        {
            SelectedVersion = SelectedModification;
            VersionName = version;
            ModBoxData = modBoxData;
        }

        public ComboBoxData()
        {
        }

        public string VersionName { get; set; }
        public ModificationVersion SelectedVersion { get; set; }

        public ModificationViewModel ModBoxData { get; set; }
    }
}