using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace FileConverterUltimateApp
{
    internal static class UpdateService
    {
        private const string LatestReleaseUrl = "https://api.github.com/repos/Bryce259/file-Converter-Ultimate/releases/latest";

        public static async Task<UpdateInfo> GetAvailableUpdateAsync()
        {
            try
            {
                using (WebClient client = CreateClient())
                {
                    string json = await client.DownloadStringTaskAsync(new Uri(LatestReleaseUrl));
                    Dictionary<string, object> release = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
                    if (release == null || !release.ContainsKey("tag_name"))
                    {
                        return null;
                    }

                    Version version;
                    string tag = Convert.ToString(release["tag_name"]).Trim().TrimStart('v', 'V');
                    if (!Version.TryParse(tag, out version) || version <= GetCurrentVersion())
                    {
                        return null;
                    }

                    ArrayList assets = release.ContainsKey("assets") ? release["assets"] as ArrayList : null;
                    if (assets == null)
                    {
                        return null;
                    }

                    foreach (object item in assets)
                    {
                        Dictionary<string, object> asset = item as Dictionary<string, object>;
                        string name = asset != null && asset.ContainsKey("name") ? Convert.ToString(asset["name"]) : string.Empty;
                        if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        return new UpdateInfo
                        {
                            Version = version,
                            ReleaseName = release.ContainsKey("name") ? Convert.ToString(release["name"]) : "Version " + version,
                            ReleaseNotes = release.ContainsKey("body") ? Convert.ToString(release["body"]) : string.Empty,
                            DownloadUrl = Convert.ToString(asset["browser_download_url"]),
                            FileName = name
                        };
                    }
                }
            }
            catch
            {
                // Update checks are optional and must never block ordinary conversion work.
            }

            return null;
        }

        public static async Task<string> DownloadUpdateAsync(UpdateInfo update)
        {
            if (update == null || string.IsNullOrWhiteSpace(update.DownloadUrl))
            {
                throw new InvalidOperationException("The update download link is missing.");
            }

            string downloads = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string targetFolder = Path.Combine(downloads, "Downloads");
            if (!Directory.Exists(targetFolder))
            {
                targetFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            Directory.CreateDirectory(targetFolder);
            string safeName = string.IsNullOrWhiteSpace(update.FileName) ? "FileConverterUltimateUpdate.zip" : Path.GetFileName(update.FileName);
            string destination = Path.Combine(targetFolder, safeName);

            using (WebClient client = CreateClient())
            {
                await client.DownloadFileTaskAsync(new Uri(update.DownloadUrl), destination);
            }

            return destination;
        }

        private static Version GetCurrentVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0);
        }

        private static WebClient CreateClient()
        {
            WebClient client = new WebClient();
            client.Headers.Add(HttpRequestHeader.UserAgent, "File-Converter-Ultimate-Update-Checker");
            client.Headers.Add(HttpRequestHeader.Accept, "application/vnd.github+json");
            return client;
        }
    }
}
