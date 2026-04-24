using EasyLog;
using EasySave.Models;
using EasySave.Services;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace EasySave.ViewModels
{
    /// <summary>
    /// Central ViewModel — manages the list of backup jobs and their execution.
    /// Used by EasySave.Console in v1.0, ready for WPF binding in v2.0.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private const int MaxJobs = 5;

        private readonly BackupService _backupService;
        private readonly string _configFilePath;

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        // ── Observable collection — bindable in WPF v2.0 ────────────────────────
        public ObservableCollection<BackupJobViewModel> Jobs { get; } = new();

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        public MainViewModel(AppSettings settings)
        {
            var logger = new Logger(settings.LogDirectory, settings.StateDirectory);
            _backupService = new BackupService(logger);
            _configFilePath = Path.Combine(settings.ConfigDirectory, "jobs.json");

            Directory.CreateDirectory(settings.ConfigDirectory);
            LoadJobs();
        }

        // ── Job CRUD ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Adds a new backup job. Maximum 5 jobs allowed.
        /// </summary>
        public bool AddJob(string name, string source, string destination, BackupType type)
        {
            if (Jobs.Count >= MaxJobs)
            {
                StatusMessage = $"Maximum {MaxJobs} backup jobs allowed.";
                return false;
            }

            int newId = Jobs.Count > 0 ? Jobs.Max(j => j.Id) + 1 : 1;
            var job = new BackupJob(newId, name, source, destination, type);
            Jobs.Add(new BackupJobViewModel(job));
            SaveJobs();
            return true;
        }

        /// <summary>
        /// Updates an existing job by its ID.
        /// </summary>
        public bool UpdateJob(int id, string name, string source, string destination, BackupType type)
        {
            var vm = Jobs.FirstOrDefault(j => j.Id == id);
            if (vm == null)
            {
                StatusMessage = $"Job with ID {id} not found.";
                return false;
            }

            vm.Name = name;
            vm.SourceDirectory = source;
            vm.DestinationDirectory = destination;
            vm.BackupType = type;
            SaveJobs();
            return true;
        }

        /// <summary>
        /// Removes a job by its ID.
        /// </summary>
        public bool RemoveJob(int id)
        {
            var vm = Jobs.FirstOrDefault(j => j.Id == id);
            if (vm == null)
            {
                StatusMessage = $"Job with ID {id} not found.";
                return false;
            }

            Jobs.Remove(vm);
            SaveJobs();
            return true;
        }

        // ── Execution ────────────────────────────────────────────────────────────

        /// <summary>
        /// Executes a single job by its ID.
        /// </summary>
        public void ExecuteJob(int id)
        {
            var vm = Jobs.FirstOrDefault(j => j.Id == id);
            if (vm == null)
            {
                StatusMessage = $"Job with ID {id} not found.";
                return;
            }

            StatusMessage = $"Running job: {vm.Name}...";
            _backupService.Execute(vm.ToModel(), state =>
            {
                vm.Status = state.Status;
                vm.Progress = state.Progress;
                vm.RemainingFiles = state.RemainingFiles;
                vm.RemainingSize = state.RemainingSize;
                vm.CurrentFile = state.CurrentSourceFile;
            });
            StatusMessage = $"Job '{vm.Name}' completed.";
        }

        /// <summary>
        /// Executes a list of jobs sequentially by their IDs.
        /// </summary>
        public void ExecuteJobs(IEnumerable<int> ids)
        {
            foreach (int id in ids)
                ExecuteJob(id);
        }

        /// <summary>
        /// Executes all jobs sequentially.
        /// </summary>
        public void ExecuteAllJobs()
        {
            ExecuteJobs(Jobs.Select(j => j.Id));
        }

        // ── Persistence ──────────────────────────────────────────────────────────

        private void SaveJobs()
        {
            var models = Jobs.Select(j => j.ToModel()).ToList();
            string json = JsonSerializer.Serialize(models, _jsonOptions);
            File.WriteAllText(_configFilePath, json);
        }

        private void LoadJobs()
        {
            if (!File.Exists(_configFilePath)) return;

            try
            {
                string json = File.ReadAllText(_configFilePath);
                var models = JsonSerializer.Deserialize<List<BackupJob>>(json, _jsonOptions);
                if (models == null) return;

                foreach (var model in models)
                    Jobs.Add(new BackupJobViewModel(model));
            }
            catch
            {
                StatusMessage = "Warning: Could not load saved jobs.";
            }
        }
    }
}