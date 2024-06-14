using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationLayerWPF.Verifiers
{
    public static class DoubleTextBoxVerifier
    {
        /// <summary>
        /// Validates if the input is a double with up to 1 decimal place. (vdraganic21)
        /// </summary>
        /// <param name="input">The input string to be validated.</param>
        /// <returns>True if the input is a valid double with up to 1 decimal place; otherwise, false.</returns>
        public static bool IsValidDoubleWithOneDecimal(string input)
        {
            string pattern = @"^(?:0|[1-9]\d+|)?(?:.?\d{0,1})?$"; // Validates double with up to 1 decimal place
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

            if (!IsValidDoubleWithOneDecimal(textBox.Text + e.Text))
            {
                e.Handled = true;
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

            if (!IsValidKeyDown(e.Key, textBox.Text))
            {
                e.Handled = true;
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
            if (IsNumberKey(key)) return true;

            string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;
            if (IsDecimalKey(key)) return !input.Contains(decimalSeparator);

            if (IsDeleteKey(key)) return true;

            if (IsArrowKey(key)) return true;

            return false;
        }

        private static bool IsNumberKey(Key key)
        {
            return (key >= Key.D0 && key <= Key.D9 || key >= Key.NumPad0 && key <= Key.NumPad9);
        }

        private static bool IsDecimalKey(Key key)
        {
            return (key == Key.Decimal || key == Key.OemPeriod);
        }

        private static bool IsDeleteKey(Key key)
        {
            return (key == Key.Back || key == Key.Delete);
        }

        private static bool IsArrowKey(Key key)
        {
            return (key == Key.Left || key == Key.Right);
        }
    }
}