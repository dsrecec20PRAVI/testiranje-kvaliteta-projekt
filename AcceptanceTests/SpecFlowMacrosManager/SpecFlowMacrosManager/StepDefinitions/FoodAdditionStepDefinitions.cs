using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using SpecFlowMacrosManager.Support;
using System;
using System.Diagnostics;
using System.Linq;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class FoodAdditionStepDefinitions
    {
        private WindowsDriver<WindowsElement> driver;
        private readonly LoginStepDefinitions loginStepDefinitions;
        private string randomFoodName;

        public FoodAdditionStepDefinitions(LoginStepDefinitions loginStepDefinitions) {
            this.loginStepDefinitions = loginStepDefinitions;
        }
        private void CloseApp() {
            Process[] processes = Process.GetProcessesByName("PresentationLayerWPF");
            foreach (Process process in processes) {
                process.Kill();
            }
        }
        static string GenerateRandomString(int length) {            
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            Random random = new Random();

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        [Given(@"the user has logged in")]
        public void GivenTheUserHasLoggedIn() {
            
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();

            /*driver = GuiDriver.GetOrCreateDriver();
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassowrd");

            txtEmail.SendKeys("ghorvat@gmail.com");
            txtPassword.SendKeys("test1234");

            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();*/
        }

        [Given(@"the user has navigated to the Food section")]
        public void GivenTheUserHasNavigatedToTheFoodSection()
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

        [When(@"the user adds new food with all details")]
        public void WhenTheUserAddsNewFoodWithAllDetails()
        {
            driver = GuiDriver.GetOrCreateDriver();
            
            var btnAddNewFood = driver.FindElementByAccessibilityId("btnAddNewFood");
            btnAddNewFood.Click();

            var btnAddTrackedItem = driver.FindElementByAccessibilityId("btnAddTrackedItem");
            btnAddTrackedItem.Click();

            var txtTrackedItemAmount = driver.FindElementByAccessibilityId("txtTrackedItemAmount");
            txtTrackedItemAmount.SendKeys("10");

            var txtFoodName = driver.FindElementByAccessibilityId("txtFoodName");
            randomFoodName = GenerateRandomString(10);
            txtFoodName.SendKeys(randomFoodName);

            var btnAddFood = driver.FindElementByAccessibilityId("btnAddFood");
            btnAddFood.Click();
        }

        [Then(@"the '([^']*)' page is opened")]
        public void ThenThePageIsOpened(string food)
        {
            driver = GuiDriver.GetOrCreateDriver();

            var stackPanelProfile = driver.FindElementByAccessibilityId("imgFood");

            stackPanelProfile.Click();

            System.Threading.Thread.Sleep(2000);

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            Assert.IsTrue(dgFood.Displayed, "The 'Food' page is not opened.");
        }

        [Then(@"the newly added food is displayed in the food list\.")]
        public void ThenTheNewlyAddedFoodIsDisplayedInTheFoodList_()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            bool isFoodDisplayed = false;
            foreach (var cell in dgFood.FindElementsByClassName("DataGridCell")) {
                if (cell.Text == randomFoodName)
                {
                    isFoodDisplayed = true;
                    break;
                }
            }

            Assert.IsTrue(isFoodDisplayed, "The newly added food is not displayed in the food list.");
        }

        [When(@"the user attempts to add new food without providing any details")]
        public void WhenTheUserAttemptsToAddNewFoodWithoutProvidingAnyDetails()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var btnAddNewFood = driver.FindElementByAccessibilityId("btnAddNewFood");
            btnAddNewFood.Click();

            var btnAddFood = driver.FindElementByAccessibilityId("btnAddFood");
            btnAddFood.Click();
        }

        [Then(@"the newly added food is not displayed in the food list\.")]
        public void ThenTheNewlyAddedFoodIsNotDisplayedInTheFoodList_()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var dgFood = driver.FindElementByAccessibilityId("dgFood");

            bool isFoodDisplayed = false;
            foreach (var cell in dgFood.FindElementsByClassName("DataGridCell")) {
                if (cell.Text == randomFoodName) {
                    isFoodDisplayed = true;
                    break;
                }
            }

            Assert.IsTrue(!isFoodDisplayed, "The newly added food is not displayed in the food list.");
        }

        [When(@"the user attempts to add new food without selecting any items from the dropdown menu")]
        public void WhenTheUserAttemptsToAddNewFoodWithoutSelectingAnyItemsFromTheDropdownMenu()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var btnAddNewFood = driver.FindElementByAccessibilityId("btnAddNewFood");
            btnAddNewFood.Click();

            var txtFoodName = driver.FindElementByAccessibilityId("txtFoodName");
            randomFoodName = GenerateRandomString(10);
            txtFoodName.SendKeys(randomFoodName);

            var btnAddFood = driver.FindElementByAccessibilityId("btnAddFood");
            btnAddFood.Click();
        }


        [When(@"the user attempts to add new food with non-positive values for dropdown menu items")]
        public void WhenTheUserAttemptsToAddNewFoodWithNon_PositiveValuesForDropdownMenuItems()
        {
            driver = GuiDriver.GetOrCreateDriver();

            var btnAddNewFood = driver.FindElementByAccessibilityId("btnAddNewFood");
            btnAddNewFood.Click();

            var btnAddTrackedItem = driver.FindElementByAccessibilityId("btnAddTrackedItem");
            btnAddTrackedItem.Click();

            var txtTrackedItemAmount = driver.FindElementByAccessibilityId("txtTrackedItemAmount");
            txtTrackedItemAmount.SendKeys("-10");

            var txtFoodName = driver.FindElementByAccessibilityId("txtFoodName");
            randomFoodName = GenerateRandomString(10);
            txtFoodName.SendKeys(randomFoodName);

            var btnAddFood = driver.FindElementByAccessibilityId("btnAddFood");
            btnAddFood.Click();
        }
    }
}
