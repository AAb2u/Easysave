namespace EasySave.Console.Languages
{
    /// <summary>
    /// Interface defining all UI strings.
    /// Implement this to add a new language.
    /// </summary>
    public interface ILanguage
    {
        string MenuTitle { get; }
        string MenuListJobs { get; }
        string MenuAddJob { get; }
        string MenuEditJob { get; }
        string MenuDeleteJob { get; }
        string MenuRunJob { get; }
        string MenuRunAll { get; }
        string MenuChangeLanguage { get; }
        string MenuExit { get; }
        string EnterChoice { get; }
        string EnterJobName { get; }
        string EnterSourceDir { get; }
        string EnterDestDir { get; }
        string EnterBackupType { get; }
        string EnterJobId { get; }
        string BackupTypeFull { get; }
        string BackupTypeDifferential { get; }
        string JobAdded { get; }
        string JobUpdated { get; }
        string JobDeleted { get; }
        string JobNotFound { get; }
        string JobRunning { get; }
        string JobCompleted { get; }
        string AllJobsCompleted { get; }
        string NoJobsAvailable { get; }
        string MaxJobsReached { get; }
        string InvalidChoice { get; }
        string EnterJobIds { get; }
        string PressEnterToContinue { get; }
        string SelectLanguage { get; }
        string ProgressLabel { get; }
        string RemainingFilesLabel { get; }
    }
}