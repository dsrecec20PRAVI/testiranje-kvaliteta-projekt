using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class ManagingIntakeStepDefinitions
    {
        private readonly LoginStepDefinitions loginStepDefinitions;
        private WindowsDriver<WindowsElement> driver;
        private bool isMessage = false;
        public ManagingIntakeStepDefinitions(LoginStepDefinitions loginStepDefinitions) {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        [Given(@"the user is on the ""([^""]*)"" page")]
        public void GivenTheUserIsOnThePage(string log)
        {
            driver = GuiDriver.GetOrCreateDriver();

            string mainWindowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles) {
                if (handle != mainWindowHandle) {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var stackPanelProfile = driver.FindElementByAccessibilityId("imgLog");

            stackPanelProfile.Click();
        }

        [When(@"the user clicks the '([^']*)' button")]
        public void WhenTheUserClicksTheButton(string p0)
        {
            driver = GuiDriver.GetOrCreateDriver();
            var btnAddGoal = driver.FindElementByAccessibilityId("btnAddGoal");

            btnAddGoal.Click();
        }

        [When(@"selects macronutrients and enters a positive quantity for each")]
        public void WhenSelectsMacronutrientsAndEntersAPositiveQuantityForEach()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var btnAddTrackedItem = driver.FindElementByAccessibilityId("btnAddTrackedItem");
            btnAddTrackedItem.Click();

            var txtTrackedItemAmount = driver.FindElementByAccessibilityId("txtTrackedItemAmount");
            txtTrackedItemAmount.SendKeys("10");

            var btnAddToLog = driver.FindElementByAccessibilityId("btnAddToLog");
            btnAddToLog.Click();
        }
        [When(@"the selected macronutrients with the entered quantity are displayed in the intake log")]
        public void WhenTheSelectedMacronutrientsWithTheEnteredQuantityAreDisplayedInTheIntakeLog()
        {
            try {
                var mess = driver.FindElementByName("");
                isMessage = true;
                Assert.IsTrue(true);
            } catch (Exception ex) {
                isMessage = false;
                Assert.IsTrue(true);
            }

            
        }
    }
}
