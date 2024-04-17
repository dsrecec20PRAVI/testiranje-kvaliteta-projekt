using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private WindowsDriver<WindowsElement> driver;

        [When(@"I launch the app")]
        public void WhenILaunchTheApp()
        {
            driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("ghorvat@gmail.com");
            txtPassword.SendKeys("test1234");
            //driver.Dispose();
        }

        [When(@"I login")]
        public void WhenILogin()
        {
            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [Then(@"I should see the MainForm")]
        public void ThenIShouldSeeTheMainForm()
        {
            System.Threading.Thread.Sleep(2000);

            string mainWindowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != mainWindowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            string mainFormTitle = driver.Title;
            Assert.AreEqual("MainForm", mainFormTitle, "MainForm is not opened with correct title.");
        }
    }
}
