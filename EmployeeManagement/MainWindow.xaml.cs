using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace EmployeeManagement
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CnicTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Allow only digits
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void CnicTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                // Check if pasted text contains only digits
                if (!Regex.IsMatch(text, "^[0-9]+$"))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void CnicTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox == null) return;

            // Remove all non-digits
            string digits = Regex.Replace(textBox.Text, "[^0-9]", "");

            if (digits.Length >= 13)
            {
                // Format as 12345-1234567-1
                string formatted = $"{digits.Substring(0, 5)}-{digits.Substring(5, 7)}-{digits.Substring(12, 1)}";
                if (textBox.Text != formatted)
                {
                    int cursorPosition = textBox.CaretIndex;
                    textBox.Text = formatted;
                    textBox.CaretIndex = cursorPosition + (formatted.Length - digits.Length);
                }
            }
        }
    }
}