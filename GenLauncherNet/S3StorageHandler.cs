using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using GenLauncherNet.DataClasses;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;

namespace GenLauncherNet
{
    public class S3StorageHandler
    {
        public const string GenInsavePKey = "S58TYR9ISEZV8PBP8QG1";
        public const string GenInsaveSKey = "b2RU1oqVU5toJRnb4gODrXX8sBSgoLcHRX6qPWxj";
        private IMinioClient minioClient;

        public async Task<List<ModificationFileInfo>> GetModInfo(ModificationVersion version)
        {
            var current = new CultureInfo("en-US");
            current.DateTimeFormat = new DateTimeFormatInfo();
            current.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = current;

            if (string.IsNullOrEmpty(version.S3HostPublicKey) || string.IsNullOrEmpty(version.S3HostSecretKey))
                minioClient = CreateClient(version.S3HostLink, GenInsavePKey, GenInsaveSKey);
            else
                minioClient = CreateClient(version.S3HostLink, version.S3HostPublicKey, version.S3HostSecretKey);

            return await GetFilesFromBucket(version);
        }

        private static IMinioClient CreateClient(string endpoint, string accessKey, string secretKey)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
                throw new ArgumentException("S3 endpoint is missing from the modification metadata.", nameof(endpoint));

            endpoint = endpoint.Trim();
            var useSsl = false;

            if (endpoint.Contains("://") && Uri.TryCreate(endpoint, UriKind.Absolute, out var uri))
            {
                endpoint = uri.Authority;
                useSsl = string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
            }
            else if (endpoint.EndsWith(":443", StringComparison.OrdinalIgnoreCase))
            {
                useSsl = true;
            }

            if (string.IsNullOrWhiteSpace(endpoint))
                throw new ArgumentException("S3 endpoint is missing from the modification metadata.", nameof(endpoint));

            var client = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey);

            if (useSsl)
            {
                client = client.WithSSL();
            }

            return client.Build();
        }

        private async Task<List<ModificationFileInfo>> GetFilesFromBucket(ModificationVersion version)
        {
            var filesList = new List<ModificationFileInfo>();
            var args = new ListObjectsArgs()
                .WithBucket(version.S3BucketName)
                .WithPrefix(version.S3FolderName)
                .WithRecursive(true);

            await foreach (Item item in minioClient.ListObjectsEnumAsync(args))
            {
                filesList.Add(new ModificationFileInfo(item.Key.Replace(version.S3FolderName + '/', ""), item.ETag,
                    item.Size));
            }

            return filesList;
        }
    }
}