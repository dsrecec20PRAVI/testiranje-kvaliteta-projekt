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
            RefreshLifestyle();
            InitializeTextBoxVerificiation();
            InitilizeInputChangeHandlers();
            CalculateResults();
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
            double height = string.IsNullOrEmpty(txtHeight.Text) ? 0 : double.Parse(txtHeight.Text);
            double weight = string.IsNullOrEmpty(txtWeight.Text) ? 0 : double.Parse(txtWeight.Text);
            double age = string.IsNullOrEmpty(txtAge.Text) ? 0 : double.Parse(txtAge.Text);

            LifestyleComboBoxItem lifestyleCmbItem = cmbLifestyle.SelectedItem as LifestyleComboBoxItem;
            Lifestyle lifestyle = lifestyleCmbItem.Lifestyle;

            bool sex = rbSexMale.IsChecked ?? false;

            MacrosCalculator macrosCalculator = new MacrosCalculator(weight, height, age, sex, lifestyle);

            string protein = macrosCalculator.GetProtein().ToString("0.0");
            string carbs = macrosCalculator.GetCarbs().ToString("0.0");
            string fat = macrosCalculator.GetFat().ToString("0.0");
            string fiber = macrosCalculator.GetFiber().ToString("0.0");
            string tdee = macrosCalculator.GetTdee().ToString("0.0");
            string water = macrosCalculator.GetWater().ToString("0.0");

            txtProtein.Text = protein;
            txtCarbs.Text = carbs;
            txtFat.Text = fat;
            txtFiber.Text = fiber;
            txtTdee.Text = tdee;
            txtWater.Text = water;
        }
    }
}
