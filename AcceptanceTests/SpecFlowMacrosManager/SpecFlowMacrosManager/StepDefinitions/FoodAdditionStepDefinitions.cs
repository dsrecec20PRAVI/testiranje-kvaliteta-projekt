using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class FoodAdditionStepDefinitions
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

        [Given(@"the user has pressed the ""([^""]*)"" button")]
        public void GivenTheUserHasPressedTheButton(string add)
        {
            throw new PendingStepException();
        }

        [Given(@"the user has input the ""([^""]*)"" and the ""([^""]*)""")]
        public void GivenTheUserHasInputTheAndThe(string foodName, string description)
        {
            throw new PendingStepException();
        }

        [Given(@"the user has checked the ""([^""]*)"" status")]
        public void GivenTheUserHasCheckedTheStatus(string liquid)
        {
            throw new PendingStepException();
        }

        [When(@"the user pressed the ""([^""]*)"" button")]
        public void WhenTheUserPressedTheButton(string add)
        {
            throw new PendingStepException();
        }

        [Then(@"the food item has been added to the database")]
        public void ThenTheFoodItemHasBeenAddedToTheDatabase()
        {
            throw new PendingStepException();
        }

        [Then(@"the action buttons of an admin have been shown")]
        public void ThenTheActionButtonsOfAnAdminHaveBeenShown()
        {
            throw new PendingStepException();
        }

        [Given(@"the user has selected a food item")]
        public void GivenTheUserHasSelectedAFoodItem()
        {
            throw new PendingStepException();
        }

        [Then(@"the food'([^']*)'s state to either ""([^""]*)"" or ""([^""]*)""")]
        public void ThenTheFoodsStateToEitherOr(string isVerified, bool @true, bool @false)
        {
            throw new PendingStepException();
        }

        [Then(@"the food item has been removed from the database")]
        public void ThenTheFoodItemHasBeenRemovedFromTheDatabase()
        {
            throw new PendingStepException();
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
