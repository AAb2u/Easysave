using System;
using System.Text.Json.Serialization;

namespace EasyLog.Models
{
    /// <summary>
    /// Represents a single log entry written during a backup operation.
    /// </summary>
    public class LogEntry
    {
        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }

        [JsonPropertyName("backupName")]
        public string BackupName { get; set; }

        [JsonPropertyName("sourceFilePath")]
        public string SourceFilePath { get; set; }

        [JsonPropertyName("destinationFilePath")]
        public string DestinationFilePath { get; set; }

        [JsonPropertyName("fileSize")]
        public long FileSize { get; set; }

        /// <summary>
        /// Transfer time in milliseconds. Negative value indicates an error.
        /// </summary>
        [JsonPropertyName("transferTimeMs")]
        public long TransferTimeMs { get; set; }

        public LogEntry() { }

        public LogEntry(
            string backupName,
            string sourceFilePath,
            string destinationFilePath,
            long fileSize,
            long transferTimeMs)
        {
            Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            BackupName = backupName;
            SourceFilePath = sourceFilePath;
            DestinationFilePath = destinationFilePath;
            FileSize = fileSize;
            TransferTimeMs = transferTimeMs;
        }
    }
}