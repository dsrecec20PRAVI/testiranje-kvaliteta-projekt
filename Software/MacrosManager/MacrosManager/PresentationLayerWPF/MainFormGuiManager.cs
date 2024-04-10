using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PresentationLayerWPF
{
    /// <summary>
    /// Manages the main form UI. (vdraganic21)
    /// </summary>
    public static class MainFormGuiManager
    {
        private static MainForm mainForm;

        /// <summary>
        /// Sets the content of the main form with the specified user control. (vdraganic21)
        /// </summary>
        /// <param name="newUserControl">The user control to set as the main form's content.</param>
        public static void SetMainFormContent(UserControl newUserControl)
        {
            if (newUserControl == null || mainForm == null) return;
            mainForm.ContentControlMainForm.Content = newUserControl;
        }

        /// <summary>
        /// Sets the main form instance. (vdraganic21)
        /// </summary>
        /// <param name="form">The main form instance to set.</param>
        public static void SetMainForm(MainForm form)
        {
            mainForm = form;
        }
    }
}
