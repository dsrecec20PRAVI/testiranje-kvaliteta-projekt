using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Remote;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;
using OpenQA.Selenium.Support.UI;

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
            throw new PendingStepException();
        }

        [When(@"the user presses an email of ""([^""]*)"" type")]
        public void WhenTheUserPressesAnEmailOfType(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user selects a mail provider")]
        public void WhenTheUserSelectsAMailProvider()
        {
            throw new PendingStepException();
        }

        [Then(@"opens up selected mail provider for sending an email")]
        public void ThenOpensUpSelectedMailProviderForSendingAnEmail()
        {
            throw new PendingStepException();
        }

        [When(@"the user presses a dial number")]
        public void WhenTheUserPressesADialNumber()
        {
            throw new PendingStepException();
        }

        [When(@"the user selects a dialing provider")]
        public void WhenTheUserSelectsADialingProvider()
        {
            throw new PendingStepException();
        }

        [Then(@"opens up selected dialing provider for calling")]
        public void ThenOpensUpSelectedDialingProviderForCalling()
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the ""([^""]*)"" key on their keyboard")]
        public void WhenTheUserPressesTheKeyOnTheirKeyboard(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"the application should open a PDF file with instructions")]
        public void ThenTheApplicationShouldOpenAPDFFileWithInstructions()
        {
            throw new PendingStepException();
        }
    }
}
