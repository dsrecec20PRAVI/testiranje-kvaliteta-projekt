using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class FoodAdditionFavoritesStepDefinitions
    {
        [Given(@"the user is logged in or registered")]
        public void GivenTheUserIsLoggedInOrRegistered()
        {
            throw new PendingStepException();
        }

        [Given(@"the user pressed the ""([^""]*)"" button on the tab menu")]
        public void GivenTheUserPressedTheButtonOnTheTabMenu(string food)
        {
            throw new PendingStepException();
        }

        [When(@"the user has selected a food item from the table")]
        public void WhenTheUserHasSelectedAFoodItemFromTheTable()
        {
            throw new PendingStepException();
        }

        [When(@"the user has pressed the ""([^""]*)"" button")]
        public void WhenTheUserHasPressedTheAddButton(string add)
        {
            throw new PendingStepException();
        }

        [Then(@"the food item is added to the favorites in the database")]
        public void ThenTheFoodItemIsAddedToTheFavoritesInTheDatabase()
        {
            throw new PendingStepException();
        }

        [Then(@"the button ""([^""]*)"" turns into ""([^""]*)""")]
        public void ThenTheButtonTurnsInto(string add, string remove)
        {
            throw new PendingStepException();
        }

        [When(@"the user has added food items to their favorites")]
        public void WhenTheUserHasAddedFoodItemsToTheirFavorites()
        {
            throw new PendingStepException();
        }

        [When(@"the user has pressed the ""([^""]*)"" button")]
        public void WhenTheUserHasPressedTheFavoritesButton(string favorites)
        {
            throw new PendingStepException();
        }

        [Then(@"the app filters the table by the favorites added")]
        public void ThenTheAppFiltersTheTableByTheFavoritesAdded()
        {
            throw new PendingStepException();
        }

        [Then(@"the user has the option to press ""([^""]*)"" button")]
        public void ThenTheUserHasTheOptionToPressButton(string clear)
        {
            throw new PendingStepException();
        }

        [Then(@"the food item is removed from the favorites in the database")]
        public void ThenTheFoodItemIsRemovedFromTheFavoritesInTheDatabase()
        {
            throw new PendingStepException();
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
