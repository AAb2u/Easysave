
using EasySave.Models;

namespace EasySave.ViewModels
{
    /// <summary>
    /// ViewModel for a single backup job.
    /// Wraps BackupJob model with bindable properties.
    /// </summary>
    public class BackupJobViewModel : BaseViewModel
    {
        private BackupJob _model;

        public BackupJobViewModel(BackupJob model)
        {
            _model = model;
        }

        public int Id
        {
            get => _model.Id;
            set { _model.Id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _model.Name;
            set { _model.Name = value; OnPropertyChanged(); }
        }

        public string SourceDirectory
        {
            get => _model.SourceDirectory;
            set { _model.SourceDirectory = value; OnPropertyChanged(); }
        }

        public string DestinationDirectory
        {
            get => _model.DestinationDirectory;
            set { _model.DestinationDirectory = value; OnPropertyChanged(); }
        }

        public BackupType BackupType
        {
            get => _model.BackupType;
            set { _model.BackupType = value; OnPropertyChanged(); }
        }

        // ── Progress (updated during execution) ─────────────────────────────────

        private string _status = "Inactive";
        public string Status
        {
            get => _status;
            set => SetField(ref _status, value);
        }

        private double _progress;
        public double Progress
        {
            get => _progress;
            set => SetField(ref _progress, value);
        }

        private int _remainingFiles;
        public int RemainingFiles
        {
            get => _remainingFiles;
            set => SetField(ref _remainingFiles, value);
        }

        private long _remainingSize;
        public long RemainingSize
        {
            get => _remainingSize;
            set => SetField(ref _remainingSize, value);
        }

        private string _currentFile = string.Empty;
        public string CurrentFile
        {
            get => _currentFile;
            set => SetField(ref _currentFile, value);
        }

        /// <summary>
        /// Returns the underlying model (used for serialization).
        /// </summary>
        public BackupJob ToModel() => _model;
    }
}