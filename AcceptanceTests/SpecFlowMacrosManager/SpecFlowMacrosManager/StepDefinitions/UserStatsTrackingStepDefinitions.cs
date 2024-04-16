using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class UserStatsTrackingStepDefinitions
    {
        [Given(@"the user has no active ""([^""]*)"" intake goal")]
        public void GivenTheUserHasNoActiveIntakeGoal(string water)
        {
            throw new PendingStepException();
        }

        [When(@"the user sets a new intake goal with the data ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)""")]
        public void WhenTheUserSetsANewIntakeGoalWithTheData(string water, string maintain, string p2, string p3)
        {
            throw new PendingStepException();
        }

        [When(@"the user navigates to the ""([^""]*)"" page")]
        public void WhenTheUserNavigatesToThePage(string goals)
        {
            throw new PendingStepException();
        }

        [Then(@"the user should be shown an empty graph")]
        public void ThenTheUserShouldBeShownAnEmptyGraph()
        {
            throw new PendingStepException();
        }

        [Then(@"the user should be shown an analysis of their goal")]
        public void ThenTheUserShouldBeShownAnAnalysisOfTheirGoal()
        {
            throw new PendingStepException();
        }

        [Given(@"the user has no active ""([^""]*)"" intake goal")]
        public void aGivenTheUserHasNoActiveIntakeGoal(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user sets a new biometric goal with the data ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)""")]
        public void WhenTheUserSetsANewBiometricGoalWithTheData(string p0, string p1, string p2, string p3)
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the ""([^""]*)"" button under the ""([^""]*)"" biometric goal")]
        public void WhenTheUserPressesTheButtonUnderTheBiometricGoal(string details, string p1)
        {
            throw new PendingStepException();
        }

        [Given(@"the user has an active ""([^""]*)"" intake goal")]
        public void GivenTheUserHasAnActiveIntakeGoal(string water)
        {
            throw new PendingStepException();
        }

        [When(@"the user logs an intake of ""([^""]*)"" of water")]
        public void WhenTheUserLogsAnIntakeOfOfWater(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"the user should be shown a graph with the newest log of ""([^""]*)""")]
        public void ThenTheUserShouldBeShownAGraphWithTheNewestLogOf(string p0)
        {
            throw new PendingStepException();
        }

        [Given(@"the user has an active ""([^""]*)"" biometric goal")]
        public void GivenTheUserHasAnActiveBiometricGoal(string p0)
        {
            throw new PendingStepException();
        }

        [When(@"the user logs a new bench press record of ""([^""]*)"" of water")]
        public void WhenTheUserLogsANewBenchPressRecordOfOfWater(string p0)
        {
            throw new PendingStepException();
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
