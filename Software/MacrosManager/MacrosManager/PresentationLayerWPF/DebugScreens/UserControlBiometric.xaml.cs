using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayerWPF.DebugScreens
{
    /// <summary>
    /// Interaction logic for UserControlBiometric.xaml
    /// </summary>
    public partial class UserControlBiometric : UserControl
    {
        public UserControlBiometric()
        {
            InitializeComponent();
            LoadBiometrics();
        }

        private void btnDeleteBiometric_Click(object sender, RoutedEventArgs e)
        {
            var biometricService = new BiometricService();

            Biometric biometric = dataGridBiometrics.SelectedItem as Biometric;

            biometricService.Delete(biometric.id);

            LoadBiometrics();
        }

        private void btnAddBiometric_Click(object sender, RoutedEventArgs e)
        {
            var biometricService = new BiometricService();

            Biometric biometric = new Biometric
            {
                name = txtBiometricName.Text,
                idMeasuringUnit = (cmbBiometricMeasuringUnit.SelectedItem as MeasuringUnit)?.id ?? 0,
                color = txtColor.Text
            };

           

            try
            {
                biometricService.Add(biometric);
            }
            catch (BiometricServiceException ex)
            {

                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            LoadBiometrics();
        }

        private void LoadBiometrics()
        {
            var biometricService = new BiometricService();
            var biometrics = biometricService.GetAll();
            dataGridBiometrics.ItemsSource = biometrics;

            var measuringUnitService = new MeasuringUnitService();
            var measuringUnits = measuringUnitService.GetAll();
            cmbBiometricMeasuringUnit.ItemsSource = measuringUnits;
            cmbBiometricMeasuringUnit.SelectedIndex = 0;
        }
    }
}
