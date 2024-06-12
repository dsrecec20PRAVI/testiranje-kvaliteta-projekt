using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using EntityLayer.Singletons;
using EntityLayer.Singletons.LoggedUser;
using System;
using System.Collections.Generic;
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
using Patagames.Pdf.Net.Controls.Wpf;
using Patagames.Pdf.Net;
using PresentationLayerWPF.Verifiers;

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlAddGoal.xaml (vdraganic21)
    /// </summary>
    public partial class UserControlAddGoal : UserControl
    {
        private List<TrackedItem> trackedItems;
        private List<Biometric> biometrics;
        private List<GoalExpectation> goalExpectations;

        public UserControlAddGoal()
        {
            InitializeComponent();
            Loaded += UserControlAddGoal_Loaded;
            ReloadIntakeGoalForm();
            InitializeTextBoxVerification();
            RefreshBiometricGoalForm();
        }

        private void UserControlAddGoal_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        /// <summary>
        /// Reloads the intake goal form. (vdraganic21)
        /// </summary>
        private void ReloadIntakeGoalForm()
        {
            RefreshIntakeGoalForm();
        }

        /// <summary>
        /// Refreshes the intake goal form by loading tracked items, goal expectations,
        /// and resetting the date picker and amount text box. (vdraganic21)
        /// </summary>
        private void RefreshIntakeGoalForm()
        {
            LoadTrackedItems();
            ReloadTrackedItemsCombobox();
            LoadGoalExpectations();
            ReloadGoalExpectationsCombobox();
            ReloadDatePicker();
            ReloadAmountTextBox();
        }

        /// <summary>
        /// Initializes the TextBox verification for the amount TextBox, allowing only
        /// valid double input with up to one decimal place. (vdraganic21)
        /// </summary>
        private void InitializeTextBoxVerification()
        {
            txtIntakeAmount.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtIntakeAmount.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtBiometricCurrentAmount.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtBiometricCurrentAmount.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtBiometricEndAmount.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtBiometricEndAmount.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
        }


        /// <summary>
        /// Reloads the goal expectations combobox with the loaded goal expectations. (vdraganic21)
        /// </summary>
        private void ReloadGoalExpectationsCombobox()
        {
            cbGoalExpectation.ItemsSource = goalExpectations;
            cbGoalExpectation.SelectedIndex = 0;
        }

        /// <summary>
        /// Loads goal expectations. (vdraganic21)
        /// </summary>
        private void LoadGoalExpectations()
        {
            GoalExpectationService goalExpectationService = new GoalExpectationService();
            goalExpectations = goalExpectationService.GetAll();
            //TODO: Use cache
        }

        /// <summary>
        /// Reloads the tracked items combobox with the loaded tracked items. (vdraganic21)
        /// </summary>
        private void ReloadTrackedItemsCombobox()
        {
            cbTrackItems.ItemsSource = trackedItems;
            cbTrackItems.SelectedIndex = 0;
            RealoadMeasuringUnitAbbreviation();
        }

        /// <summary>
        /// Loads tracked items. (vdraganic21)
        /// </summary>
        private void LoadTrackedItems()
        {
            TrackedItemService trackedItemService = new TrackedItemService();
            trackedItems = trackedItemService.GetAll();
            //TODO: Use cache
        }

        /// <summary>
        /// Event handler for the "Add Goal" button click. (vdraganic21)
        /// </summary>
        private void btnAddGoal_Click(object sender, RoutedEventArgs e)
        {
            AddIntakeGoal();
        }

        /// <summary>
        /// Handles the logic for adding a new intake goal based on user input. (vdraganic21)
        /// </summary>
        private void AddIntakeGoal()
        {
            TrackedItem trackedItem = cbTrackItems.SelectedItem as TrackedItem;
            GoalExpectation goalExpectation = cbGoalExpectation.SelectedItem as GoalExpectation;
            var goalDate = dpIntakeGoalDate.SelectedDate;

            if (!ValidateIntakeGoalInput(trackedItem, goalExpectation, goalDate, txtIntakeAmount.Text, out decimal intakeAmount))
            {
                SetMessage("Invalid input. Please check your entries.", Brushes.Red);
                return;
            }

            User user = LoggedUserSingleton.Instance.User;

            if (user == null)
            {
                SetMessage("User is not logged in!", Brushes.Red);
                return;
            }

            IntakeGoal newIntakeGoal = CreateNewIntakeGoal(trackedItem, goalExpectation, goalDate.Value, intakeAmount, user.id);

            if (IsGoalActive(user.id, trackedItem.id))
            {
                SetMessage("A goal of that type is already active!", Brushes.Red);
                return;
            }

            TryAddIntakeGoal(newIntakeGoal);
        }

        private IntakeGoal CreateNewIntakeGoal(TrackedItem trackedItem, GoalExpectation goalExpectation, DateTime goalDate, decimal intakeAmount, int userId)
        {
            return new IntakeGoal
            {
                intakeDate = DateTime.Today,
                amount = intakeAmount,
                endDate = goalDate,
                idGoalExpectation = goalExpectation.id,
                idTrackedItem = trackedItem.id,
                idUser = userId,
            };
        }

        private bool IsGoalActive(int userId, int trackedItemId)
        {
            var intakeGoalService = new IntakeGoalService();
            var usersIntakeGoals = intakeGoalService.GetAllByUserId(userId);
            return usersIntakeGoals.Exists(ig => ig.idTrackedItem == trackedItemId && ig.endDate > DateTime.Today);
        }

        private void TryAddIntakeGoal(IntakeGoal newIntakeGoal)
        {
            var intakeGoalService = new IntakeGoalService();
            try
            {
                intakeGoalService.Add(newIntakeGoal);
                SetMessage("Intake goal added successfully!", Brushes.Green);
            }
            catch (Exception)
            {
                SetMessage("Error adding intake goal.", Brushes.Red);
            }
        }

        private bool ValidateIntakeGoalInput(TrackedItem trackedItem, GoalExpectation goalExpectation, DateTime? goalDate, string inputAmount, out decimal amount)
        {
            amount = 0;

            if (trackedItem == null || goalExpectation == null || goalDate == null || !double.TryParse(inputAmount, out double parsedAmount) || parsedAmount <= 0)
            {
                return false;
            }

            amount = (decimal)parsedAmount;

            return true;
        }


        /// <summary>
        /// Reloads the measuring unit abbreviation label based on the selected tracked item. (vdraganic21)
        /// </summary>
        private void RealoadMeasuringUnitAbbreviation()
        {
            TrackedItem trackedItem = cbTrackItems.SelectedItem as TrackedItem;
            if (trackedItem == null) return;
            MeasuringUnitService measuringUnitService = new MeasuringUnitService();

            try
            {
                String measuringUnitAbbreviation = measuringUnitService.Get(trackedItem.idMeasuringUnit).abbreviation;
                lblIntakeMeasurementUnit.Content = measuringUnitAbbreviation;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Event handler for the selection changed event of the tracked items combobox.
        /// Reloads the measuring unit abbreviation label based on the selected tracked item. (vdraganic21)
        /// </summary>
        private void cbTrackItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RealoadMeasuringUnitAbbreviation();
        }

        /// <summary>
        /// Event handler for the left mouse button down event of the refresh image.
        /// Calls the RefreshIntakeGoalForm function to reload the intake goal form. (vdraganic21)
        /// </summary>
        private void imgIntakeGoalFormRefresh_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            RefreshIntakeGoalForm();
        }

        /// <summary>
        /// Reloads the date picker by setting its selected date to one month from the current date. (vdraganic21)
        /// </summary>
        private void ReloadDatePicker()
        {
            dpIntakeGoalDate.SelectedDate = DateTime.Now.AddMonths(1);
        }

        /// <summary>
        /// Reloads the amount text box by setting its text to "0". (vdraganic21)
        /// </summary>
        private void ReloadAmountTextBox()
        {
            txtIntakeAmount.Text = "";
        }

        /// <summary>
        /// Event handler for the SelectedDateChanged event of the intake goal date DatePicker.
        /// Ensures that the selected date is not before today and provides feedback.
        /// </summary>
        /// <param name="sender">The sender object.</param>
        /// <param name="e">The SelectionChangedEventArgs.</param>
        private void dpIntakeGoalDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dpIntakeGoalDate.SelectedDate.HasValue && dpIntakeGoalDate.SelectedDate < DateTime.Today)
            {
                dpIntakeGoalDate.SelectedDate = DateTime.Today;
                SetMessage("You can only choose future dates!", Brushes.Red);
            }
            else
            {
                SetMessage("", Brushes.Black);
            }
        }

        /// <summary>
        /// Sets the message content and text color for the intake goal form.
        /// </summary>
        /// <param name="message">The message content.</param>
        /// <param name="color">The color of the message text.</param>
        private void SetMessage(string message, Brush color)
        {
            lblIntakeMessage.Content = message;
            lblIntakeMessage.Foreground = color;
        }

        /// <summary>
        /// Reloads the biometrics combobox with the loaded biometrics. (vdraganic21)
        /// </summary>
        private void ReloadBiometricsCombobox()
        {
            cbBiometrics.ItemsSource = biometrics;
            cbBiometrics.SelectedIndex = 0;
        }

        /// <summary>
        /// Loads biometrics. (vdraganic21)
        /// </summary>
        private void LoadBiometrics()
        {
            BiometricService biometricService = new BiometricService();
            biometrics = biometricService.GetAll();
            //TODO: Use cache
        }

        /// <summary>
        /// Refreshes the biometric goal form by loading biometrics,
        /// and resetting the date picker and amount text boxes. (vdraganic21)
        /// </summary>
        private void RefreshBiometricGoalForm()
        {
            LoadBiometrics();
            ReloadBiometricsCombobox();
            ReloadDatePickerBiometric();
            ReloadAmountTextBoxBiometric();
        }

        /// <summary>
        /// Reloads the date picker by setting its selected date to one month from the current date. (vdraganic21)
        /// </summary>
        private void ReloadDatePickerBiometric()
        {
            dpBiometricGoalDate.SelectedDate = DateTime.Now.AddMonths(1);
        }

        /// <summary>
        /// Reloads the amount text boxes by setting their texts to "". (vdraganic21)
        /// </summary>
        private void ReloadAmountTextBoxBiometric()
        {
            txtBiometricCurrentAmount.Text = "";
            txtBiometricEndAmount.Text = "";
        }

        /// <summary>
        /// Event handler for the selection changed event of the biometrics combobox.
        /// Reloads the measuring unit abbreviation label based on the selected biometric. (vdraganic21)
        /// </summary>
        private void cbBiometrics_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RealoadBiometricMeasurementUnitAbbreviation();
            UpdateBiometricsLabels();
        }

        /// <summary>
        /// Updates the content of the biometric labels based on the selected item in the ComboBox. (vdraganic21)
        /// </summary>
        private void UpdateBiometricsLabels()
        {
            Biometric selectedBiometric = cbBiometrics.SelectedItem as Biometric;
            if (selectedBiometric != null)
            {
                lblBiometricsName.Content = selectedBiometric.name.ToLower();
                lblBiometricsName2.Content = selectedBiometric.name.ToLower();
            }
            else
            {
                lblBiometricsName.Content = "";
                lblBiometricsName2.Content = "";
            }
        }

        /// <summary>
        /// Reloads the measuring unit abbreviation label based on the selected biometric. (vdraganic21)
        /// </summary>
        private void RealoadBiometricMeasurementUnitAbbreviation()
        {
            Biometric trackedBiometric = cbBiometrics.SelectedItem as Biometric;
            if (trackedBiometric == null) return;
            MeasuringUnitService measuringUnitService = new MeasuringUnitService();

            String measuringUnitAbbreviation = measuringUnitService.Get(trackedBiometric.idMeasuringUnit).abbreviation;

            lblBiometricMeasurementUnit.Content = measuringUnitAbbreviation;
            lblBiometricMeasurementUnit2.Content = measuringUnitAbbreviation;
        }

        /// <summary>
        /// Event handler for the left mouse button down event of the refresh image.
        /// Calls the RefreshBiometricGoalForm function to reload the biometric goal form. (vdraganic21)
        /// </summary>
        private void imgBiometricGoalFormRefresh_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            RefreshBiometricGoalForm();
        }

        private void dpBiometricGoalDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dpBiometricGoalDate.SelectedDate.HasValue && dpBiometricGoalDate.SelectedDate < DateTime.Today)
            {
                dpBiometricGoalDate.SelectedDate = DateTime.Today.AddDays(2);
                SetBiometricMessage("You can only choose future dates!", Brushes.Red);
            }
            else
            {
                SetBiometricMessage("", Brushes.Black);
            }
        }

        /// <summary>
        /// Event handler for the "Add Biometric Goal" button click. (vdraganic21)
        /// </summary>
        private void btnAddBiometricGoal_Click(object sender, RoutedEventArgs e)
        {
            AddBiometricGoal();
        }

        /// <summary>
        /// Handles the logic for adding a new biometric goal based on user input. (vdraganic21)
        /// </summary>
        private void AddBiometricGoal()
        {
            Biometric biometric = cbBiometrics.SelectedItem as Biometric;
            var startDate = DateTime.Today;
            var endDate = dpBiometricGoalDate.SelectedDate;

            if (!ValidateBiometricGoalInput(biometric, startDate, endDate, txtBiometricCurrentAmount.Text, txtBiometricEndAmount.Text, out double currentAmount, out double endAmount))
            {
                return;
            }

            User user = LoggedUserSingleton.Instance.User;

            if (biometric == null || user == null)
            {
                SetBiometricMessage("Wrong inputs!", Brushes.Red);
                return;
            }

            GoalExpectation goalExpectation = DetermineGoalExpectation(currentAmount, endAmount);

            BiometricsGoal newBiometricGoal = CreateNewBiometricGoal(biometric.id, startDate, endDate.Value, endAmount, user.id, goalExpectation.id);

            if (IsBiometricGoalActive(user.id, biometric.id))
            {
                SetBiometricMessage("A goal for that biometric is already active!", Brushes.Red);
                return;
            }

            TryAddBiometricGoal(newBiometricGoal, currentAmount, biometric);
        }

        private bool ValidateBiometricGoalInput(Biometric biometric, DateTime startDate, DateTime? endDate, string currentAmountText, string endAmountText, out double currentAmount, out double endAmount)
        {
            currentAmount = 0;
            endAmount = 0;

            if (txtBiometricCurrentAmount.Text == "" || txtBiometricEndAmount.Text == "")
            {
                SetBiometricMessage("Please provide both current and target amounts.", Brushes.Red);
                return false;
            }

            if (biometric == null || endDate == null || !double.TryParse(currentAmountText, out currentAmount) || !double.TryParse(endAmountText, out endAmount) || currentAmount < 0 || endAmount < 0)
            {
                SetBiometricMessage("Invalid input for amounts. Please enter non-negative numeric values.", Brushes.Red);
                return false;
            }

            if (startDate >= endDate)
            {
                SetBiometricMessage("End date must be after the current date.", Brushes.Red);
                return false;
            }

            return true;
        }

        private BiometricsGoal CreateNewBiometricGoal(int biometricId, DateTime startDate, DateTime endDate, double endAmount, int userId, int goalExpectationId)
        {
            return new BiometricsGoal
            {
                startingnDate = startDate,
                completionDate = endDate,
                endAmount = (int)endAmount,
                idBiometrics = biometricId,
                idUser = userId,
                idGoal = goalExpectationId
            };
        }

        private bool IsBiometricGoalActive(int userId, int biometricId)
        {
            var biometricGoalService = new BiometricsGoalService();
            var usersBiometricGoals = biometricGoalService.GetAllByUserId(userId);
            return usersBiometricGoals.Any(bg => bg.idBiometrics == biometricId && bg.completionDate > DateTime.Today);
        }

        private GoalExpectation DetermineGoalExpectation(double currentAmount, double endAmount)
        {
            var goalExpectationService = new GoalExpectationService();

            if (currentAmount > endAmount) return goalExpectationService.GetAll().FirstOrDefault(ge => ge.name == "less than");
            if (currentAmount == endAmount) return goalExpectationService.GetAll().FirstOrDefault(ge => ge.name == "maintain");
            return goalExpectationService.GetAll().FirstOrDefault(ge => ge.name == "more than");
        }

        private void TryAddBiometricGoal(BiometricsGoal newBiometricGoal, double currentAmount, Biometric biometric)
        {
            var biometricsLogService = new BiometricsLogsService();
            var biometricGoalService = new BiometricsGoalService();
            try
            {
                biometricsLogService.LogAmount(currentAmount, biometric);
                biometricGoalService.Add(newBiometricGoal);
                SetBiometricMessage("Biometric goal added successfully!", Brushes.Green);
            }
            catch (Exception)
            {
                SetBiometricMessage("Error adding biometric goal. Try again.", Brushes.Red);
            }
        }

        /// <summary>
        /// Sets the message content and text color for the biometric goal form. 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="color"></param>
        private void SetBiometricMessage(string message, Brush color)
        {
            lblBiometricMessage.Content = message;
            lblBiometricMessage.Foreground = color;
        }

        private void UserControlAddGoals_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                OpenPdfFile("MacrosManagerGoals.pdf");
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
            }
            catch (System.IO.FileNotFoundException ex)
            {
                MessageBox.Show($"PDF file not found.   {ex.Message} ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
