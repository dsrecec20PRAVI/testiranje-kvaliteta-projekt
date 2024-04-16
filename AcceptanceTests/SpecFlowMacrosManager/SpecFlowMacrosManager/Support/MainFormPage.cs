using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SpecFlowMacrosManager.PageObjects
{
    public class MainFormPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public MainFormPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void ClickProfileButton()
        {
            string xpath = "//StackPanel[@x:Name='stackPanelProfile']";
            IWebElement btnProfile = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath(xpath)));
            btnProfile.Click();
        }

        public void ClickCustomerSupportIcon()
        {
            string imageSource = "pack://application:,,,/PresentationLayerWPF;component/Resources/icon_customer_support.png";
            string xpath = $"//Image[@Source='{imageSource}']";
            IWebElement btnCustomerSupport = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath(xpath)));
            btnCustomerSupport.Click();
        }
    }
}
