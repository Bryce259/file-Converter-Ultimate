using System;

namespace FileConverterUltimateApp
{
    internal sealed class UpdateInfo
    {
        public Version Version { get; set; }
        public string ReleaseName { get; set; }
        public string ReleaseNotes { get; set; }
        public string DownloadUrl { get; set; }
        public string FileName { get; set; }
    }
}
