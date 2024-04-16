using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [When(@"I launched the app")]
        public void WhenILaunchedTheApp()
        {
            var driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("ghorvat@gmail.com");
            txtPassword.SendKeys("test1234");
        }

        [Then(@"Something")]
        public void ThenSomething()
        {
            var driver = GuiDriver.GetDriver();
            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }
    }
}
