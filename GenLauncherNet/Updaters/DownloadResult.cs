namespace GenLauncherNet.Updaters
{
    public struct DownloadResult
    {
        public bool Crashed;
        public bool Canceled;
        public bool TimedOut;
        public string Message;
    }
}