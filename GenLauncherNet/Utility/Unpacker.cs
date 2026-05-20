using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using GenLauncherNet.DataClasses;

namespace GenLauncherNet.Utility
{
    public static class Unpacker
    {
        public static void ExtractDlls()
        {
            CheckAndExtractDllInSubFolder("x64", "7z.dll");
            CheckAndExtractDllInSubFolder("x86", "7z.dll");
        }

        public static void ExctractImages()
        {
            string fileName = "";

            if (EntryPoint.SessionInfo.GameMode == Game.ZeroHour)
                fileName = "uamZH.jpg";
            else
                fileName = "uamG.jpg";

            var filePath = EntryPoint.LauncherFolder + "\\uam.jpg";

            if (!File.Exists(filePath))
            {
                using (var resource = Assembly.GetExecutingAssembly()
                           .GetManifestResourceStream("GenLauncherNet.Images." + fileName))
                {
                    using (var file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        resource?.CopyTo(file);
                    }
                }
            }
        }

        public static void ExctractGentoolOptionsFile()
        {
            var fileName = "d3d8.cfg";

            if (!File.Exists(fileName))
            {
                using (var resource = Assembly.GetExecutingAssembly()
                           .GetManifestResourceStream("GenLauncherNet." + fileName))
                {
                    using (var file = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                    {
                        resource?.CopyTo(file);
                    }
                }
            }
        }

        private static void CheckAndExtractDllInSubFolder(string folder, string filename)
        {
            if (File.Exists(folder + "\\" + filename))
            {
                using (Stream stream = Assembly.GetExecutingAssembly()
                           .GetManifestResourceStream("GenLauncherNet.Dlls." + folder + "." + filename))
                {
                    using (MD5 md5 = MD5.Create())
                    {
                        if (stream != null)
                        {
                            var hash = md5.ComputeHash(stream);
                            var resourceHash = BitConverter.ToString(hash).Replace("-", String.Empty);
                            var currentHash = MD5ChecksumCalculator.ComputeMD5Checksum($"{folder + "/" + filename}");
                            if (resourceHash != currentHash)
                            {
                                File.Delete($"{folder + "/" + filename}");
                            }
                        }
                    }
                }
            }

            if (!File.Exists(folder + "\\" + filename))
            {
                using (var resource = Assembly.GetExecutingAssembly()
                           .GetManifestResourceStream("GenLauncherNet.Dlls." + folder + "." + filename))
                {
                    if (resource != null)
                    {
                        if (!Directory.Exists(folder))
                            Directory.CreateDirectory(folder);

                        using (var file = new FileStream(folder + "\\" + filename, FileMode.Create, FileAccess.Write))
                        {
                            resource?.CopyTo(file);
                        }
                    }
                }
            }
        }
    }
}