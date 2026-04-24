using System.Text.Json.Serialization;

namespace EasyLog.Models
{
    /// <summary>
    /// Represents the real-time state of a backup job.
    /// </summary>
    public class StateEntry
    {
        [JsonPropertyName("backupName")]
        public string BackupName { get; set; }

        [JsonPropertyName("lastActionTimestamp")]
        public string LastActionTimestamp { get; set; }

        /// <summary>
        /// Possible values: "Active", "Inactive", "Error"
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("totalFiles")]
        public int TotalFiles { get; set; }

        [JsonPropertyName("totalSize")]
        public long TotalSize { get; set; }

        [JsonPropertyName("progress")]
        public double Progress { get; set; }

        [JsonPropertyName("remainingFiles")]
        public int RemainingFiles { get; set; }

        [JsonPropertyName("remainingSize")]
        public long RemainingSize { get; set; }

        [JsonPropertyName("currentSourceFile")]
        public string CurrentSourceFile { get; set; }

        [JsonPropertyName("currentDestinationFile")]
        public string CurrentDestinationFile { get; set; }

        public StateEntry() { }

        /// <summary>
        /// Creates an inactive state entry (job not running).
        /// </summary>
        public static StateEntry CreateInactive(string backupName)
        {
            return new StateEntry
            {
                BackupName = backupName,
                LastActionTimestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                Status = "Inactive",
                TotalFiles = 0,
                TotalSize = 0,
                Progress = 0,
                RemainingFiles = 0,
                RemainingSize = 0,
                CurrentSourceFile = "",
                CurrentDestinationFile = ""
            };
        }

        /// <summary>
        /// Creates an active state entry (job currently running).
        /// </summary>
        public static StateEntry CreateActive(
            string backupName,
            int totalFiles,
            long totalSize,
            int remainingFiles,
            long remainingSize,
            string currentSourceFile,
            string currentDestinationFile)
        {
            double progress = totalFiles > 0
                ? Math.Round((double)(totalFiles - remainingFiles) / totalFiles * 100, 2)
                : 0;

            return new StateEntry
            {
                BackupName = backupName,
                LastActionTimestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                Status = "Active",
                TotalFiles = totalFiles,
                TotalSize = totalSize,
                Progress = progress,
                RemainingFiles = remainingFiles,
                RemainingSize = remainingSize,
                CurrentSourceFile = currentSourceFile,
                CurrentDestinationFile = currentDestinationFile
            };
        }
    }
}