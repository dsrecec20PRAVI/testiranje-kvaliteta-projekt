using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Repositories;
using EntityLayer.Singletons;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.Main_Form_Content;
using PresentationLayerWPF.PDFHelper;
using static PresentationLayerWPF.MainFormContent.UserControlAddFood;

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlGoals.xaml
    /// </summary>
    public partial class UserControlGoals : UserControl, INotifyPropertyChanged 
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ObservableCollection<IntakeGoal> _activeIntakeGoals = new ObservableCollection<IntakeGoal>();
        public ObservableCollection<IntakeGoal> ActiveIntakeGoals
        {
            get { return _activeIntakeGoals; }
            set
            {
                if (_activeIntakeGoals != value)
                {
                    _activeIntakeGoals = value;
                    OnPropertyChanged(nameof(ActiveIntakeGoals));
                }
            }
        }

        private ObservableCollection<IntakeGoal> _endedIntakeGoals = new ObservableCollection<IntakeGoal>();
        public ObservableCollection<IntakeGoal> EndedIntakeGoals
        {
            get { return _endedIntakeGoals; }
            set
            {
                if (_endedIntakeGoals != value)
                {
                    _endedIntakeGoals = value;
                    OnPropertyChanged(nameof(EndedIntakeGoals));
                }
            }
        }

        private ObservableCollection<BiometricsGoal> _activeBiometricGoals = new ObservableCollection<BiometricsGoal>();
        public ObservableCollection<BiometricsGoal> ActiveBiometricGoals
        {
            get { return _activeBiometricGoals; }
            set
            {
                if (_activeBiometricGoals != value)
                {
                    _activeBiometricGoals = value;
                    OnPropertyChanged(nameof(ActiveBiometricGoals));
                }
            }
        }

        private ObservableCollection<BiometricsGoal> _endedBiometricGoals = new ObservableCollection<BiometricsGoal>();
        public ObservableCollection<BiometricsGoal> EndedBiometricGoals
        {
            get { return _endedBiometricGoals; }
            set
            {
                if (_endedBiometricGoals != value)
                {
                    _endedBiometricGoals = value;
                    OnPropertyChanged(nameof(EndedBiometricGoals));
                }
            }
        }
        public UserControlGoals()
        {
            InitializeComponent();
            Loaded += UserControlGoals_Loaded;

            DataContext = this;

            LoadIntakeGoals();
            LoadBiometricGoals();

            if (!_activeIntakeGoals.Any()) titleActiveIntakeGoals.Visibility = Visibility.Collapsed;
            if (!_endedIntakeGoals.Any()) titleEndedIntakeGoals.Visibility = Visibility.Collapsed;
            if (!_activeBiometricGoals.Any()) titleActiveBiometricGoals.Visibility = Visibility.Collapsed;
            if (!_endedBiometricGoals.Any()) titleEndedBiometricGoals.Visibility = Visibility.Collapsed;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UserControlGoals_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }
        private void UserControlGoals_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerGoals.pdf");
            }
        }

        /// <summary>
        /// Starts UserControlAddGoal. (vdraganic21)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddGoal_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlAddGoal());
        }

        private void LoadBiometricGoals()
        {
            BiometricsGoalService biometricsGoalService = new BiometricsGoalService(new BiometricsGoalRepository());

            try
            {
                //TO DO get from cache
                List<BiometricsGoal> activeBiometricGoalsList = biometricsGoalService.GetAllActiveByUserId(LoggedUserSingleton.Instance.User.id);
                List<BiometricsGoal> endedBiometricGoalsList = biometricsGoalService.GetAllActiveByUserId(LoggedUserSingleton.Instance.User.id);

                _activeBiometricGoals = new ObservableCollection<BiometricsGoal>(activeBiometricGoalsList);
                _endedBiometricGoals = new ObservableCollection<BiometricsGoal>(endedBiometricGoalsList);
            }
            catch (Exception)
            {
                MessageBox.Show("Unknown error while loading biometric goals.");
                MainFormGuiManager.SetMainFormContent(new UserControlToday());
            }
        }

        private void LoadIntakeGoals()
        {
            IntakeGoalService intakeGoalService = new IntakeGoalService();

            try
            {
                //TO DO get from cache
                List<IntakeGoal> activeIntakeGoalsList = intakeGoalService.GetAllActiveByUserId(LoggedUserSingleton.Instance.User.id);
                List<IntakeGoal> endedIntakeGoalsList = intakeGoalService.GetAllEndedByUserId(LoggedUserSingleton.Instance.User.id);

                _activeIntakeGoals = new ObservableCollection<IntakeGoal>(activeIntakeGoalsList);
                _endedIntakeGoals = new ObservableCollection<IntakeGoal>(endedIntakeGoalsList);
            }
            catch (Exception)
            {
                MessageBox.Show("Unknown error while loading biometric goals.");
                MainFormGuiManager.SetMainFormContent(new UserControlToday());
            }
        }

        private void DetailsIntakeGoal(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                IntakeGoal selectedGoal = button.DataContext as IntakeGoal;

                if (selectedGoal != null)
                {
                    MainFormGuiManager.SetMainFormContent(new UserControlIntakeGoalDetails(selectedGoal));
                }
            }
        }

        private void DetailsBiometricGoal(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                BiometricsGoal selectedGoal = button.DataContext as BiometricsGoal;

                if (selectedGoal != null)
                {
                    MainFormGuiManager.SetMainFormContent(new UserControlBiometricGoalDetails(selectedGoal));
                }
            }
        }

        private void btnOpenMacrosCalculator_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlMacrosCalculator());
        }
    }
}
