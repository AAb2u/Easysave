using EasySave.Console;
using EasySave.Console.Languages;
using EasySave.Models;
using EasySave.ViewModels;

/// <summary>
/// Entry point of EasySave.Console.
/// Handles CLI arguments and launches the interactive menu.
/// 
/// Usage:
///   EasySave.exe          → interactive menu
///   EasySave.exe 1-3      → run jobs 1 to 3
///   EasySave.exe 1;3      → run jobs 1 and 3
/// </summary>

// Load settings and build the ViewModel
var settings = AppSettings.Default();
var mainViewModel = new MainViewModel(settings);

// Default language: English
ILanguage language = new English();

// Build the UI
var ui = new ConsoleUI(mainViewModel, language);

// CLI mode: argument passed directly
if (args.Length > 0)
{
    ui.RunFromArgs(args[0]);
}
else
{
    // Interactive menu mode
    ui.Run();
}