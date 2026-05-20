using System;
using System.Threading.Tasks;
using GenLauncherNet.DataClasses;

namespace GenLauncherNet.Updaters
{
    public interface IUpdater
    {
        ModificationViewModel ModBoxData { get; }
        event Action<long?, long, double?, ModificationViewModel, string> ProgressChanged;
        event Action<ModificationViewModel, DownloadResult> Done;
        DownloadReadiness GetDownloadReadiness();
        Task StartDownloadModification();
        void CancelDownload();
        void SetModificationInfo(ModificationViewModel modification);
        DownloadResult GetResult();
        void Dispose();
    }
}