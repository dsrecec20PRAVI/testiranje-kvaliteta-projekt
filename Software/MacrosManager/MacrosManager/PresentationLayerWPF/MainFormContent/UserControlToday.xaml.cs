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
using EntityLayer.Singletons;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;

namespace PresentationLayerWPF.Main_Form_Content
{
    /// <summary>
    /// Interaction logic for UserControlToday.xaml
    /// Author: mcrnolatec
    /// </summary>
    public partial class UserControlToday : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<TodayIntakeGoal> _todayIntakeGoals = new ObservableCollection<TodayIntakeGoal>();
        public class TodayIntakeGoal : INotifyPropertyChanged
        {
            private IntakeGoal _intakeGoals;
            public IntakeGoal IntakeGoals
            {
                get { return _intakeGoals; }
                set
                {
                    if (_intakeGoals != value)
                    {
                        _intakeGoals = value;
                        OnPropertyChanged(nameof(IntakeGoals));
                    }
                }
            }

            private decimal _intakeAmount;

            public event PropertyChangedEventHandler PropertyChanged;

            public decimal IntakeAmount
            {
                get { return _intakeAmount; }
                set
                {
                    if (_intakeAmount != value)
                    {
                        _intakeAmount = value;
                        OnPropertyChanged(nameof(IntakeAmount));
                    }
                }
            }
            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public ObservableCollection<TodayBiometricsGoal> _todayBiometricsGoals = new ObservableCollection<TodayBiometricsGoal>();
        public class TodayBiometricsGoal : INotifyPropertyChanged
        {
            private BiometricsGoal _biometricsGoals;
            public BiometricsGoal BiometricsGoals
            {
                get { return _biometricsGoals; }
                set
                {
                    if (_biometricsGoals != value)
                    {
                        _biometricsGoals = value;
                        OnPropertyChanged(nameof(BiometricsGoals));
                    }
                }
            }

            private decimal _biometricsAmount;

            public event PropertyChangedEventHandler PropertyChanged;

            public decimal BiometricsAmount
            {
                get { return _biometricsAmount; }
                set
                {
                    if (_biometricsAmount != value)
                    {
                        _biometricsAmount = value;
                        OnPropertyChanged(nameof(BiometricsAmount));
                    }
                }
            }
            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<BiometricsGoal> _activeBiometricGoals;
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

        public UserControlToday()
        {
            InitializeComponent();
            Loaded += UserControlToday_Loaded;
            this.DataContext = this;

            LoadActiveGoals();
            icActiveIntakeGoals.ItemsSource = _todayIntakeGoals;
            icActiveBiometricGoals.ItemsSource = _todayBiometricsGoals;
        }

        private void LoadActiveGoals()
        {
            BiometricsGoalService biometricsGoalService = new BiometricsGoalService();
            List<BiometricsGoal> biometricsGoalsList = biometricsGoalService.GetAllActiveByUserId(LoggedUserSingleton.Instance.User.id);
            _activeBiometricGoals = new ObservableCollection<BiometricsGoal>(biometricsGoalsList);

            IntakeGoalService intakeGoalService = new IntakeGoalService();
            List<IntakeGoal> intakeGoalsList = intakeGoalService.GetAllActiveByUserId(LoggedUserSingleton.Instance.User.id);
            _activeIntakeGoals = new ObservableCollection<IntakeGoal>(intakeGoalsList);

            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            List<BiometricsLog> biometricsLogsList = new List<BiometricsLog>();

            List<TodayBiometricsGoal> todayBiometricsGoals = new List<TodayBiometricsGoal>();

            foreach (BiometricsGoal bg in biometricsGoalsList)
            {
                TodayBiometricsGoal todayBiometricsGoal = new TodayBiometricsGoal();
                todayBiometricsGoal.BiometricsGoals = bg;
                todayBiometricsGoal.BiometricsAmount = biometricsLogsService.GetLogsByBiometric(bg.Biometric).LastOrDefault().value;
                todayBiometricsGoals.Add(todayBiometricsGoal);
            }
            _todayBiometricsGoals = new ObservableCollection<TodayBiometricsGoal>(todayBiometricsGoals);
            icActiveBiometricGoals.ItemsSource = _todayBiometricsGoals;

            IntakeLogService intakeLogService = new IntakeLogService();
            List<IntakeLog> intakeLogsList = new List<IntakeLog>();

            List<TodayIntakeGoal> todayIntakeGoals = new List<TodayIntakeGoal>();

            foreach (IntakeGoal ig in intakeGoalsList)
            {
                TodayIntakeGoal todayIntakeGoal = new TodayIntakeGoal();
                todayIntakeGoal.IntakeGoals = ig;
                intakeLogsList = intakeLogService.GetAllByCurrentDateAndUserIdAndTrackedItemId(DateTime.Now, LoggedUserSingleton.Instance.User.id, ig.idTrackedItem);
                todayIntakeGoal.IntakeAmount = intakeLogsList.Sum(row => row.amount);
                todayIntakeGoals.Add(todayIntakeGoal);
            }

            _todayIntakeGoals = new ObservableCollection<TodayIntakeGoal>(todayIntakeGoals);
            icActiveIntakeGoals.ItemsSource = _todayIntakeGoals;
        }

        private void UserControlToday_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }
        private void UserControlToday_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                OpenPdfFile("MacrosManagerToday.pdf");
            }
        }


        /// <summary>
        /// This method opens a pdf file which contains instructions for specific screens
        /// It takes the main root of the project, opens up the Resources folder, gets the pdf and than it gives it the values
        /// needed to be shown properly in a newely made window.
        /// ScrollViewer is declared only for the responsibility of the window, so people can scroll if their screen is too small
        /// </summary>
        /// <author>Duje Blažević</author>
        private void OpenPdfFile(string fileName)
        {

            try
            {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string resourcesPath = System.IO.Path.Combine("Resources", fileName);
                string filePath = System.IO.Path.Combine(appDirectory, resourcesPath);

                var pdfViewer = new PdfViewer()
                {
                    Width = double.NaN,
                    Height = double.NaN,
                    SizeMode = SizeModes.FitToWidth,
                    Document = PdfDocument.Load(filePath),
                };

                pdfViewer.Document = PdfDocument.Load(filePath);

                var scrollViewer = new ScrollViewer
                {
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

                var pdfViewerWindow = new Window
                {
                    Content = scrollViewer,
                    Title = "Login",
                    Width = double.NaN,
                    Height = double.NaN,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                };

                scrollViewer.Focus();
                pdfViewerWindow.Show();
            } catch (System.IO.FileNotFoundException ex)
            {
                MessageBox.Show($"PDF file not found.   {ex.Message} ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            } catch (Exception ex)
            {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddNewGoal_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnGoalDetails_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAllGoals_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnLogFood_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAddLog_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                TodayIntakeGoal selectedTodayIntakeGoal = button.DataContext as TodayIntakeGoal;
                if (selectedTodayIntakeGoal != null)
                {
                    var intakeGoal = selectedTodayIntakeGoal.IntakeGoals;
                    var amount = selectedTodayIntakeGoal.IntakeAmount;

                    IntakeLogService intakeLogService = new IntakeLogService();
                    IntakeLog intakeLog = new IntakeLog();

                    ContentPresenter itemContainer = FindVisualParent<ContentPresenter>(button);
                    TextBox txtTrackedItemAmount = FindChild<TextBox>(itemContainer, "txtTrackedItemAmount");

                    intakeLog.idTrackedItem = selectedTodayIntakeGoal.IntakeGoals.idTrackedItem;
                    intakeLog.idUser = selectedTodayIntakeGoal.IntakeGoals.idUser;
                    intakeLog.idIntakeType = 2;
                    intakeLog.idFood = null;
                    intakeLog.amount = decimal.Parse(txtTrackedItemAmount.Text.ToString());
                    intakeLog.intakeTime = DateTime.Now;

                    intakeLogService.Add(intakeLog);
                    selectedTodayIntakeGoal.IntakeAmount += intakeLog.amount;
                }
            }
        }
        private T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            T foundChild = null;
            int childCount = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T childType && ((FrameworkElement)child).Name == childName)
                {
                    foundChild = childType;
                    break;
                }

                foundChild = FindChild<T>(child, childName);

                if (foundChild != null)
                    break;
            }

            return foundChild;
        }
        private T FindVisualParent<T>(DependencyObject element) where T : DependencyObject
        {
            while (element != null && !(element is T))
            {
                element = VisualTreeHelper.GetParent(element);
            }

            return (T)element;
        }

        private void btnAddBiometricsLog_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                TodayBiometricsGoal selectedTodayBiometricsGoal = button.DataContext as TodayBiometricsGoal;
                if (selectedTodayBiometricsGoal != null)
                {
                    var biometricsGoal = selectedTodayBiometricsGoal.BiometricsGoals;
                    var amount = selectedTodayBiometricsGoal.BiometricsAmount;

                    BiometricsLogsService biometricsLogService = new BiometricsLogsService();
                    BiometricsLog biometricsLog = new BiometricsLog();

                    ContentPresenter itemContainer = FindVisualParent<ContentPresenter>(button);
                    TextBox txtBiometricsAmount = FindChild<TextBox>(itemContainer, "txtBiometricsAmount");

                    biometricsLog.idBiometrics = biometricsGoal.idBiometrics;
                    biometricsLog.idUser = biometricsGoal.idUser;
                    biometricsLog.value = decimal.Parse(txtBiometricsAmount.Text.ToString());
                    biometricsLog.date = DateTime.Now;

                    biometricsLogService.Add(biometricsLog);
                    selectedTodayBiometricsGoal.BiometricsAmount = biometricsLog.value;
                }
            }

        }
    }
}
