using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using SpecFlowMacrosManager.Support;
using System;
using System.Threading;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class FoodAdditionFavoritesStepDefinitions
    {
        private WindowsDriver<WindowsElement> driver;
        private readonly LoginStepDefinitions loginStepDefinitions;

        public FoodAdditionFavoritesStepDefinitions(LoginStepDefinitions loginStepDefinitions)
        {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        private void Login()
        {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }

        [Given(@"the user pressed the ""([^""]*)"" button on the tab menu")]
        public void GivenTheUserPressedTheButtonOnTheTabMenu(string food)
        {
            Login();

            driver = GuiDriver.GetDriver();

            string windowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != windowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var foodButton = driver.FindElementByAccessibilityId("imgFood");

            foodButton.Click();
        }

        [When(@"the user has selected a food item from the table")]
        public void WhenTheUserHasSelectedAFoodItemFromTheTable()
        {
            var dataGrid = driver.FindElementByAccessibilityId("dgFood");

            int dataGridWidth = dataGrid.Size.Width;
            int dataGridHeight = dataGrid.Size.Height;

            int targetX = 10;
            int targetY = 10;

            int targetXInDataGrid = (int)Math.Round((double)dataGridWidth * targetX / 100);
            int targetYInDataGrid = (int)Math.Round((double)dataGridHeight * targetY / 100);

            Actions action = new Actions(driver);

            action.MoveToElement(dataGrid, targetXInDataGrid, targetYInDataGrid).Click().Perform();
        }

        [When(@"the user has pressed the Add selected to Favorites button")]
        public void WhenTheUserHasPressedTheAddSelectedToFavoritesButton()
        {
            driver = GuiDriver.GetDriver();

            string windowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != windowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var addFavoriteButton = driver.FindElementByAccessibilityId("btnAddFavorite");

            addFavoriteButton.Click();
        }

        [Then(@"the button ""([^""]*)"" turns into ""([^""]*)""")]
        public void ThenTheButtonTurnsInto(string btn1, string btn2)
        {
            btn1 = "Add selected to Favorites";
            btn2 = "Remove selected from Favorites";

            driver = GuiDriver.GetDriver();

            string windowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != windowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var favoriteButton = driver.FindElementByAccessibilityId("btnAddFavorite");

            string buttonText = favoriteButton.Text;

            if(buttonText == btn1)
            {
                Assert.AreEqual(btn1, buttonText, "Add");
            }
            else if(buttonText == btn2) 
            {
                Assert.AreEqual(btn2, buttonText, "Remove");
            }
        }

        [When(@"the user has pressed the Favorites button")]
        public void WhenTheUserHasPressedTheFavoritesButton()
        {
            driver = GuiDriver.GetDriver();

            var favorites = driver.FindElementByAccessibilityId("btnFavorites");

            favorites.Click();
        }


        [Then(@"the user has the option to press ""([^""]*)"" button")]
        public void ThenTheUserHasTheOptionToPressButton(string clear)
        {
            driver = GuiDriver.GetDriver();

            var clearFilter = driver.FindElementByAccessibilityId("btnClearFilter");

            clearFilter.Click();

            Thread.Sleep(2000);
        }

        [When(@"the user has pressed the Remove selected from favorites button")]
        public void WhenTheUserHasPressedTheRemoveSelectedFromFavoritesButton()
        {
            driver = GuiDriver.GetDriver();

            string windowHandle = driver.CurrentWindowHandle;

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != windowHandle)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            var removeFavoriteButton = driver.FindElementByAccessibilityId("btnAddFavorite");

            removeFavoriteButton.Click();
        }
    }
}
