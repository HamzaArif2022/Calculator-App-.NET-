using System;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double num1 = double.Parse(Number1.Text);
                double num2 = double.Parse(Number2.Text);
                string op = (Operation.SelectedItem as ComboBoxItem)?.Content.ToString();

                double result = 0;

                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        break;

                    case "-":
                        result = num1 - num2;
                        break;

                    case "*":
                        result = num1 * num2;
                        break;

                    case "/":
                        if (num2 == 0)
                        {
                            ResultText.Text = "Error: Division by zero";
                            return;
                        }
                        result = num1 / num2;
                        break;
                }

                ResultText.Text = $"Result: {result}";
            }
            catch
            {
                ResultText.Text = "Invalid input!";
            }
        }
    }
}