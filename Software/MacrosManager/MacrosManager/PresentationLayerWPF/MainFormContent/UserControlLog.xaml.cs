using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.MainFormContent;

namespace PresentationLayerWPF.Main_Form_Content {
    /// <summary>
    /// Interaction logic for UserControlLog.xaml
    /// </summary>
    public partial class UserControlLog : UserControl, INotifyPropertyChanged {

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private IntakeLogService intakeLogService;
        private BiometricsLogsService biometricsLogsService;
        private ObservableCollection<IntakeLog> _intakeLogs = new ObservableCollection<IntakeLog>();
        private ObservableCollection<BiometricsLog> _biometricsLogs;
        private ObservableCollection<IntakeLog> _selectedLogs;
        private ObservableCollection<IntakeLog> AllLogs;
        public ObservableCollection<IntakeLog> IntakeLogs {
            get { return _intakeLogs; }
            set {
                if (_intakeLogs != value) {
                    _intakeLogs = value;
                    OnPropertyChanged(nameof(IntakeLogs));
                }
            }
        }

        private ObservableCollection<BiometricsLog> AllBiometricLogs;

        public ObservableCollection<BiometricsLog> BiometricsLogs {
            get { return _biometricsLogs; }
            set {
                _biometricsLogs = value;
                OnPropertyChanged(nameof(BiometricsLogs));
            }
        }
        public ObservableCollection<IntakeLog> SelectedLogs {
            get { return _selectedLogs; }
            set {
                _selectedLogs = value;
                OnPropertyChanged(nameof(SelectedLogs));
            }
        }

        public UserControlLog() {
            InitializeComponent();
            DataContext = this;
            intakeLogService = new IntakeLogService();
            biometricsLogsService = new BiometricsLogsService();
            InitializeLogs();
            InitializeBiometricLogs();
            SelectedLogs = new ObservableCollection<IntakeLog>(IntakeLogs);
            Loaded += UserControlLog_Loaded;
        }

        private void InitializeLogs() {
            AllLogs = new ObservableCollection<IntakeLog>(intakeLogService.GetAllIntakeLogs().Reverse<IntakeLog>());
            IntakeLogs = AllLogs;
            OnPropertyChanged(nameof(IntakeLogs));
        }
        private void InitializeBiometricLogs() {
            AllBiometricLogs = new ObservableCollection<BiometricsLog>(biometricsLogsService.GetAllBiometricsLogs().Reverse<BiometricsLog>());
            BiometricsLogs = AllBiometricLogs;
            OnPropertyChanged(nameof(BiometricsLogs));
        }


        private void UserControlLog_Loaded(object sender, RoutedEventArgs e) {
            this.Focus();
        }
        private void UserControlLog_PreviewKeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.F1) {
                OpenPdfFile("MacrosManagerLog.pdf");
            }
        }


        /// <summary>
        /// This method opens a pdf file which contains instructions for specific screens
        /// It takes the main root of the project, opens up the Resources folder, gets the pdf and than it gives it the values
        /// needed to be shown properly in a newely made window.
        /// ScrollViewer is declared only for the responsibility of the window, so people can scroll if their screen is too small
        /// </summary>
        /// <author>Duje Blažević</author>
        private void OpenPdfFile(string fileName) {

            try {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string resourcesPath = System.IO.Path.Combine("Resources", fileName);
                string filePath = System.IO.Path.Combine(appDirectory, resourcesPath);

                var pdfViewer = new PdfViewer() {
                    Width = double.NaN,
                    Height = double.NaN,
                    SizeMode = SizeModes.FitToWidth,
                    Document = PdfDocument.Load(filePath),
                };

                pdfViewer.Document = PdfDocument.Load(filePath);

                var scrollViewer = new ScrollViewer {
                    Content = pdfViewer,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
                    CanContentScroll = true,
                };

                {
                    scrollViewer.PreviewMouseWheel += (sender, e) =>
                        e.Handled = true;
                };

                pdfViewer.Focus();

                var pdfViewerWindow = new Window {
                    Content = scrollViewer,
                    Title = "Login",
                    Width = double.NaN,
                    Height = double.NaN,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                };

                scrollViewer.Focus();
                pdfViewerWindow.Show();
            } catch (System.IO.FileNotFoundException ex) {
                MessageBox.Show($"PDF file not found.   {ex.Message} ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            } catch (Exception ex) {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddGoal_Click(object sender, RoutedEventArgs e) {
            MainFormGuiManager.SetMainFormContent(new UserControlAddLog());
        }
        /// <summary>
        /// Handles the TextChanged event for the search text box, filtering logs based on user input.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        /// <author>dsrecec20</author>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) {
            string searchText = txtSearch.Text.ToLower();
            try {
                if (tabControlLogs.SelectedIndex == 0) {
                    FilterIntakeLogs(searchText);
                } else if (tabControlLogs.SelectedIndex == 1) {
                    FilterBiometricsLogs(searchText);
                }
            } catch (IntakeLogException ex) {
                ShowErrorMessage(ex.Message);
            } catch (BiometricsLogException ex) {
                ShowErrorMessage(ex.Message);
            } catch (Exception ex) {
                ShowErrorMessage(ex.Message);
            }
        }

        private void FilterIntakeLogs(string searchText) {
            IEnumerable<IntakeLog> filteredIntakeLogs = AllLogs.Where(log =>
                (log.intakeTime.ToString("yyyy-MM-dd HH:mm") ?? "").ToLower().Contains(searchText) ||
                (log.amount.ToString() ?? "").ToLower().Contains(searchText) ||
                (log.TrackedItem?.name ?? "").ToLower().Contains(searchText) ||
                (log.Food?.name ?? "").ToLower().Contains(searchText) ||
                (log.IntakeType?.type ?? "").ToLower().Contains(searchText)
            ).Reverse<IntakeLog>();

            IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
        }

        private void FilterBiometricsLogs(string searchText) {
            IEnumerable<BiometricsLog> filteredBiometricsLogs = AllBiometricLogs.Where(log =>
                (log.date.ToString("yyyy-MM-dd") ?? "").ToLower().Contains(searchText) ||
                (log.value.ToString() ?? "").ToLower().Contains(searchText) ||
                (log.Biometric?.name ?? "").ToLower().Contains(searchText)
            ).Reverse<BiometricsLog>();

            BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
        }

        private void ShowErrorMessage(string message) {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        /// <summary>
        /// Handles the click event for the delete button, deleting the selected log entry.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        /// <author>dsrecec20</author>
        private void btnDelete_Click(object sender, RoutedEventArgs e) {
            try {
                Button button = sender as Button;
                if (button != null) {
                    if (tabControlLogs.SelectedIndex == 0) {
                        DeleteIntakeLog(button);
                    } else if (tabControlLogs.SelectedIndex == 1) {
                        DeleteBiometricsLog(button);
                    }
                }
            } catch (IntakeLogException ex) {
                MessageBox.Show(ex.Message);
            } catch (BiometricsLogException ex) {
                MessageBox.Show(ex.Message);
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteIntakeLog(Button button) {
            IntakeLog selectedIntakeLog = button.DataContext as IntakeLog;
            if (selectedIntakeLog == null)
                return;

            IntakeLogService intakeLogService = new IntakeLogService();
            intakeLogService.Delete(selectedIntakeLog.id);

            var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog).Reverse<IntakeLog>();
            IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
        }

        private void DeleteBiometricsLog(Button button) {
            BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
            if (selectedBiometricsLog == null)
                return;

            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            biometricsLogsService.Delete(selectedBiometricsLog.id);

            var filteredBiometricsLogs = AllBiometricLogs.Where(log => log != selectedBiometricsLog).Reverse<BiometricsLog>();
            BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
        }
        /// <summary>
        /// Handles the click event for the update button, updating the selected log entry.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        /// <author>dsrecec20</author>
        private void btnUpdate_Click(object sender, RoutedEventArgs e) {
            try {
                Button button = sender as Button;
                if (button == null)
                    return;

                if (tabControlLogs.SelectedIndex == 0) {
                    UpdateIntakeLog(button);
                } else if (tabControlLogs.SelectedIndex == 1) {
                    UpdateBiometricsLog(button);
                }
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateIntakeLog(Button button) {
            IntakeLog selectedIntakeLog = button.DataContext as IntakeLog;
            if (selectedIntakeLog == null)
                return;

            IntakeLogService intakeLogService = new IntakeLogService();
            intakeLogService.Update(selectedIntakeLog);

            var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog);
            IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
        }

        private void UpdateBiometricsLog(Button button) {
            BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
            if (selectedBiometricsLog == null)
                return;

            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            biometricsLogsService.Update(selectedBiometricsLog);

            var filteredBiometricsLogs = AllBiometricLogs.Where(log => log != selectedBiometricsLog);
            BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
        }
    }
}
