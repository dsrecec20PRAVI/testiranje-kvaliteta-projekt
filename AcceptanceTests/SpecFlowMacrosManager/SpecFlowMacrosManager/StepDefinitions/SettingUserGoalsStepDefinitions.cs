using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using SpecFlowMacrosManager.Support;
using System;
using System.Threading;
using TechTalk.SpecFlow;

namespace SpecFlowMacrosManager.StepDefinitions
{
    [Binding]
    public class SettingUserGoalsStepDefinitions
    {
        [Given(@"the user is logged in with a new account")]
        public void GivenTheUserIsLoggedInWithANewAccount()
        {
            var driver = GuiDriver.GetOrCreateDriver();

            var btnRegister = driver.FindElementByAccessibilityId("btnGoRegister");
            btnRegister.Click();

            GuiDriver.RefreshCurrentWindow();

            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");

            string username = "test" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string email = username + "@gmail.com";
            string password = "test1234";

            txtUsername.SendKeys(username);
            txtPassword.SendKeys(password);
            txtEmail.SendKeys(email);

            var btnNext = driver.FindElementByAccessibilityId("btnNext");
            btnNext.Click();

            GuiDriver.RefreshCurrentWindow();

            var txtName = driver.FindElementByAccessibilityId("txtName");
            var txtLastname = driver.FindElementByAccessibilityId("txtLastname");
            var txtDateofbirth = driver.FindElementByAccessibilityId("dpDateOfBirth");
            var txtHeight = driver.FindElementByAccessibilityId("txtHeight");
            var txtWeight = driver.FindElementByAccessibilityId("txtWeight");

            txtName.SendKeys("Ime");
            txtLastname.SendKeys("Prey");
            txtDateofbirth.SendKeys("10/10/2000");
            txtHeight.SendKeys("175");
            txtWeight.SendKeys("80");

            btnRegister = driver.FindElementByAccessibilityId("btnRegister");
            btnRegister.Click();
        }

        [Given(@"the user is navigated to the Add goal page")]
        public void GivenTheUserIsNavigatedToTheAddGoalPage()
        {
            var driver = GuiDriver.GetDriver();

            GuiDriver.RefreshCurrentWindow();

            var btnGoals = driver.FindElementByAccessibilityId("imgStats");
            btnGoals.Click();

            var btnAddGoal = driver.FindElementByAccessibilityId("btnAddGoal");
            btnAddGoal.Click();
        }

        [When(@"the user presses the Add intake goal button")]
        public void WhenTheUserPressesTheAddIntakeGoalButton()
        {
            var driver = GuiDriver.GetDriver();

            var btnAddIntakeGoal = driver.FindElementByAccessibilityId("btnAddIntakeGoal");
            btnAddIntakeGoal.Click();
        }

        [Then(@"a Invalid input\. Please check your entries error message should appear")]
        public void ThenAInvalidInput_PleaseCheckYourEntriesErrorMessageShouldAppear()
        {
            var driver = GuiDriver.GetDriver();

            var lblIntakeMessage = driver.FindElementByAccessibilityId("lblIntakeMessage");

            bool isRightErrorMessage = lblIntakeMessage.Text == "Invalid input. Please check your entries.";

            Assert.IsTrue(isRightErrorMessage);
        }

        [When(@"the user presses the Add biometric goal button")]
        public void WhenTheUserPressesTheAddBiometricGoalButton()
        {
            var driver = GuiDriver.GetDriver();

            var btnAddBiometricGoal = driver.FindElementByAccessibilityId("btnAddBiometricGoal");
            btnAddBiometricGoal.Click();
        }

        [Then(@"a Please provide both current and target amounts error message should appear")]
        public void ThenAPleaseProvideBothCurrentAndTargetAmountsErrorMessageShouldAppear()
        {
            var driver = GuiDriver.GetDriver();

            var lblBiometricMessage = driver.FindElementByAccessibilityId("lblBiometricMessage");

            bool isRightErrorMessage = lblBiometricMessage.Text == "Please provide both current and target amounts.";

            Assert.IsTrue(isRightErrorMessage);
        }

        [When(@"the user enters data into the intake goal form")]
        public void WhenTheUserEntersDataIntoTheIntakeGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            txtIntakeAmount.SendKeys("123");
        }

        [When(@"the user presses the reset button on the intake goal form")]
        public void WhenTheUserPressesTheResetButtonOnTheIntakeGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var imgIntakeGoalFormRefresh = driver.FindElementByAccessibilityId("imgIntakeGoalFormRefresh");

            imgIntakeGoalFormRefresh.Click();
        }

        [Then(@"the intake goal form resets to it's initial state")]
        public void ThenTheIntakeGoalFormResetsToItsInitialState()
        {
            var driver = GuiDriver.GetDriver();

            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            bool isIntakeAmountEmpty = txtIntakeAmount.Text == "";

            Assert.IsTrue(isIntakeAmountEmpty);
        }

        [When(@"the user enters data into the biometric goal form")]
        public void WhenTheUserEntersDataIntoTheBiometricGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");

            txtBiometricCurrentAmount.SendKeys("70");
            txtBiometricEndAmount.SendKeys("75");
        }

        [When(@"the user presses the reset button on the biometric goal form")]
        public void WhenTheUserPressesTheResetButtonOnTheBiometricGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var imgBiometricGoalFormRefresh = driver.FindElementByAccessibilityId("imgBiometricGoalFormRefresh");

            imgBiometricGoalFormRefresh.Click();
        }

        [Then(@"the biometric goal form resets to it's initial state")]
        public void ThenTheBiometricGoalFormResetsToItsInitialState()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");

            bool isEmpty = txtBiometricCurrentAmount.Text == "" && txtBiometricEndAmount.Text == "";

            Assert.IsTrue(isEmpty);
        }

        [When(@"the user enters a past date into the intake goal form")]
        public void WhenTheUserEntersAPastDateIntoTheIntakeGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var dpIntakeGoalDate = driver.FindElementByAccessibilityId("dpIntakeGoalDate");

            dpIntakeGoalDate.SendKeys("10/10/2022");
        }

        [Then(@"a You can only choose future dates error message should appear on the intake goal form")]
        public void ThenAYouCanOnlyChooseFutureDatesErrorMessageShouldAppearOnTheIntakeGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var lblIntakeMessage = driver.FindElementByAccessibilityId("lblIntakeMessage");

            bool isRightErrorMessage = lblIntakeMessage.Text == "Invalid input. Please check your entries.";

            Assert.IsTrue(isRightErrorMessage);
        }

        [When(@"the user enters a past date into the biometric goal form")]
        public void WhenTheUserEntersAPastDateIntoTheBiometricGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var dpBiometricGoalDate = driver.FindElementByAccessibilityId("dpBiometricGoalDate");

            dpBiometricGoalDate.SendKeys("10/10/2022");
        }


        [Then(@"a You can only choose future dates error message should appear on the biometric goal form")]
        public void ThenAYouCanOnlyChooseFutureDatesErrorMessageShouldAppearOnTheBiometricGoalForm()
        {
            var driver = GuiDriver.GetDriver();

            var lblBiometricMessage = driver.FindElementByAccessibilityId("lblBiometricMessage");

            bool isRightErrorMessage = lblBiometricMessage.Text == "Invalid input. Please check your entries.";

            Assert.IsTrue(isRightErrorMessage);
        }

        [When(@"the user enter letters into the input boxes")]
        public void WhenTheUserEnterLettersIntoTheInputBoxes()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");
            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            txtBiometricCurrentAmount.SendKeys("abcdefg");
            txtBiometricEndAmount.SendKeys("abcdefg");
            txtIntakeAmount.SendKeys("abcdefg");
        }

        [Then(@"the input boxes shall remain empty")]
        public void ThenTheInputBoxesShallRemainEmpty()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");
            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            bool isEmpty = txtBiometricCurrentAmount.Text == "" && txtBiometricEndAmount.Text == "" && txtIntakeAmount.Text == "";

            Assert.IsTrue(isEmpty);
        }

        [When(@"the user enter eight digits into the input boxes")]
        public void WhenTheUserEnterEightDigitsIntoTheInputBoxes()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");
            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            txtBiometricCurrentAmount.SendKeys("12345678");
            txtBiometricEndAmount.SendKeys("12345678");
            txtIntakeAmount.SendKeys("12345678");
        }

        [Then(@"the input boxes shall contain only seven digits")]
        public void ThenTheInputBoxesShallContainOnlySevenDigits()
        {
            var driver = GuiDriver.GetDriver();

            var txtBiometricCurrentAmount = driver.FindElementByAccessibilityId("txtBiometricCurrentAmount");
            var txtBiometricEndAmount = driver.FindElementByAccessibilityId("txtBiometricEndAmount");
            var txtIntakeAmount = driver.FindElementByAccessibilityId("txtIntakeAmount");

            bool isValid = txtBiometricCurrentAmount.Text == "1234567" && txtBiometricEndAmount.Text == "1234567" && txtIntakeAmount.Text == "1234567";

            Assert.IsTrue(isValid);
        }

        [Then(@"a Intake goal added successfully message should appear")]
        public void ThenAIntakeGoalAddedSuccessfullyMessageShouldAppear()
        {
            var driver = GuiDriver.GetDriver();

            var lblIntakeMessage = driver.FindElementByAccessibilityId("lblIntakeMessage");

            bool isRightMessage = lblIntakeMessage.Text == "Intake goal added successfully!";

            Assert.IsTrue(isRightMessage);
        }

        [Then(@"a Biometric goal added successfully message should appear")]
        public void ThenABiometricGoalAddedSuccessfullyMessageShouldAppear()
        {
            var driver = GuiDriver.GetDriver();

            var lblBiometricMessage = driver.FindElementByAccessibilityId("lblBiometricMessage");

            bool isRightMessage = lblBiometricMessage.Text == "Biometric goal added successfully!";

            Assert.IsTrue(isRightMessage);
        }


        [AfterScenario]
        public void CloseApplication()
        {
            GuiDriver.Dispose();
        }
    }
}
