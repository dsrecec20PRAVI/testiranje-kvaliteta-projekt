using OpenQA.Selenium.Appium.Windows;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class FoodAdditionStepDefinitions
    {
        private WindowsDriver<WindowsElement> driver;
        private readonly LoginStepDefinitions loginStepDefinitions;

        public FoodAdditionStepDefinitions(LoginStepDefinitions loginStepDefinitions) {
            this.loginStepDefinitions = loginStepDefinitions;
        }

        [Given(@"the user is logged in")]
        public void GivenTheUserIsLoggedIn() {
            loginStepDefinitions.WhenILaunchTheApp();
            loginStepDefinitions.WhenILogin();
            loginStepDefinitions.ThenIShouldSeeTheMainForm();
        }

        [Given(@"the user has navigated to the Food section")]
        public void GivenTheUserHasNavigatedToTheFoodSection()
        {
            throw new PendingStepException();
        }

        [When(@"the user adds new food with all details")]
        public void WhenTheUserAddsNewFoodWithAllDetails()
        {
            throw new PendingStepException();
        }

        [Then(@"the '([^']*)' page is opened")]
        public void ThenThePageIsOpened(string food)
        {
            throw new PendingStepException();
        }

        [Then(@"the newly added food is displayed in the food list\.")]
        public void ThenTheNewlyAddedFoodIsDisplayedInTheFoodList_()
        {
            throw new PendingStepException();
        }

        [When(@"the user attempts to add new food without providing any details")]
        public void WhenTheUserAttemptsToAddNewFoodWithoutProvidingAnyDetails()
        {
            throw new PendingStepException();
        }

        [Then(@"the newly added food is not displayed in the food list\.")]
        public void ThenTheNewlyAddedFoodIsNotDisplayedInTheFoodList_()
        {
            throw new PendingStepException();
        }

        [When(@"the user attempts to add new food without selecting any items from the dropdown menu")]
        public void WhenTheUserAttemptsToAddNewFoodWithoutSelectingAnyItemsFromTheDropdownMenu()
        {
            throw new PendingStepException();
        }

        [When(@"the user attempts to add new food with only name and/or description without selecting any items from the dropdown menu")]
        public void WhenTheUserAttemptsToAddNewFoodWithOnlyNameAndOrDescriptionWithoutSelectingAnyItemsFromTheDropdownMenu()
        {
            throw new PendingStepException();
        }

        [When(@"the user attempts to add new food with non-positive values for dropdown menu items")]
        public void WhenTheUserAttemptsToAddNewFoodWithNon_PositiveValuesForDropdownMenuItems()
        {
            throw new PendingStepException();
        }
    }
}
