using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Appium;
using System;

namespace SpecFlowMacrosManager.Support
{
    public static class GuiDriver
    {
        private static WindowsDriver<WindowsElement> driver;

        public static WindowsDriver<WindowsElement> GetOrCreateDriver()
        {
            if (driver == null)
            {
                driver = CreateDriverInstance();
            }
            return driver;
        }

        public static WindowsDriver<WindowsElement> GetDriver()
        {
            return driver;
        }

        private static WindowsDriver<WindowsElement> CreateDriverInstance()
        {
            try
            {
                var options = new AppiumOptions();
                options.AddAdditionalCapability("app", @"C:\Users\Korisnik\OneDrive\Radna površina\Faksić\TKPP\Projekt\MacrosManager\MacrosManager\MacrosManager.exe");
                driver = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723"), options);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                return driver;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create driver instance: {ex.Message}");
                return null;
            }
        }

        public static void Dispose()
        {
            if (driver != null)
            {
                foreach (var wh in driver.WindowHandles)
                {
                    driver.SwitchTo().Window(wh);
                    driver.CloseApp();
                }
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }
    }
}
