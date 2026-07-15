using System;
using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        double firstnum = 0;
        double secnum = 0;
        double result = 0;

        string operation = "";
        bool isNewNumber = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        // num btn
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
            {
                return;
            }

            string number = button.Content.ToString();

            if (lblResult.Content.ToString() == "0" || isNewNumber)
            {
                lblResult.Content = number;
                isNewNumber = false;
            }
            else
            {
                lblResult.Content =
                    lblResult.Content.ToString() + number;
            }
        }

        
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
            {
                return;
            }

            bool isNumber = double.TryParse(
                lblResult.Content.ToString(),
                out firstnum
            );

            if (!isNumber)
            {
                lblResult.Content = "エラー";
                return;
            }

            operation = button.Tag.ToString();
            isNewNumber = true;
        }

        // Equal btn
        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            bool isNumber = double.TryParse(
                lblResult.Content.ToString(),
                out secnum
            );

            if (!isNumber)
            {
                lblResult.Content = "エラー";
                return;
            }

            switch (operation)
            {
                case "+":
                    result = firstnum + secnum;
                    break;

                case "-":
                    result = firstnum - secnum;
                    break;

                case "*":
                    result = firstnum * secnum;
                    break;

                case "/":
                    if (secnum == 0)
                    {
                        lblResult.Content = "０はできない";
                        isNewNumber = true;
                        operation = "";
                        return;
                    }

                    result = firstnum / secnum;
                    break;

                default:
                    return;
            }

            lblResult.Content = result.ToString();

            firstnum = result;
            operation = "";
            isNewNumber = true;
        }

        // clr btn
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            firstnum = 0;
            secnum = 0;
            result = 0;
            operation = "";

            lblResult.Content = "0";
            isNewNumber = true;
        }

        // . btn
        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            string currentText = lblResult.Content.ToString();

            if (isNewNumber)
            {
                lblResult.Content = "0.";
                isNewNumber = false;
            }
            else if (!currentText.Contains("."))
            {
                lblResult.Content = currentText + ".";
            }
        }

        // bspace btn
        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            string currentText = lblResult.Content.ToString();

            if (currentText == "エラー" ||
                currentText == "０はできない")
            {
                lblResult.Content = "0";
                isNewNumber = true;
                return;
            }

            if (currentText.Length > 1)
            {
                currentText =
                    currentText.Substring(
                        0,
                        currentText.Length - 1
                    );

                lblResult.Content = currentText;
            }
            else
            {
                lblResult.Content = "0";
            }
        }

        //+- btn
        private void ChangeSign_Click(object sender, RoutedEventArgs e)
        {
            double number;

            bool isNumber = double.TryParse(
                lblResult.Content.ToString(),
                out number
            );

            if (isNumber)
            {
                number = number * -1;
                lblResult.Content = number.ToString();
            }
        }

        // % btn
        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            double number;

            bool isNumber = double.TryParse(
                lblResult.Content.ToString(),
                out number
            );

            if (isNumber)
            {
                number = number / 100;
                lblResult.Content = number.ToString();
                isNewNumber = true;
            }
        }
    }
}