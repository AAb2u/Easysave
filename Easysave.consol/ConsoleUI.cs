
using EasySave.Console.Languages;
using EasySave.Models;
using EasySave.ViewModels;

namespace EasySave.Console
{
    /// <summary>
    /// Handles all console display and user interaction.
    /// Acts as the "View" layer in MVVM for v1.0.
    /// </summary>
    public class ConsoleUI
    {
        private readonly MainViewModel _mainViewModel;
        private ILanguage _lang;

        public ConsoleUI(MainViewModel mainViewModel, ILanguage language)
        {
            _mainViewModel = mainViewModel;
            _lang = language;
        }

        // ── Main loop ────────────────────────────────────────────────────────────

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                string? input = System.Console.ReadLine()?.Trim();

                switch (input)
                {
                    case "1": ListJobs(); break;
                    case "2": AddJob(); break;
                    case "3": EditJob(); break;
                    case "4": DeleteJob(); break;
                    case "5": RunJob(); break;
                    case "6": RunAllJobs(); break;
                    case "7": ChangeLanguage(); break;
                    case "8": return;
                    default:
                        PrintError(_lang.InvalidChoice);
                        break;
                }

                System.Console.WriteLine();
                System.Console.WriteLine(_lang.PressEnterToContinue);
                System.Console.ReadLine();
            }
        }

        // ── Menu ─────────────────────────────────────────────────────────────────

        private void ShowMenu()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuTitle);
            System.Console.WriteLine(_lang.MenuListJobs);
            System.Console.WriteLine(_lang.MenuAddJob);
            System.Console.WriteLine(_lang.MenuEditJob);
            System.Console.WriteLine(_lang.MenuDeleteJob);
            System.Console.WriteLine(_lang.MenuRunJob);
            System.Console.WriteLine(_lang.MenuRunAll);
            System.Console.WriteLine(_lang.MenuChangeLanguage);
            System.Console.WriteLine(_lang.MenuExit);
            System.Console.WriteLine(new string('-', 30));
            System.Console.Write(_lang.EnterChoice);
        }

        // ── Actions ──────────────────────────────────────────────────────────────

        private void ListJobs()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuTitle);

            if (_mainViewModel.Jobs.Count == 0)
            {
                PrintWarning(_lang.NoJobsAvailable);
                return;
            }

            foreach (var job in _mainViewModel.Jobs)
            {
                string type = job.BackupType == BackupType.Full
                    ? _lang.BackupTypeFull
                    : _lang.BackupTypeDifferential;

                System.Console.WriteLine($"[{job.Id}] {job.Name}");
                System.Console.WriteLine($"    Source : {job.SourceDirectory}");
                System.Console.WriteLine($"    Dest   : {job.DestinationDirectory}");
                System.Console.WriteLine($"    Type   : {type}");
                System.Console.WriteLine();
            }
        }

        private void AddJob()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuAddJob);

            string name = ReadInput(_lang.EnterJobName);
            string source = ReadInput(_lang.EnterSourceDir);
            string dest = ReadInput(_lang.EnterDestDir);
            BackupType type = ReadBackupType();

            bool success = _mainViewModel.AddJob(name, source, dest, type);
            if (success)
                PrintSuccess(_lang.JobAdded);
            else
                PrintError(_mainViewModel.StatusMessage);
        }

        private void EditJob()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuEditJob);

            if (_mainViewModel.Jobs.Count == 0) { PrintWarning(_lang.NoJobsAvailable); return; }

            int id = ReadInt(_lang.EnterJobId);
            string name = ReadInput(_lang.EnterJobName);
            string source = ReadInput(_lang.EnterSourceDir);
            string dest = ReadInput(_lang.EnterDestDir);
            BackupType type = ReadBackupType();

            bool success = _mainViewModel.UpdateJob(id, name, source, dest, type);
            if (success)
                PrintSuccess(_lang.JobUpdated);
            else
                PrintError(_mainViewModel.StatusMessage);
        }

        private void DeleteJob()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuDeleteJob);

            if (_mainViewModel.Jobs.Count == 0) { PrintWarning(_lang.NoJobsAvailable); return; }

            int id = ReadInt(_lang.EnterJobId);
            bool success = _mainViewModel.RemoveJob(id);
            if (success)
                PrintSuccess(_lang.JobDeleted);
            else
                PrintError(_mainViewModel.StatusMessage);
        }

        private void RunJob()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuRunJob);

            if (_mainViewModel.Jobs.Count == 0) { PrintWarning(_lang.NoJobsAvailable); return; }

            System.Console.Write(_lang.EnterJobIds);
            string? input = System.Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            var ids = ParseJobIds(input);
            foreach (int id in ids)
            {
                var job = _mainViewModel.Jobs.FirstOrDefault(j => j.Id == id);
                if (job == null) { PrintError($"{_lang.JobNotFound} (ID {id})"); continue; }

                System.Console.WriteLine($"\n{_lang.JobRunning}{job.Name}");

                _mainViewModel.ExecuteJob(id);

                PrintSuccess($"{_lang.JobCompleted}{job.Name}");
            }
        }

        private void RunAllJobs()
        {
            System.Console.Clear();
            PrintTitle(_lang.MenuRunAll);

            if (_mainViewModel.Jobs.Count == 0) { PrintWarning(_lang.NoJobsAvailable); return; }

            foreach (var job in _mainViewModel.Jobs)
            {
                System.Console.WriteLine($"\n{_lang.JobRunning}{job.Name}");
                _mainViewModel.ExecuteJob(job.Id);
                PrintSuccess($"{_lang.JobCompleted}{job.Name}");
            }

            System.Console.WriteLine();
            PrintSuccess(_lang.AllJobsCompleted);
        }

        private void ChangeLanguage()
        {
            System.Console.Clear();
            System.Console.Write(_lang.SelectLanguage);
            string? input = System.Console.ReadLine()?.Trim();
            _lang = input == "2" ? new French() : new English();
        }

        // ── CLI execution (called from Program.cs) ───────────────────────────────

        /// <summary>
        /// Executes jobs directly from CLI arguments without showing the menu.
        /// Supports "1-3" (range) and "1;3" (list) formats.
        /// </summary>
        public void RunFromArgs(string arg)
        {
            var ids = ParseJobIds(arg);
            if (ids.Count == 0)
            {
                PrintError(_lang.InvalidChoice);
                return;
            }

            foreach (int id in ids)
            {
                var job = _mainViewModel.Jobs.FirstOrDefault(j => j.Id == id);
                if (job == null) { PrintError($"{_lang.JobNotFound} (ID {id})"); continue; }

                System.Console.WriteLine($"{_lang.JobRunning}{job.Name}");
                _mainViewModel.ExecuteJob(id);
                PrintSuccess($"{_lang.JobCompleted}{job.Name}");
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Parses "1-3" → [1,2,3] and "1;3" → [1,3]
        /// </summary>
        public static List<int> ParseJobIds(string input)
        {
            var ids = new List<int>();

            if (input.Contains('-'))
            {
                // Range: "1-3"
                var parts = input.Split('-');
                if (parts.Length == 2
                    && int.TryParse(parts[0].Trim(), out int from)
                    && int.TryParse(parts[1].Trim(), out int to))
                {
                    for (int i = from; i <= to; i++) ids.Add(i);
                }
            }
            else if (input.Contains(';'))
            {
                // List: "1;3"
                foreach (var part in input.Split(';'))
                    if (int.TryParse(part.Trim(), out int id)) ids.Add(id);
            }
            else
            {
                // Single: "2"
                if (int.TryParse(input.Trim(), out int id)) ids.Add(id);
            }

            return ids;
        }

        private string ReadInput(string prompt)
        {
            System.Console.Write(prompt);
            return System.Console.ReadLine()?.Trim() ?? string.Empty;
        }

        private int ReadInt(string prompt)
        {
            System.Console.Write(prompt);
            int.TryParse(System.Console.ReadLine()?.Trim(), out int value);
            return value;
        }

        private BackupType ReadBackupType()
        {
            System.Console.Write(_lang.EnterBackupType);
            string? input = System.Console.ReadLine()?.Trim();
            return input == "2" ? BackupType.Differential : BackupType.Full;
        }

        private void PrintTitle(string text)
        {
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine(text);
            System.Console.WriteLine(new string('=', text.Length));
            System.Console.ResetColor();
        }

        private void PrintSuccess(string text)
        {
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine(text);
            System.Console.ResetColor();
        }

        private void PrintError(string text)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine(text);
            System.Console.ResetColor();
        }

        private void PrintWarning(string text)
        {
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine(text);
            System.Console.ResetColor();
        }
    }
}