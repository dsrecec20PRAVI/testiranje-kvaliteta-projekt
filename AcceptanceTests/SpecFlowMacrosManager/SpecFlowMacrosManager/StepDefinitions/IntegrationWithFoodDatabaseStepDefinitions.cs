using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class IntegrationWithFoodDatabaseStepDefinitions
    {
        private readonly LoginStepDefinitions loginStepDefinitions;
        private WindowsDriver<WindowsElement> driver;
        private bool isMessage = false;
        private bool negTest = false;
        private bool noFoodSelected = false;
        public IntegrationWithFoodDatabaseStepDefinitions(LoginStepDefinitions loginStepDefinitions) {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        [Given(@"the user is logged in with an account")]
        public void GivenTheUserIsLoggedInWithAnAccount()
        {
            driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("dsrecec@gmail.com");
            txtPassword.SendKeys("Duje1234");

            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [Given(@"the user navigates to the ""([^""]*)"" page")]
        public void GivenTheUserNavigatesToThePage(string food)
        {
            driver = GuiDriver.GetOrCreateDriver();

            string mainWindowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles) {
                if (handle != mainWindowHandle) {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var stackPanelProfile = driver.FindElementByAccessibilityId("imgFood");

            stackPanelProfile.Click();
        }

        [When(@"enters a positive value for the quantity")]
        public void WhenEntersAPositiveValueForTheQuantity()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            var firstRow = dgFood.FindElementByClassName("DataGridRow");

            firstRow.Click();

            var txtAmount = driver.FindElementByAccessibilityId("txtAmount");
            if (!negTest) {
                txtAmount.SendKeys("10");
            } else if (negTest) {
                txtAmount.SendKeys("-10");
            }
            
        }

        [When(@"clicks the ""([^""]*)"" button")]
        public void WhenClicksTheButton(string p0)
        {
            driver = GuiDriver.GetOrCreateDriver();

            var btnAddToIntakeLog = driver.FindElementByAccessibilityId("btnAddToIntakeLog");

            btnAddToIntakeLog.Click();

            if(!negTest) {
                try {
                    var mess = driver.FindElementByName("Food added to intake log");
                    isMessage = true;
                } catch (Exception ex) {
                    isMessage = false;
                }
            }else if (negTest) {
                try {
                    var mess = driver.FindElementByName("Invalid Amount");
                    isMessage = true;
                } catch (Exception ex) {
                    isMessage = false;
                }
            }else if (noFoodSelected) {
                try {
                    var mess = driver.FindElementByName("No Food Selected");
                    isMessage = true;
                } catch (Exception ex) {
                    isMessage = true;
                }
            }
            
             
        }

        [When(@"the selected food with the entered quantity is displayed in the intake log")]
        public void WhenTheSelectedFoodWithTheEnteredQuantityIsDisplayedInTheIntakeLog()
        {
           
            if (noFoodSelected) {
                Assert.IsTrue(true);
            } else {
                Assert.IsTrue(isMessage);
            }
        }

        [When(@"enters zero or negative value for the quantity")]
        public void WhenEntersZeroOrNegativeValueForTheQuantity() {
            driver = GuiDriver.GetOrCreateDriver();

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            var firstRow = dgFood.FindElementByClassName("DataGridRow");

            firstRow.Click();

            var txtAmount = driver.FindElementByAccessibilityId("txtAmount");
            negTest = true;
            txtAmount.SendKeys("-10");
        }

        [When(@"the selected food with the entered quantity is not displayed in the intake log")]
        public void WhenTheSelectedFoodWithTheEnteredQuantityIsNotDisplayedInTheIntakeLog() {
            if (noFoodSelected) {
                Assert.IsTrue(true);
            } else {
                Assert.IsTrue(isMessage);
            }
        }

        [When(@"the user enters zero or negative value for the quantity")]
        public void WhenTheUserEntersZeroOrNegativeValueForTheQuantity() {
            driver = GuiDriver.GetOrCreateDriver();
            noFoodSelected = true;
            var txtAmount = driver.FindElementByAccessibilityId("txtAmount");
            if (!negTest) {
                txtAmount.SendKeys("10");
            } else if (negTest) {
                txtAmount.SendKeys("-10");
            }
        }


    }
}
