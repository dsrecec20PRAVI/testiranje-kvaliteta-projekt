using SpecFlowMacrosManager.Support;
using System;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class DocumentGeneratingStepDefinitions
    {
        [Given(@"the user is logged in")]
        public void GivenTheUserIsLoggedIn()
        {
            throw new PendingStepException();
        }

        [Given(@"the user has a data set of ""([^""]*)"" intake logs")]
        public void GivenTheUserHasADataSetOfIntakeLogs(string water)
        {
            throw new PendingStepException();
        }

        [Given(@"the user has a data set of ""([^""]*)"" biometric logs")]
        public void GivenTheUserHasADataSetOfBiometricLogs(string p0)
        {
            throw new PendingStepException();
        }

        [Given(@"the user is currently at the ""([^""]*)"" page")]
        public void GivenTheUserIsCurrentlyAtThePage(string goals)
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the ""([^""]*)"" button under the ""([^""]*)"" intake goal")]
        public void WhenTheUserPressesTheButtonUnderTheIntakeGoal(string details, string water)
        {
            throw new PendingStepException();
        }

        [When(@"the user then presses the ""([^""]*)"" button")]
        public void WhenTheUserThenPressesTheButton(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"a success message shall appear with the export path to the \.csv document")]
        public void ThenASuccessMessageShallAppearWithTheExportPathToThe_CsvDocument()
        {
            throw new PendingStepException();
        }

        [Then(@"a \.csv document should be generated at the given path")]
        public void ThenA_CsvDocumentShouldBeGeneratedAtTheGivenPath()
        {
            throw new PendingStepException();
        }

        [Then(@"the \.csv document should have the right data of the logs data set")]
        public void ThenThe_CsvDocumentShouldHaveTheRightDataOfTheLogsDataSet()
        {
            throw new PendingStepException();
        }

        [When(@"the user presses the ""([^""]*)"" button under the ""([^""]*)"" intake goal")]
        public void WhenTheUserPressesTheButtonUnderTheIntakeGoalp1(string details, string p1)
        {
            throw new PendingStepException();
        }
        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
