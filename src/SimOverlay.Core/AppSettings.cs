using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace SimOverlay.Core
{
    [DataContract]
    public sealed class AppSettings
    {
        public const int DefaultWidth = 960;
        public const int DefaultHeight = 540;
        public const string DefaultUrl = "https://example.com";
        public const int DefaultOpacityPercent = 100;

        [DataMember(Name = "windowX")]
        public int WindowX { get; set; } = 80;

        [DataMember(Name = "windowY")]
        public int WindowY { get; set; } = 80;

        [DataMember(Name = "windowWidth")]
        public int WindowWidth { get; set; } = DefaultWidth;

        [DataMember(Name = "windowHeight")]
        public int WindowHeight { get; set; } = DefaultHeight;

        [DataMember(Name = "alwaysOnTop")]
        public bool AlwaysOnTop { get; set; } = true;

        [DataMember(Name = "lastUrl")]
        public string LastUrl { get; set; } = DefaultUrl;

        [DataMember(Name = "monitorDeviceName")]
        public string MonitorDeviceName { get; set; }

        [DataMember(Name = "minimizeToTray")]
        public bool MinimizeToTray { get; set; } = true;

        [DataMember(Name = "closeToTray")]
        public bool CloseToTray { get; set; } = true;

        [DataMember(Name = "startWithWindows")]
        public bool StartWithWindows { get; set; }

        [DataMember(Name = "opacityPercent")]
        public int OpacityPercent { get; set; } = DefaultOpacityPercent;

        [DataMember(Name = "clickThrough")]
        public bool ClickThrough { get; set; }

        [DataMember(Name = "borderless")]
        public bool Borderless { get; set; }

        [DataMember(Name = "hotkeysEnabled")]
        public bool HotkeysEnabled { get; set; } = true;

        public static AppSettings CreateDefault()
        {
            return new AppSettings();
        }

        public static AppSettings Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return CreateDefault();
            }

            try
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return CreateDefault();
                }

                var serializer = new DataContractJsonSerializer(typeof(AppSettings));
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var settings = (AppSettings)serializer.ReadObject(stream) ?? CreateDefault();
                    settings.Normalize();
                    return settings;
                }
            }
            catch (Exception)
            {
                return CreateDefault();
            }
        }

        public void Save(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("path is required.", nameof(path));
            }

            Normalize();
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var serializer = new DataContractJsonSerializer(typeof(AppSettings));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, this);
                File.WriteAllText(path, Encoding.UTF8.GetString(stream.ToArray()), Encoding.UTF8);
            }
        }

        public void Normalize()
        {
            if (WindowWidth < 400) WindowWidth = 400;
            if (WindowHeight < 300) WindowHeight = 300;
            if (string.IsNullOrWhiteSpace(LastUrl)) LastUrl = DefaultUrl;
            OpacityPercent = WindowStyleHelper.ClampOpacity(OpacityPercent);
        }
    }
}
