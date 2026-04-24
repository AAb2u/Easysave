using EasySave.Models;
using EasyLog;
using EasyLog.Models;

namespace EasySave.Services
{
    /// <summary>
    /// Handles the file copy logic for full and differential backups.
    /// </summary>
    public class BackupService
    {
        private readonly Logger _logger;

        public BackupService(Logger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Executes a backup job (full or differential).
        /// Reports progress via the onProgress callback.
        /// </summary>
        public void Execute(
            BackupJob job,
            Action<StateEntry>? onProgress = null)
        {
            if (!Directory.Exists(job.SourceDirectory))
                throw new DirectoryNotFoundException($"Source directory not found: {job.SourceDirectory}");

            Directory.CreateDirectory(job.DestinationDirectory);

            // Collect all files to copy
            var allFiles = Directory.GetFiles(job.SourceDirectory, "*", SearchOption.AllDirectories);

            // Filter files for differential backup
            var filesToCopy = job.BackupType == BackupType.Differential
                ? FilterDifferential(allFiles, job.SourceDirectory, job.DestinationDirectory)
                : allFiles;

            int totalFiles = filesToCopy.Length;
            long totalSize = filesToCopy.Sum(f => new FileInfo(f).Length);
            int remainingFiles = totalFiles;
            long remainingSize = totalSize;

            // Initial state
            _logger.UpdateJobState(StateEntry.CreateActive(
                job.Name, totalFiles, totalSize, remainingFiles, remainingSize, "", ""));
            onProgress?.Invoke(StateEntry.CreateActive(
                job.Name, totalFiles, totalSize, remainingFiles, remainingSize, "", ""));

            foreach (var sourceFile in filesToCopy)
            {
                // Build destination path
                string relativePath = Path.GetRelativePath(job.SourceDirectory, sourceFile);
                string destFile = Path.Combine(job.DestinationDirectory, relativePath);

                // Ensure destination sub-directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(destFile)!);

                // Copy the file and measure transfer time
                long transferTimeMs = CopyFile(sourceFile, destFile);

                long fileSize = new FileInfo(sourceFile).Length;
                remainingFiles--;
                remainingSize -= fileSize;

                // Write log entry
                _logger.WriteLog(new LogEntry(
                    job.Name,
                    sourceFile,
                    destFile,
                    fileSize,
                    transferTimeMs));

                // Update state
                var state = StateEntry.CreateActive(
                    job.Name, totalFiles, totalSize,
                    remainingFiles, remainingSize,
                    sourceFile, destFile);

                _logger.UpdateJobState(state);
                onProgress?.Invoke(state);
            }

            // Mark job as inactive when done
            var finalState = StateEntry.CreateInactive(job.Name);
            _logger.UpdateJobState(finalState);
            onProgress?.Invoke(finalState);
        }

        // ── Private helpers ──────────────────────────────────────────────────────

        /// <summary>
        /// Returns only files that are new or modified compared to the destination.
        /// </summary>
        private string[] FilterDifferential(string[] allFiles, string sourceDir, string destDir)
        {
            return allFiles.Where(sourceFile =>
            {
                string relativePath = Path.GetRelativePath(sourceDir, sourceFile);
                string destFile = Path.Combine(destDir, relativePath);

                if (!File.Exists(destFile)) return true;

                // Copy if source is newer or different size
                var sourceInfo = new FileInfo(sourceFile);
                var destInfo = new FileInfo(destFile);
                return sourceInfo.LastWriteTimeUtc > destInfo.LastWriteTimeUtc
                    || sourceInfo.Length != destInfo.Length;
            }).ToArray();
        }

        /// <summary>
        /// Copies a file and returns the transfer time in ms.
        /// Returns a negative value if an error occurs.
        /// </summary>
        private long CopyFile(string source, string destination)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                File.Copy(source, destination, overwrite: true);
                stopwatch.Stop();
                return stopwatch.ElapsedMilliseconds;
            }
            catch
            {
                stopwatch.Stop();
                return -stopwatch.ElapsedMilliseconds; // Negative = error
            }
        }
    }
}