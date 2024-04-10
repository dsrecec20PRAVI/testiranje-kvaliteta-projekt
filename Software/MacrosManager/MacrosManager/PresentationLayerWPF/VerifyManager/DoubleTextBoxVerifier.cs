using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationLayerWPF.VerifyManager
{
    public class DoubleTextBoxVerifier
    {
        /// <summary>
        /// Validates if the input is a double with up to 1 decimal place. (vdraganic21)
        /// </summary>
        /// <param name="input">The input string to be validated.</param>
        /// <returns>True if the input is a valid double with up to 1 decimal place; otherwise, false.</returns>
        public static bool IsValidDoubleWithOneDecimal(string input)
        {
            // Regular expression to validate double with up to 1 decimal place
            string pattern = @"^(?:0|[1-9]\d+|)?(?:.?\d{0,1})?$";
            return Regex.IsMatch(input, pattern);
        }

        /// <summary>
        /// Handles the PreviewTextInput event to allow only valid input for a double with up to 1 decimal place. (vdraganic21)
        /// </summary>
        /// <param name="sender">The TextBox that triggered the event.</param>
        /// <param name="e">The TextCompositionEventArgs containing the input text.</param>
        public static void PreviewTextInputHandler(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            // Allow only digits, a single decimal point, and no more than one decimal place
            if (!IsValidDoubleWithOneDecimal(textBox.Text + e.Text))
            {
                e.Handled = true;  // Suppress the input
            }
        }

        /// <summary>
        /// Handles the PreviewKeyDown event to suppress invalid key presses for a TextBox. (vdraganic21)
        /// </summary>
        /// <param name="sender">The TextBox that triggered the event.</param>
        /// <param name="e">The KeyEventArgs containing information about the pressed key.</param>
        public static void PreviewKeyDownHandler(object sender, KeyEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            // Check if the pressed key is not a digit or a valid decimal separator
            if (!IsValidKeyDown(e.Key, textBox.Text))
            {
                e.Handled = true;  // Suppress the key press
            }
        }

        /// <summary>
        /// Checks if a pressed key is valid for input in a TextBox. (vdraganic21)
        /// </summary>
        /// <param name="key">The pressed Key.</param>
        /// <param name="input">The current content of the TextBox.</param>
        /// <returns>True if the key press is valid; otherwise, false.</returns>
        private static bool IsValidKeyDown(Key key, string input)
        {
            // Check if the pressed key is a digit
            if ((key >= Key.D0 && key <= Key.D9) || (key >= Key.NumPad0 && key <= Key.NumPad9))
            {
                return true;
            }

            // Get the current culture's decimal separator
            string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;

            // Check if the pressed key is a valid decimal separator
            if (key == Key.Decimal || key == Key.OemPeriod)
            {
                // Allow only one decimal separator
                return !input.Contains(decimalSeparator);
            }

            // Allow Backspace and Delete keys
            if (key == Key.Back || key == Key.Delete)
            {
                return true;
            }

            return false;
        }
    }
}
