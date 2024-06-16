using BusinessLayer.Calculators;
using PresentationLayerWPF.Verifiers;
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
    /// Interaction logic for UserControlMacrosCalculator.xaml
    /// </summary>
    public partial class UserControlMacrosCalculator : UserControl
    {
        internal class LifestyleComboBoxItem
        {
            public string Name { get; set; }
            public Lifestyle Lifestyle { get; set; }

            public LifestyleComboBoxItem(string name, Lifestyle lifestyle)
            {
                Name = name;
                Lifestyle = lifestyle;
            }

            public override string ToString()
            {
                return Name;
            }
        }
        public UserControlMacrosCalculator()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlGoals());
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeTextBoxVerificiation();
            InitilizeInputChangeHandlers();
            RefreshLifestyle();
        }

        private void InitilizeInputChangeHandlers()
        {
            txtWeight.TextChanged += Input_InputChanged;
            txtHeight.TextChanged += Input_InputChanged;
            txtAge.TextChanged += Input_InputChanged;
            cmbLifestyle.SelectionChanged += ComboBox_SelectionChanged;
            rbSexMale.Checked += RadioButton_Checked;
            rbSexFemale.Checked += RadioButton_Checked;
        }

        private void Input_InputChanged(object sender, TextChangedEventArgs e)
        {
            CalculateResults();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CalculateResults();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            CalculateResults();
        }

        private void RefreshLifestyle()
        {
            cmbLifestyle.Items.Clear();

            cmbLifestyle.Items.Add(new LifestyleComboBoxItem("Sedentary", Lifestyle.Sedentary));
            cmbLifestyle.Items.Add(new LifestyleComboBoxItem("Lightly Active", Lifestyle.LightlyActive));
            cmbLifestyle.Items.Add(new LifestyleComboBoxItem("Moderately Active", Lifestyle.ModeratelyActive));
            cmbLifestyle.Items.Add(new LifestyleComboBoxItem("Very Active", Lifestyle.VeryActive));
            cmbLifestyle.Items.Add(new LifestyleComboBoxItem("Extra Active", Lifestyle.ExtraActive));

            this.cmbLifestyle.SelectedIndex = 0;
        }

        private void InitializeTextBoxVerificiation()
        {
            txtWeight.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtWeight.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtHeight.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtHeight.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtAge.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtAge.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
        }

        private void CalculateResults()
        {
            txtProtein.Text = "Protein" + DateTime.Now.ToString();
        }
    }
}
