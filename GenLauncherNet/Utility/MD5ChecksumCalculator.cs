using System;
using System.IO;
using System.Security.Cryptography;

namespace GenLauncherNet.Utility
{
    public static class MD5ChecksumCalculator
    {
        public static string ComputeMD5Checksum(string path)
        {
            using (FileStream fs = File.OpenRead(path))
            using (MD5 md5 = MD5.Create())
                return BitConverter.ToString(md5.ComputeHash(fs)).Replace("-", String.Empty);
        }
    }
}