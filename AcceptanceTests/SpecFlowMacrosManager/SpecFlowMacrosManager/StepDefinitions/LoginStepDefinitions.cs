using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [When(@"the user launches the application")]
        public void WhenTheUserLaunchesTheApplication()
        {
            var driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("ghorvat@gmail.com");
            txtPassword.SendKeys("test1234");
        }

        [Then(@"the user should see the Log in form")]
        public void ThenTheUserShouldSeeTheLogInForm()
        {
            var driver = GuiDriver.GetDriver();
            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
