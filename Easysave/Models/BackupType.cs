namespace EasySave.Models
{
    /// <summary>
    /// Defines the type of backup to perform.
    /// </summary>
    public enum BackupType
    {
        /// <summary>
        /// Copies all files from source to destination regardless of changes.
        /// </summary>
        Full,

        /// <summary>
        /// Copies only files that are new or modified since the last backup.
        /// </summary>
        Differential
    }
}