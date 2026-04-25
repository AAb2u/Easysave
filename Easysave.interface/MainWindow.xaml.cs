using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EasySave.Models;
using EasySave.Services;
using EasySave.ViewModels;
using EasyLog;
using EasyLog.Models;

namespace Easysave.Interface
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;
        private BackupService _backupService;
        private Logger _logger;

        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize services
            var settings = AppSettings.Default();
            _logger = new Logger(settings.LogDirectory, settings.StateDirectory);
            _viewModel = new MainViewModel(settings);
            _backupService = new BackupService(_logger);

            // Bind data
            JobsListBox.ItemsSource = _viewModel.Jobs;
            
            UpdateLogs("Interface WPF lancée");
        }

        private void RunBackup_Click(object sender, RoutedEventArgs e)
        {
            var selected = JobsListBox.SelectedItem as BackupJobViewModel;
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner une sauvegarde");
                return;
            }

            try
            {
                JobNameText.Text = $"Exécution : {selected.Name}";
                StatusText.Text = "En cours...";
                StatusBarText.Text = "Sauvegarde en cours...";
                StatusBarText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Orange);
                
                RunBackupButton.IsEnabled = false;

                var job = new BackupJob(selected.Id, selected.Name, selected.SourceDirectory, 
                    selected.DestinationDirectory, selected.BackupType);

                _backupService.Execute(job, (state) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (state.TotalFiles > 0)
                            FilesProgress.Value = ((state.TotalFiles - state.RemainingFiles) * 100.0) / state.TotalFiles;
                        if (state.TotalSize > 0)
                            SizeProgress.Value = ((state.TotalSize - state.RemainingSize) * 100.0) / state.TotalSize;

                        FilesText.Text = $"{state.TotalFiles - state.RemainingFiles} / {state.TotalFiles} fichiers";
                        SizeText.Text = $"{FormatSize(state.TotalSize - state.RemainingSize)} / {FormatSize(state.TotalSize)}";
                    });
                });

                Dispatcher.Invoke(() =>
                {
                    StatusText.Text = "✓ Sauvegarde terminée";
                    StatusBarText.Text = "Sauvegarde réussie";
                    StatusBarText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                    RunBackupButton.IsEnabled = true;
                    UpdateLogs($"✓ Sauvegarde '{selected.Name}' réussie");
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}");
                UpdateLogs($"✗ Erreur : {ex.Message}");
                StatusBarText.Text = "Erreur";
                StatusBarText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                RunBackupButton.IsEnabled = true;
            }
        }

        private void AddJob_Click(object sender, RoutedEventArgs e)
        {
            var result = PromptForJobDetails();
            if (result.HasValue)
            {
                var (name, source, dest, type) = result.Value;
                _viewModel.AddJob(name, source, dest, type);
                UpdateLogs("Nouveau job ajoute");
            }
        }

        private void DeleteJob_Click(object sender, RoutedEventArgs e)
        {
            var selected = JobsListBox.SelectedItem as BackupJobViewModel;
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner une sauvegarde");
                return;
            }

            if (MessageBox.Show($"Êtes-vous sûr de vouloir supprimer '{selected.Name}' ?", 
                "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _viewModel.RemoveJob(selected.Id);
                UpdateLogs($"🗑 Job '{selected.Name}' supprimé");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            JobsListBox.Items.Refresh();
            UpdateLogs("🔄 Liste actualisée");
        }

        private void UpdateLogs(string message)
        {
            LogsTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            LogsTextBox.ScrollToEnd();
        }

        private string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private (string, string, string, BackupType)? PromptForJobDetails()
        {
            // Simple dialog for adding a job
            var window = new Window
            {
                Title = "Ajouter une nouvelle sauvegarde",
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var nameLabel = new Label { Content = "Nom :" };
            var nameTextBox = new TextBox { Margin = new Thickness(10) };
            grid.Children.Add(nameLabel);
            grid.Children.Add(nameTextBox);
            Grid.SetRow(nameLabel, 0);
            Grid.SetRow(nameTextBox, 1);

            var sourceLabel = new Label { Content = "Dossier source :" };
            var sourceTextBox = new TextBox { Margin = new Thickness(10) };
            grid.Children.Add(sourceLabel);
            grid.Children.Add(sourceTextBox);
            Grid.SetRow(sourceLabel, 2);
            Grid.SetRow(sourceTextBox, 3);

            var destLabel = new Label { Content = "Dossier destination :" };
            var destTextBox = new TextBox { Margin = new Thickness(10) };
            grid.Children.Add(destLabel);
            grid.Children.Add(destTextBox);
            Grid.SetRow(destLabel, 4);
            Grid.SetRow(destTextBox, 5);

            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(10) };
            var okBtn = new Button { Content = "OK", Width = 70, Margin = new Thickness(5) };
            var cancelBtn = new Button { Content = "Annuler", Width = 70 };
            btnPanel.Children.Add(okBtn);
            btnPanel.Children.Add(cancelBtn);
            grid.Children.Add(btnPanel);
            Grid.SetRow(btnPanel, 6);

            window.Content = grid;

            (string, string, string, BackupType)? result = null;
            okBtn.Click += (s, e) =>
            {
                result = (nameTextBox.Text, sourceTextBox.Text, destTextBox.Text, BackupType.Full);
                window.Close();
            };
            cancelBtn.Click += (s, e) => window.Close();

            window.ShowDialog();
            return result;
        }
    }
}
