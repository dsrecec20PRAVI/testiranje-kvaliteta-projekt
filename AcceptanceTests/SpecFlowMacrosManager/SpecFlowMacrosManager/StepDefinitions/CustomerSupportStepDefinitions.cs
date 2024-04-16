using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class CustomerSupportStepDefinitions
    {
        [Given(@"the user has launched the app")]
        public void GivenTheUserHasLaunchedTheApp()
        {
            var loginStepDefinitions = new LoginStepDefinitions();
            loginStepDefinitions.WhenTheUserLaunchesTheApplication();
            loginStepDefinitions.ThenTheUserShouldSeeTheLogInForm();
        }

        [Given(@"the user pressed the ""([^""]*)"" button on the tab menu")]
        public void GivenTheUserPressedTheButtonOnTheTabMenu(string profile)
        {
            var driver = GuiDriver.GetDriver();

            string xpath = $"//*[contains(@stackPanelProfile, '{profile}')]";

            var btnProfile = driver.FindElementByXPath(xpath);

            btnProfile.Click();
        }

        [Given(@"the user pressed the second icon at the top bar of the ""([^""]*)"" tab")]
        public void GivenTheUserPressedTheSecondIconAtTheTopBarOfTheTab(string profile)
        {
            var driver = GuiDriver.GetDriver();

            string imageSource = "pack://application:,,,/PresentationLayerWPF;component/Resources/icon_customer_support.png";

            string xpath = $"//Image[@Source='{imageSource}']";

            var btnCustomerSupport = driver.FindElementByXPath(xpath);

            btnCustomerSupport.Click();
        }

        [When(@"the user presses an email of ""([^""]*)"" type")]
        public void WhenTheUserPressesAnEmailOfType(string p0)
        {
            var driver = GuiDriver.GetDriver();

            string email = "dblazevic21@student.foi.hr";

            string xpath = $"//TextBlock[descendant::Hyperlink[text()='{email}']]";

            var emailPress = driver.FindElementByXPath(xpath);

            emailPress.Click();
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
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
