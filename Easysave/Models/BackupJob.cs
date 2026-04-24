using EasySave.Models;
using System.Text.Json.Serialization;

namespace EasySave.Models
{
    /// <summary>
    /// Represents a backup job configuration.
    /// </summary>
    public class BackupJob
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("sourceDirectory")]
        public string SourceDirectory { get; set; } = string.Empty;

        [JsonPropertyName("destinationDirectory")]
        public string DestinationDirectory { get; set; } = string.Empty;

        [JsonPropertyName("backupType")]
        public BackupType BackupType { get; set; }

        public BackupJob() { }

        public BackupJob(int id, string name, string sourceDirectory, string destinationDirectory, BackupType backupType)
        {
            Id = id;
            Name = name;
            SourceDirectory = sourceDirectory;
            DestinationDirectory = destinationDirectory;
            BackupType = backupType;
        }
    }
}