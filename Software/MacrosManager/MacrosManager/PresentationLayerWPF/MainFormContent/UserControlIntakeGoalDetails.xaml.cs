using BusinessLayer;
using BusinessLayer.CsvConverters;
using BusinessLayer.FileManagers;
using BusinessLayer.GoalAnalysisHelpers;
using BusinessLayer.Services;
using DataLayer;
using PresentationLayerWPF.GraphingHelpers;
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

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for displaying and managing details of an IntakeGoal, including analysis and graphical representation. (vdraganic21)
    /// </summary>
    public partial class UserControlIntakeGoalDetails : UserControl
    {
        private IntakeGoal intakeGoal;
        private List<IntakeLog> intakeLogsDataSet;
        private DateTime graphStartDate;
        private DateTime graphEndDate;

        /// <summary>
        /// Initializes a new instance of the UserControlIntakeGoalDetails class with the specified IntakeGoal. (vdraganic21)
        /// </summary>
        /// <param name="intakeGoal">The IntakeGoal to display details for.</param>
        public UserControlIntakeGoalDetails(IntakeGoal intakeGoal)
        {
            InitializeComponent();

            this.intakeGoal = intakeGoal;
            graphStartDate = (DateTime)intakeGoal.intakeDate;
            graphEndDate = DateTime.Today;

            SetTitle();
            LoadIntakeLogDataSet();
            DrawGraph();
            OutputAnalysis();
        }

        /// <summary>
        /// Displays the analysis of the associated IntakeGoal using an IntakeGoalAnalyser. (vdraganic21)
        /// </summary>
        private void OutputAnalysis()
        {
            IntakeGoalAnalyser intakeGoalAnalyser = new IntakeGoalAnalyser(intakeGoal);
            tbGoalAnalysis.Text = intakeGoalAnalyser.GetAnalysis();
        }

        /// <summary>
        /// Draws a graphical representation of the IntakeGoal using a scatter plot. (vdraganic21)
        /// </summary>
        private void DrawGraph()
        {
            if (intakeLogsDataSet != null && intakeLogsDataSet.Count > 0)
            {
                var graphData = intakeLogsDataSet.Select(log => new GoalGraphItem(log.amount, log.intakeTime)).ToList();
                GraphDrawer graphDrawer = new GraphDrawer(plotIntakeGraph.Plot, graphData);
                graphDrawer.DrawScatterPlot();
                plotIntakeGraph.Refresh();
            }
        }

        /// <summary>
        /// Sets the title of the UserControl based on the associated TrackedItem's name. (vdraganic21)
        /// </summary>
        private void SetTitle()
        {
            lblContentTitle.Content = intakeGoal.TrackedItem.name + " goal details";
        }

        /// <summary>
        /// Loads the dataset of IntakeLogs associated with the TrackedItem of the IntakeGoal. (vdraganic21)
        /// </summary>
        private void LoadIntakeLogDataSet()
        {
            IntakeLogService intakeLogsService = new IntakeLogService();
            intakeLogsDataSet = intakeLogsService.GetAllByTrackedItem(intakeGoal.TrackedItem);
            intakeLogsDataSet = intakeLogsDataSet.OrderBy(il => il.intakeTime).ToList();
        }

        private void btnSaveAsCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string csvString = CsvConverter<IntakeLog>.Convert(intakeLogsDataSet, new[] { "TrackedItem", "amount", "intakeTime" });
                string fileName = $"MacrosManagerIntakeLogs{DateTime.Now.ToLongDateString()}";
                var csvManager = new CsvFileManager(new FileManager());
                csvManager.SaveFile(fileName, csvString);

                var path = csvManager.GetLastSavePath();
                MessageBox.Show("Succesfully saved at " + path);
            }
            catch (Exception)
            {
                MessageBox.Show("Error while saving.");
            }
        }
    }
}
