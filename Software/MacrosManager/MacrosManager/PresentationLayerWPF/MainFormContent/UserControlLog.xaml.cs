using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using BusinessLayer.Calculators;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.MainFormContent;
using PresentationLayerWPF.PDFHelper;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.Forms.MessageBox;

namespace PresentationLayerWPF.Main_Form_Content {
    /// <summary>
    /// Interaction logic for UserControlLog.xaml
    /// </summary>
    public partial class UserControlLog : System.Windows.Controls.UserControl, INotifyPropertyChanged {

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


        private void UserControlLog_Loaded(object sender, RoutedEventArgs e) 
        {
            this.Focus();
        }
        private void UserControlLog_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e) 
        {
            if (e.Key == Key.F1) 
            {
                PdfFileManager.OpenPdf("MacrosManagerLog.pdf");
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
            MessageBox.Show(message, "Error", (MessageBoxButtons)MessageBoxButton.OK, (MessageBoxIcon)MessageBoxImage.Error);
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

            intakeLogService.Delete(selectedIntakeLog.id);

            var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog).Reverse<IntakeLog>();
            IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
        }

        private void DeleteBiometricsLog(Button button) {
            BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
            if (selectedBiometricsLog == null)
                return;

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

            intakeLogService.Update(selectedIntakeLog);

            var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog);
            IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
        }

        private void UpdateBiometricsLog(Button button) {
            BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
            if (selectedBiometricsLog == null)
                return;

            biometricsLogsService.Update(selectedBiometricsLog);

            var filteredBiometricsLogs = AllBiometricLogs.Where(log => log != selectedBiometricsLog);
            BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            string dateText = txtSearchCaloriesSum.Text;
            if (VerifyDate(dateText)) {
                CaloriesCalculator caloriesCalculator = new CaloriesCalculator();
                MessageBox.Show("Calories for the day: " + caloriesCalculator.GetTotalCaloriesByDate(dateText));
            } else {
                MessageBox.Show("Entered date is not of format yyyy-mm-dd");
            }
        }

        private bool VerifyDate(string dateText) {
            DateTime parsedDate;
            string format = "yyyy-MM-dd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            bool isValid = DateTime.TryParseExact(dateText, format, provider, DateTimeStyles.None, out parsedDate);
            return isValid;
        }
    }
}
