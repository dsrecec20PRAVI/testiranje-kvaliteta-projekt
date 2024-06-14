using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Repositories;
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
            var biometricService = new BiometricService(new BiometricRepository());

            Biometric biometric = dataGridBiometrics.SelectedItem as Biometric;

            biometricService.Delete(biometric.id);

            LoadBiometrics();
        }

        private void btnAddBiometric_Click(object sender, RoutedEventArgs e)
        {
            var biometricService = new BiometricService(new BiometricRepository());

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
            var biometricService = new BiometricService(new BiometricRepository());
            var biometrics = biometricService.GetAll();
            dataGridBiometrics.ItemsSource = biometrics;

            var measuringUnitService = new MeasuringUnitService();
            var measuringUnits = measuringUnitService.GetAll();
            cmbBiometricMeasuringUnit.ItemsSource = measuringUnits;
            cmbBiometricMeasuringUnit.SelectedIndex = 0;
        }
    }
}
