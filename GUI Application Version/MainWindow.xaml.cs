using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using CsvValidator.ViewModels;
using CsvValidator.Views;
using WinForms = System.Windows.Forms;

namespace CsvValidator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;

        public MainWindow()
        {
            _viewModel = new MainWindowViewModel();
            InitializeComponent();
            DataContext = _viewModel;
            
            // Subscribe to timezone changes to update display
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            
            // Show timezone dialog after window is loaded
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Show message explaining base timezone
            MessageBox.Show(
                "Please set the timezone for your CSV data files.\n\n" +
                "This should be the timezone where the data was recorded.\n" +
                "You can change the display timezone later using the 'Change Timezone' button.",
                "Set Base Timezone",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Show timezone dialog at startup
            var timezoneDialog = new TimezoneDialog(TimeSpan.Zero)
            {
                Owner = this,
                Title = "Set Base Timezone for CSV Data"
            };

            if (timezoneDialog.ShowDialog() == true)
            {
                _viewModel.BaseTimezone = timezoneDialog.SelectedTimezoneOffset;
            }
            else
            {
                // User cancelled, use UTC as default
                _viewModel.BaseTimezone = TimeSpan.Zero;
            }
            
            UpdateTimezoneDisplay();
        }

        private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainWindowViewModel.TimezoneOffset))
            {
                UpdateTimezoneDisplay();
            }
        }

        private void UpdateTimezoneDisplay()
        {
            var hours = (int)_viewModel.TimezoneOffset.TotalHours;
            var sign = hours >= 0 ? "+" : "";
            CurrentTimezoneTextBlock.Text = $"Display Timezone: UTC{sign}{hours}";
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                // Automatically clear existing entries when opening new files
                _viewModel.LoadCsvFiles(openFileDialog.FileNames, clearExisting: true);
            }
        }

        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            var folderDialog = new WinForms.FolderBrowserDialog
            {
                Description = "Select a folder containing CSV files"
            };

            if (folderDialog.ShowDialog() == WinForms.DialogResult.OK)
            {
                var csvFiles = Directory.GetFiles(folderDialog.SelectedPath, "*.csv", SearchOption.TopDirectoryOnly);
                
                if (csvFiles.Length == 0)
                {
                    MessageBox.Show("No CSV files found in the selected folder.", "No Files", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Automatically clear existing entries when opening new folder
                _viewModel.LoadCsvFiles(csvFiles, clearExisting: true);
            }
        }

        private void ChangeTimezone_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TimezoneDialog(_viewModel.TimezoneOffset)
            {
                Owner = this,
                Title = "Change Display Timezone"
            };

            if (dialog.ShowDialog() == true)
            {
                // Set the new display timezone (adjustment will be calculated automatically)
                _viewModel.TimezoneOffset = dialog.SelectedTimezoneOffset;
            }
        }

        private void RemoveEntries_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.Rows.Count == 0)
            {
                MessageBox.Show("There are no entries to remove.", "No Entries", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to remove all {_viewModel.Rows.Count} entries?",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _viewModel.ClearEntries();
            }
        }
    }
}
