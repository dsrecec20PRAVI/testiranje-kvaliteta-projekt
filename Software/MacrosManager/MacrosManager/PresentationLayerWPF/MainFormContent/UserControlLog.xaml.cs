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
using PresentationLayerWPF.PDFHelper;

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


        private void UserControlLog_Loaded(object sender, RoutedEventArgs e) 
        {
            this.Focus();
        }
        private void UserControlLog_PreviewKeyDown(object sender, KeyEventArgs e) 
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
                    // Intake Logs Tab
                    IEnumerable<IntakeLog> filteredIntakeLogs = AllLogs.Where(log =>
                         (log.intakeTime.ToString("yyyy-MM-dd HH:mm") ?? "").ToLower().Contains(searchText) ||
                         (log.amount.ToString() ?? "").ToLower().Contains(searchText) ||
                         (log.TrackedItem?.name ?? "").ToLower().Contains(searchText) ||
                         (log.Food?.name ?? "").ToLower().Contains(searchText) ||
                         (log.IntakeType?.type ?? "").ToLower().Contains(searchText)
                     ).Reverse<IntakeLog>();

                    IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);

                } else if (tabControlLogs.SelectedIndex == 1) {
                    IEnumerable<BiometricsLog> filteredBiometricsLogs = AllBiometricLogs.Where(log =>
                        (log.date.ToString("yyyy-MM-dd") ?? "").ToLower().Contains(searchText) ||
                        (log.value.ToString() ?? "").ToLower().Contains(searchText) ||
                        (log.Biometric?.name ?? "").ToLower().Contains(searchText)
                    ).Reverse<BiometricsLog>();
                    BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
                }
            } catch (IntakeLogException ex) {
                MessageBox.Show(ex.Message);
            } catch (BiometricsLogException ex) {
                MessageBox.Show(ex.Message);
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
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
                        //Intake Tab
                        IntakeLog selectedIntakeLog = button.DataContext as IntakeLog;
                        if (selectedIntakeLog != null) {

                            IntakeLogService intakeLogService = new IntakeLogService();
                            intakeLogService.Delete(selectedIntakeLog.id);
                        }
                        var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog).Reverse<IntakeLog>();
                        IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
                    }
                    else if (tabControlLogs.SelectedIndex == 1) 
                    {
                        //Biometrics Tab
                        BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
                        if (selectedBiometricsLog != null) {
                            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
                            biometricsLogsService.Delete(selectedBiometricsLog.id);
                        }
                        var filteredBiometricsLogs = AllBiometricLogs.Where(log => log != selectedBiometricsLog).Reverse<BiometricsLog>();
                        BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
                    }
                }
            } catch(IntakeLogException ex){
                MessageBox.Show(ex.Message);
            }catch(BiometricsLogException ex) {
                MessageBox.Show(ex.Message);
            } catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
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
                if (button != null) {
                    if (tabControlLogs.SelectedIndex == 0) {
                        //Intake Tab
                        IntakeLog selectedIntakeLog = button.DataContext as IntakeLog;
                        if (selectedIntakeLog != null) {

                            IntakeLogService intakeLogService = new IntakeLogService();
                            intakeLogService.Update(selectedIntakeLog);
                        }
                        var filteredIntakeLogs = AllLogs.Where(log => log != selectedIntakeLog);
                        IntakeLogs = new ObservableCollection<IntakeLog>(filteredIntakeLogs);
                    } else if (tabControlLogs.SelectedIndex == 1) {
                        //Biometrics Tab
                        BiometricsLog selectedBiometricsLog = button.DataContext as BiometricsLog;
                        if (selectedBiometricsLog != null) {
                            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
                            biometricsLogsService.Update(selectedBiometricsLog);
                        }
                        var filteredBiometricsLogs = AllBiometricLogs.Where(log => log != selectedBiometricsLog);
                        BiometricsLogs = new ObservableCollection<BiometricsLog>(filteredBiometricsLogs);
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
    }
}
