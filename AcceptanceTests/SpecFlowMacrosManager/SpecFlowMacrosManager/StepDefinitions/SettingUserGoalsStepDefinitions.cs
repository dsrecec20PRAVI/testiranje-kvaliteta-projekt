using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class SettingUserGoalsStepDefinitions
    {
        [Given(@"the user has no set goals")]
        public void GivenTheUserHasNoSetGoals()
        {
            throw new PendingStepException();
        }

        [Given(@"the user is currently positioned at the '([^']*)' page")]
        public void GivenTheUserIsCurrentlyPositionedAtThePage(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the '([^']*)' button")]
        public void WhenTheUserPressesTheButton(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"a '([^']*)' error message should appear")]
        public void ThenAErrorMessageShouldAppear(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user enters the following data: ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)"" into the intake goal form")]
        public void WhenTheUserEntersTheFollowingDataIntoTheIntakeGoalForm(string fat, string maintain, string p2, string p3)
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the reset button")]
        public void WhenTheUserPressesTheResetButton()
        {
            throw new PendingStepException();
        }

        [Then(@"the form resets to it's initial state")]
        public void ThenTheFormResetsToItsInitialState()
        {
            throw new PendingStepException();
        }

        [When(@"the user enters the following data: ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)"" into the biometric goal form")]
        public void WhenTheUserEntersTheFollowingDataIntoTheBiometricGoalForm(string p0, string p1, string p2, string p3)
        {
            throw new PendingStepException();
        }

        [When(@"the user enters the date ""([^""]*)"" into the intake goal form")]
        public void WhenTheUserEntersTheDateIntoTheIntakeGoalForm(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"a ""([^""]*)"" error message should appear")]
        public void aThenAErrorMessageShouldAppear(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user enters the date ""([^""]*)"" into the biometric goal form")]
        public void WhenTheUserEntersTheDateIntoTheBiometricGoalForm(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user enter ""([^""]*)"" into the input boxes")]
        public void WhenTheUserEnterIntoTheInputBoxes(string asdfg)
        {
            throw new PendingStepException();
        }

        [Then(@"the input boxes shall remain empty")]
        public void ThenTheInputBoxesShallRemainEmpty()
        {
            throw new PendingStepException();
        }

        [When(@"the user enter ""([^""]*)"" into the input boxes")]
        public void aWhenTheUserEnterIntoTheInputBoxes(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"the input boxes shall contain ""([^""]*)""")]
        public void ThenTheInputBoxesShallContain(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"a ""([^""]*)"" message should appear")]
        public void ThenAMessageShouldAppear(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"on the ""([^""]*)"" page a ""([^""]*)"" goal shall appear on the intake goal list with the description ""([^""]*)""")]
        public void ThenOnThePageAGoalShallAppearOnTheIntakeGoalListWithTheDescription(string goals, string fat, string p2)
        {
            throw new PendingStepException();
        }

        [Given(@"the user already has an active ""([^""]*)"" intake goal")]
        public void GivenTheUserAlreadyHasAnActiveIntakeGoal(string fat)
        {
            throw new PendingStepException();
        }

        [When(@"the user enters the following data: ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)"" into the biometric goal form")]
        public void aWhenTheUserEntersTheFollowingDataIntoTheBiometricGoalForm(string weight, string p1, string p2, string p3)
        {
            throw new PendingStepException();
        }

        [Then(@"on the ""([^""]*)"" page a ""([^""]*)"" goal shall appear on the biometric goal list with the description ""([^""]*)""")]
        public void ThenOnThePageAGoalShallAppearOnTheBiometricGoalListWithTheDescription(string goals, string weight, string p2)
        {
            throw new PendingStepException();
        }

        [Given(@"the user already has an active ""([^""]*)"" biometric goal")]
        public void GivenTheUserAlreadyHasAnActiveBiometricGoal(string weight)
        {
            throw new PendingStepException();
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
