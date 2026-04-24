using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using EasyLog.Models;

namespace EasyLog
{
    /// <summary>
    /// Main class of the EasyLog library.
    /// Handles writing daily log files and the real-time state file.
    /// </summary>
    public class Logger
    {
        private readonly string _logDirectory;
        private readonly string _stateFilePath;
        private readonly object _logLock = new object();
        private readonly object _stateLock = new object();

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        /// <summary>
        /// Initializes the Logger with custom directory paths.
        /// </summary>
        /// <param name="logDirectory">Directory where daily log files will be stored.</param>
        /// <param name="stateDirectory">Directory where the state.json file will be stored.</param>
        public Logger(string logDirectory, string stateDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
                throw new ArgumentException("Log directory cannot be null or empty.", nameof(logDirectory));
            if (string.IsNullOrWhiteSpace(stateDirectory))
                throw new ArgumentException("State directory cannot be null or empty.", nameof(stateDirectory));

            _logDirectory = logDirectory;
            _stateFilePath = Path.Combine(stateDirectory, "state.json");

            // Ensure directories exist
            Directory.CreateDirectory(_logDirectory);
            Directory.CreateDirectory(stateDirectory);
        }

        /// <summary>
        /// Writes a log entry to today's daily log file (e.g. 2024-01-15.json).
        /// Thread-safe.
        /// </summary>
        public void WriteLog(LogEntry entry)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));

            string logFilePath = Path.Combine(
                _logDirectory,
                $"{DateTime.Now:yyyy-MM-dd}.json"
            );

            lock (_logLock)
            {
                List<LogEntry> entries = ReadExistingEntries<LogEntry>(logFilePath);
                entries.Add(entry);
                WriteJsonFile(logFilePath, entries);
            }
        }

        /// <summary>
        /// Updates the real-time state file with the current state of all backup jobs.
        /// Thread-safe.
        /// </summary>
        public void WriteState(List<StateEntry> states)
        {
            if (states == null) throw new ArgumentNullException(nameof(states));

            lock (_stateLock)
            {
                WriteJsonFile(_stateFilePath, states);
            }
        }

        /// <summary>
        /// Updates the state of a single backup job inside the state file.
        /// Other jobs' states are preserved.
        /// Thread-safe.
        /// </summary>
        public void UpdateJobState(StateEntry updatedState)
        {
            if (updatedState == null) throw new ArgumentNullException(nameof(updatedState));

            lock (_stateLock)
            {
                List<StateEntry> states = ReadExistingEntries<StateEntry>(_stateFilePath);

                // Replace or add the job state
                int index = states.FindIndex(s => s.BackupName == updatedState.BackupName);
                if (index >= 0)
                    states[index] = updatedState;
                else
                    states.Add(updatedState);

                WriteJsonFile(_stateFilePath, states);
            }
        }

        /// <summary>
        /// Returns the path of today's log file.
        /// </summary>
        public string GetTodayLogFilePath()
        {
            return Path.Combine(_logDirectory, $"{DateTime.Now:yyyy-MM-dd}.json");
        }

        /// <summary>
        /// Returns the path of the state file.
        /// </summary>
        public string GetStateFilePath()
        {
            return _stateFilePath;
        }

        // ── Private helpers ──────────────────────────────────────────────────────

        private List<T> ReadExistingEntries<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath)) return new List<T>();

                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json)) return new List<T>();

                return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions)
                       ?? new List<T>();
            }
            catch
            {
                // If the file is corrupted or unreadable, start fresh
                return new List<T>();
            }
        }

        private void WriteJsonFile<T>(string filePath, T data)
        {
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(filePath, json);
        }
    }
}