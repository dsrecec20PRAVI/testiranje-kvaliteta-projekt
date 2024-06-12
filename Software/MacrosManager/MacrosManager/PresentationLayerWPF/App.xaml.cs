using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;


namespace PresentationLayerWPF
{
    public partial class App : Application
    {
        private DispatcherTimer notificationTimer;
        /// <summary>
        /// This method creates a DispatcherTimer that activates a thread that ticks down the hours.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            InitializeNotificationTimer();
            ShowLoginForm();
        }

        private static void ShowLoginForm()
        {
            Login_and_Registration_Forms.FormLogin formLogin = new Login_and_Registration_Forms.FormLogin();
            formLogin.Show();
        }

        private void InitializeNotificationTimer()
        {
            notificationTimer = new DispatcherTimer();
            notificationTimer.Interval = TimeSpan.FromSeconds(5);
            notificationTimer.Tick += NotificationTimer_Tick;
            notificationTimer.Start();
        }

        private void NotificationTimer_Tick(object sender, EventArgs e)
        {
            ShowToastNotification("Be sure to check your inputs often!");
        }
        /// <summary>
        /// This method gets the xml string and converts it to a Toastable notification, which is then shown in the bottom corner
        /// </summary>
        private void ShowToastNotification(string message)
        {
            XmlDocument toastXml = GenerateToastXml(message);
            var toast = new ToastNotification(toastXml);
            ToastNotificationManager.CreateToastNotifier("Macros Manager").Show(toast);
        }

        private static XmlDocument GenerateToastXml(string message)
        {
            var xml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <toast>
                    <visual>
                        <binding template=""ToastText01"">
                            <text id=""1"">{message}</text>
                        </binding>
                    </visual>
                </toast>";

            var toastXml = new XmlDocument();
            toastXml.LoadXml(xml);
            return toastXml;
        }
    }
}

