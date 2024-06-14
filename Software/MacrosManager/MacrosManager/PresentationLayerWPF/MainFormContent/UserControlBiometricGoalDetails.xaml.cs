using BusinessLayer;
using BusinessLayer.CsvConverters;
using BusinessLayer.FileManagers;
using BusinessLayer.GoalAnalysisHelpers;
using BusinessLayer.Services;
using DataLayer;
using PresentationLayerWPF.GraphingHelpers;
using ScottPlot;
using ScottPlot.AxisPanels;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlBiometricGoalDetails.xaml
    /// </summary>
    public partial class UserControlBiometricGoalDetails : UserControl
    {
        private BiometricsGoal biometricsGoal;
        private List<GoalGraphItem> biometricGoalDataSet;
        private List<BiometricsLog> biometricLogs;
        private DateTime graphStartDate;
        private DateTime graphEndDate;

        public UserControlBiometricGoalDetails(BiometricsGoal biometricsGoal)
        {
            InitializeComponent();

            this.biometricsGoal = biometricsGoal;
            graphStartDate = (DateTime)biometricsGoal.startingnDate;
            graphEndDate = DateTime.Today;

            SetTitle();
            LoadBiometricRelatedLogs();
            LoadBiometricLogDataSet();
            DrawGraph();
            OutputAnalysis();
        }

        private void LoadBiometricRelatedLogs()
        {
            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            biometricLogs = biometricsLogsService.GetLogsByBiometric(biometricsGoal.Biometric);
            biometricLogs.Reverse();
        }

        private void OutputAnalysis()
        {
            BiometricGoalAnalyser biometricGoalAnalyser = new BiometricGoalAnalyser(biometricsGoal);
            tbGoalAnalysis.Text = biometricGoalAnalyser.GetAnalysis();
        }

        private void DrawGraph()
        {
            GraphDrawer graphDrawer = new GraphDrawer(plotDataGraph.Plot, biometricGoalDataSet);
            graphDrawer.DrawScatterPlot();
            plotDataGraph.Refresh();
        }

        private void SetTitle()
        {
            lblContentTitle.Content = biometricsGoal.Biometric.name + " goal details";
        }

        private void LoadBiometricLogDataSet()
        {
            biometricGoalDataSet = BiometricLogGraphItemConverter.ConvertBiometricsLogs(biometricLogs);
            biometricGoalDataSet = biometricGoalDataSet.OrderBy(bl => bl.dateTime).ToList();
        }

        private void btnSaveAsCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string csvString = CsvConverter<BiometricsLog>.Convert(biometricLogs, new[] { "Biometric", "value", "date" });
                string fileName = $"MacrosManagerBiometricLogs{DateTime.Now.ToLongDateString()}.csv";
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
