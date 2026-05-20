using GenLauncherNet.DataClasses;

namespace GenLauncherNet.Updaters
{
    public interface IUpdaterFactory
    {
        IUpdater CreateUpdater(ModificationViewModel modification, bool httpSingleFileDownload = false);
    }
}