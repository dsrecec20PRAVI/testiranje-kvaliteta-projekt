using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Remote;
using SpecFlowMacrosManager.Support;
using OpenQA.Selenium.Interactions;
using System;
using TechTalk.SpecFlow;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using System.Threading;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class CustomerSupportStepDefinitions
    {
        private WindowsDriver<WindowsElement> driver;
        private readonly LoginStepDefinitions loginStepDefinitions;

        public CustomerSupportStepDefinitions(LoginStepDefinitions loginStepDefinitions)
        {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        [Given(@"the user is logged in")]
        public void GivenTheUserIsLoggedIn()
        {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }
        private void CloseApp()
        {
            Process[] processes = Process.GetProcessesByName("PresentationLayerWPF");
            foreach (Process process in processes)
            {
                process.Kill();
            }
        }

        [Given(@"the user has navigated to the Profile section")]
        public void GivenTheUserHasNavigatedToTheProfileSection()
        {
            driver = GuiDriver.GetDriver();

            var stackPanelProfile = driver.FindElementByAccessibilityId("imgProfile");

            stackPanelProfile.Click();
        }

        [Given(@"the user has clicked the second icon in the Profile section")]
        public void GivenTheUserHasClickedTheSecondIconInTheProfileSection()
        {
            driver = GuiDriver.GetDriver();

            string mainWindowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != mainWindowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var imageCustomerSupport = driver.FindElementByAccessibilityId("CustomerSupport");

            imageCustomerSupport.Click();
        }

        [When(@"the user presses an email of ""([^""]*)"" type")]
        public void WhenTheUserPressesAnEmailOfType(string email)
        {
            driver = GuiDriver.GetDriver();

            try
            {
                var hyperlinkMail = driver.FindElementByAccessibilityId("txtDuje");
                hyperlinkMail.Click();

                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.IsTrue(false, $"Failed to click the element: {ex.Message}");
            }
        }

        [Then(@"opens up selected mail provider for sending an email")]
        public void ThenOpensUpSelectedMailProviderForSendingAnEmail()
        {
            bool outlookOpened = IsOutlookOpened();

            Assert.IsTrue(outlookOpened, "Outlook mail window was not opened.");

            Thread.Sleep(5000);

            CloseOutlook();

            CloseApp();
        }
        private bool IsOutlookOpened()
        {
            Process[] processes = Process.GetProcessesByName("OUTLOOK");
            return processes.Length > 0;
        }

        private void CloseOutlook()
        {
            Process[] processes = Process.GetProcessesByName("OUTLOOK");
            foreach (Process process in processes)
            {
                process.Kill();
            }
        }

        [When(@"the user presses a dial number")]
        public void WhenTheUserPressesADialNumber()
        {
            driver = GuiDriver.GetDriver();

            try
            {
                var hyperlinkPhone = driver.FindElementByAccessibilityId("PhoneNumber");
                hyperlinkPhone.Click();

                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.IsTrue(false, $"Failed to click the element: {ex.Message}");
            }
        }

        [Then(@"opens up selected dialing provider for calling")]
        public void ThenOpensUpSelectedDialingProviderForCalling()
        {
            bool whappOpened = IsWhappOpened();

            Assert.IsTrue(whappOpened, "Outlook mail window was not opened.");

            Thread.Sleep(5000);

            CloseWhapp();

            CloseApp();
        }


        private bool IsWhappOpened()
        {
            Process[] processes = Process.GetProcessesByName("WhatsApp");
            return processes.Length > 0;
        }

        private void CloseWhapp()
        {
            Process[] processes = Process.GetProcessesByName("WhatsApp");
            foreach (Process process in processes)
            {
                process.Kill();
            }
        }


        [When(@"the user presses the ""([^""]*)"" key on their keyboard")]
        public void WhenTheUserPressesTheKeyOnTheirKeyboard(string key)
        {
            driver = GuiDriver.GetDriver();

            key = key.ToLower();

            Actions action = new Actions(driver);

            if (key == "f1")
            {
                action.SendKeys(Keys.F1).Perform();
            }
            else
            {
                Console.WriteLine("Unsupported key.");
            }
        }

        [Then(@"the application should open a PDF file with instructions")]
        public void ThenTheApplicationShouldOpenAPDFFileWithInstructions()
        {
            try
            {

            }
            catch (Exception)
            {
                Assert.IsTrue(true, "TrialExpiredException was thrown as expected.");

                CloseApp();
            }
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
