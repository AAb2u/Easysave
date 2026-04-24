using System.Text.Json.Serialization;

namespace EasySave.Models
{
    /// <summary>
    /// Application settings — stores configurable paths.
    /// No hardcoded paths like C:\temp\.
    /// </summary>
    public class AppSettings
    {
        [JsonPropertyName("logDirectory")]
        public string LogDirectory { get; set; }

        [JsonPropertyName("stateDirectory")]
        public string StateDirectory { get; set; }

        [JsonPropertyName("configDirectory")]
        public string ConfigDirectory { get; set; }

        /// <summary>
        /// Default settings — paths relative to the executable location.
        /// </summary>
        public static AppSettings Default()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return new AppSettings
            {
                LogDirectory = Path.Combine(baseDir, "Logs"),
                StateDirectory = Path.Combine(baseDir, "State"),
                ConfigDirectory = Path.Combine(baseDir, "Config")
            };
        }
    }
}