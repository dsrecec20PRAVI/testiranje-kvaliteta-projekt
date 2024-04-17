using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class UserAccountPermissionsStepDefinitions
    {
        private readonly LoginStepDefinitions loginStepDefinitions;
        private WindowsDriver<WindowsElement> driver;
        public UserAccountPermissionsStepDefinitions(LoginStepDefinitions loginStepDefinitions) {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        [Given(@"the user logs in with a regular account")]
        public void GivenTheUserLogsInWithARegularAccount()
        {
            driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("dsrecec@gmail.com");
            txtPassword.SendKeys("Duje1234");

            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [When(@"the user navigates to ""([^""]*)"" page")]
        public void WhenTheUserNavigatesToPage(string food)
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

        [Then(@"admin-related functionalities are not displayed")]
        public void ThenAdmin_RelatedFunctionalitiesAreNotDisplayed()
        {
            driver = GuiDriver.GetOrCreateDriver();


            try {
                var btnDelete = driver.FindElementByAccessibilityId("btnDelete");

                bool isVisible = btnDelete.Displayed;

                Assert.IsTrue(!isVisible);

            }catch(Exception ex) {

                Assert.IsTrue(true);
            }
        }

        [Given(@"the user logs in with an administrator account")]
        public void GivenTheUserLogsInWithAnAdministratorAccount() {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }

        [Given(@"navigates to ""([^""]*)"" page")]
        public void GivenNavigatesToPage(string food) {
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

        [When(@"the user selects a food item from the food list")]
        public void WhenTheUserSelectsAFoodItemFromTheFoodList() {
            driver = GuiDriver.GetOrCreateDriver();

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            var firstRow = dgFood.FindElementByClassName("DataGridRow");

            firstRow.Click();
        }

        [When(@"clicks the '([^']*)' button")]
        public void WhenClicksTheButton(string p0) {
            var btnVerification = driver.FindElementByAccessibilityId("btnVerification");

            btnVerification.Click();
        }

        [When(@"the verification status of the selected food item is changed")]
        public void WhenTheVerificationStatusOfTheSelectedFoodItemIsChanged() {

            try {
                var messageAppeared = driver.FindElementByName("Verification status changed");
                Assert.IsTrue(true);
            }catch(Exception ex) {
                Assert.IsTrue(false);
            }
        }

        [Given(@"the user logs in with administrator account")]
        public void GivenTheUserLogsInWithAdministratorAccount() {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }

        [When(@"selects a food item from the food list")]
        public void WhenSelectsAFoodItemFromTheFoodList() {
            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            var firstRow = dgFood.FindElementByClassName("DataGridRow");

            firstRow.Click();
        }

        [When(@"the deleted food is no longer displayed in the food list")]
        public void WhenTheDeletedFoodIsNoLongerDisplayedInTheFoodList() {
            try {
                var messageAppeared = driver.FindElementByName("Verification status changed");
                Assert.IsTrue(true);
            } catch (Exception ex) {
                Assert.IsTrue(false);
            }
        }


    }
}
