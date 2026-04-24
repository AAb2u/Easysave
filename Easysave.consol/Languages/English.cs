namespace EasySave.Console.Languages
{
    public class English : ILanguage
    {
        public string MenuTitle => "=== EasySave v1.0 ===";
        public string MenuListJobs => "1. List backup jobs";
        public string MenuAddJob => "2. Add a backup job";
        public string MenuEditJob => "3. Edit a backup job";
        public string MenuDeleteJob => "4. Delete a backup job";
        public string MenuRunJob => "5. Run a backup job";
        public string MenuRunAll => "6. Run all backup jobs";
        public string MenuChangeLanguage => "7. Change language";
        public string MenuExit => "8. Exit";
        public string EnterChoice => "Your choice: ";
        public string EnterJobName => "Job name: ";
        public string EnterSourceDir => "Source directory: ";
        public string EnterDestDir => "Destination directory: ";
        public string EnterBackupType => "Backup type (1 = Full, 2 = Differential): ";
        public string EnterJobId => "Job ID: ";
        public string BackupTypeFull => "Full";
        public string BackupTypeDifferential => "Differential";
        public string JobAdded => "Job added successfully.";
        public string JobUpdated => "Job updated successfully.";
        public string JobDeleted => "Job deleted successfully.";
        public string JobNotFound => "Job not found.";
        public string JobRunning => "Running job: ";
        public string JobCompleted => "Job completed: ";
        public string AllJobsCompleted => "All jobs completed.";
        public string NoJobsAvailable => "No backup jobs available.";
        public string MaxJobsReached => "Maximum of 5 jobs reached.";
        public string InvalidChoice => "Invalid choice. Please try again.";
        public string EnterJobIds => "Enter job IDs (e.g. 1-3 or 1;3): ";
        public string PressEnterToContinue => "Press Enter to continue...";
        public string SelectLanguage => "Select language (1 = English, 2 = French): ";
        public string ProgressLabel => "Progress";
        public string RemainingFilesLabel => "Remaining files";
    }
}