using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using System.CodeDom;
using System.Threading;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class TodayReportLogStepDefinitions
    {

        private WindowsDriver<WindowsElement> driver;
        private readonly LoginStepDefinitions loginStepDefinitions;

        public TodayReportLogStepDefinitions(LoginStepDefinitions loginStepDefinitions)
        {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        private void Login()
        {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }


        private string biometricsNumber = "100";
        private string amountNumber;

        [Given(@"the user pressed the Today button")]
        public void GivenTheUserPressedTheTodayButton()
        {
            Login();

            driver = GuiDriver.GetDriver();

            var txtLogBiometrics = driver.FindElementByAccessibilityId("txtBiometricsAmount");

            txtLogBiometrics.SendKeys(biometricsNumber);

            var txtLogAmount = driver.FindElementByAccessibilityId("txtTrackedItemAmount");

            txtLogAmount.SendKeys(biometricsNumber);

            var txtAmount = driver.FindElementByAccessibilityId("txtAmount");

            amountNumber = txtAmount.Text;
        }

        [When(@"the user pressed the Log button")]
        public void WhenTheUserPressedTheLogButton()
        {
            driver = GuiDriver.GetDriver();

            var btnLogBiometrics = driver.FindElementByAccessibilityId("btnAddBiometricsLog");

            btnLogBiometrics.Click();

            var btnLogAmount = driver.FindElementByAccessibilityId("btnAddLog");

            btnLogAmount.Click();
        }

        [Then(@"the logs update")]
        public void ThenTheLogsUpdate()
        {
            driver = GuiDriver.GetDriver();

            var txtBiometrics = driver.FindElementByAccessibilityId("txtBiometrics");

            var txtAmount = driver.FindElementByAccessibilityId("txtAmount");


            double amountDoubleNumber = double.Parse(amountNumber);
            int amountIntegerNumber = (int)amountDoubleNumber;
            var biometricsIntegerNumber = int.Parse(biometricsNumber);

            Assert.IsTrue(txtAmount.Text == (amountIntegerNumber + biometricsIntegerNumber).ToString() + ".000");
            Assert.IsTrue(txtBiometrics.Text == (biometricsNumber + ".0000"));
        }
    }
}
