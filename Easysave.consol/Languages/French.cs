namespace EasySave.Console.Languages
{
    public class French : ILanguage
    {
        public string MenuTitle => "=== EasySave v1.0 ===";
        public string MenuListJobs => "1. Lister les travaux de sauvegarde";
        public string MenuAddJob => "2. Ajouter un travail de sauvegarde";
        public string MenuEditJob => "3. Modifier un travail de sauvegarde";
        public string MenuDeleteJob => "4. Supprimer un travail de sauvegarde";
        public string MenuRunJob => "5. Exécuter un travail de sauvegarde";
        public string MenuRunAll => "6. Exécuter tous les travaux";
        public string MenuChangeLanguage => "7. Changer de langue";
        public string MenuExit => "8. Quitter";
        public string EnterChoice => "Votre choix : ";
        public string EnterJobName => "Nom du travail : ";
        public string EnterSourceDir => "Répertoire source : ";
        public string EnterDestDir => "Répertoire cible : ";
        public string EnterBackupType => "Type de sauvegarde (1 = Complète, 2 = Différentielle) : ";
        public string EnterJobId => "ID du travail : ";
        public string BackupTypeFull => "Complète";
        public string BackupTypeDifferential => "Différentielle";
        public string JobAdded => "Travail ajouté avec succès.";
        public string JobUpdated => "Travail modifié avec succès.";
        public string JobDeleted => "Travail supprimé avec succès.";
        public string JobNotFound => "Travail introuvable.";
        public string JobRunning => "Exécution du travail : ";
        public string JobCompleted => "Travail terminé : ";
        public string AllJobsCompleted => "Tous les travaux sont terminés.";
        public string NoJobsAvailable => "Aucun travail de sauvegarde disponible.";
        public string MaxJobsReached => "Maximum de 5 travaux atteint.";
        public string InvalidChoice => "Choix invalide. Veuillez réessayer.";
        public string EnterJobIds => "Entrez les IDs des travaux (ex : 1-3 ou 1;3) : ";
        public string PressEnterToContinue => "Appuyez sur Entrée pour continuer...";
        public string SelectLanguage => "Choisir la langue (1 = Anglais, 2 = Français) : ";
        public string ProgressLabel => "Progression";
        public string RemainingFilesLabel => "Fichiers restants";
    }
}