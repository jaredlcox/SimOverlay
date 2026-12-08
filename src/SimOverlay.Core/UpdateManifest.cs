using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace SimOverlay.Core
{
    [DataContract]
    public sealed class UpdateManifest
    {
        [DataMember(Name = "version", IsRequired = true)]
        public string Version { get; set; }

        [DataMember(Name = "channel")]
        public string Channel { get; set; }

        [DataMember(Name = "publishedAt")]
        public string PublishedAt { get; set; }

        [DataMember(Name = "url", IsRequired = true)]
        public string Url { get; set; }

        [DataMember(Name = "sha256", IsRequired = true)]
        public string Sha256 { get; set; }

        [DataMember(Name = "minAppVersion")]
        public string MinAppVersion { get; set; }

        [DataMember(Name = "releaseNotesUrl")]
        public string ReleaseNotesUrl { get; set; }

        public AppVersion ParsedVersion
        {
            get { return AppVersion.Parse(Version); }
        }

        public static UpdateManifest ParseJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("JSON is required.", nameof(json));
            }

            var serializer = new DataContractJsonSerializer(typeof(UpdateManifest));
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var manifest = (UpdateManifest)serializer.ReadObject(stream);
                manifest.Validate();
                return manifest;
            }
        }

        public static UpdateManifest LoadFile(string path)
        {
            return ParseJson(File.ReadAllText(path, Encoding.UTF8));
        }

        public string ToJson()
        {
            Validate();
            var serializer = new DataContractJsonSerializer(typeof(UpdateManifest));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, this);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Version) || !AppVersion.TryParse(Version, out _))
            {
                throw new InvalidDataException("Manifest version is missing or invalid.");
            }

            if (string.IsNullOrWhiteSpace(Url))
            {
                throw new InvalidDataException("Manifest url is required.");
            }

            if (!Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("Manifest url must use HTTPS.");
            }

            if (string.IsNullOrWhiteSpace(Sha256) || Integrity.NormalizeHex(Sha256).Length != 64)
            {
                throw new InvalidDataException("Manifest sha256 must be a 64-character hex digest.");
            }

            if (!string.IsNullOrWhiteSpace(MinAppVersion) && !AppVersion.TryParse(MinAppVersion, out _))
            {
                throw new InvalidDataException("Manifest minAppVersion is invalid.");
            }
        }

        public static UpdateManifest CreateSample(string version, string packageUrl, string sha256)
        {
            return new UpdateManifest
            {
                Version = version,
                Channel = "stable",
                PublishedAt = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                Url = packageUrl,
                Sha256 = Integrity.NormalizeHex(sha256),
                MinAppVersion = "0.1.0",
                ReleaseNotesUrl = packageUrl
            };
        }
    }
}
