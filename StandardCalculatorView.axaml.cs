using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace Calculator
{
    public partial class StandardCalculatorView : UserControl
    {
        private string currentInput = "0";
        private string operation = "";
        private double firstNumber = 0;
        private bool isNewInput = true;
        private bool isResultShown = false;
        private double memory = 0;

        public StandardCalculatorView()
        {
            InitializeComponent();
            SubscribeButtons();
        }

        private void SubscribeButtons()
        {
            var grid = this.FindControl<Grid>("CalculatorGrid");
            if (grid == null) return;

            foreach (var child in grid.Children)
            {
                if (child is Button button)
                {
                    button.Click += OnButtonClick;
                }
            }
        }

        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            string content = button.Content?.ToString() ?? "";

            if (char.IsDigit(content, 0) && content.Length == 1)
            {
                if (isNewInput || currentInput == "0")
                {
                    currentInput = content;
                    isNewInput = false;
                }
                else
                {
                    currentInput += content;
                }
                UpdateDisplay(currentInput);
                return;
            }

            if (content == ",")
            {
                if (!currentInput.Contains(","))
                {
                    currentInput += ",";
                    UpdateDisplay(currentInput);
                }
                return;
            }

            if (content == "+/-")
            {
                if (currentInput != "0")
                {
                    if (currentInput.StartsWith("-"))
                        currentInput = currentInput.Substring(1);
                    else
                        currentInput = "-" + currentInput;
                    UpdateDisplay(currentInput);
                }
                return;
            }

            if (content == "+" || content == "-" || content == "*" || content == "/")
            {
                if (!isNewInput)
                {
                    Calculate();
                }
                firstNumber = double.Parse(currentInput);
                operation = content;
                isNewInput = true;
                isResultShown = false;
                return;
            }

            if (content == "=")
            {
                Calculate();
                operation = "";
                isResultShown = true;
                isNewInput = true;
                return;
            }

            if (content == "C")
            {
                ClearAll();
                return;
            }

            if (content == "CE")
            {
                ClearEntry();
                return;
            }

            if (content == "X")
            {
                if (currentInput.Length > 1 && currentInput != "0")
                {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                    if (currentInput == "-")
                        currentInput = "0";
                    UpdateDisplay(currentInput);
                }
                else
                {
                    currentInput = "0";
                    UpdateDisplay(currentInput);
                }
                return;
            }

            if (content == "%")
            {
                double value = double.Parse(currentInput);
                value = value / 100;
                currentInput = value.ToString();
                UpdateDisplay(currentInput);
                return;
            }

            if (content == "1/x")
            {
                double value = double.Parse(currentInput);
                if (value != 0)
                {
                    value = 1 / value;
                    currentInput = value.ToString();
                    UpdateDisplay(currentInput);
                }
                else
                {
                    UpdateDisplay("Error");
                    currentInput = "0";
                }
                return;
            }

            if (content == "x^2")
            {
                double value = double.Parse(currentInput);
                value = value * value;
                currentInput = value.ToString();
                UpdateDisplay(currentInput);
                return;
            }

            if (content == "√x")
            {
                double value = double.Parse(currentInput);
                if (value >= 0)
                {
                    value = Math.Sqrt(value);
                    currentInput = value.ToString();
                    UpdateDisplay(currentInput);
                }
                else
                {
                    UpdateDisplay("Error");
                    currentInput = "0";
                }
                return;
            }

            if (content == "MC")
            {
                memory = 0;
                return;
            }

            if (content == "MR")
            {
                currentInput = memory.ToString();
                UpdateDisplay(currentInput);
                isNewInput = true;
                return;
            }

            if (content == "M+")
            {
                memory += double.Parse(currentInput);
                isNewInput = true;
                return;
            }

            if (content == "M-")
            {
                memory -= double.Parse(currentInput);
                isNewInput = true;
                return;
            }
        }

        private void Calculate()
        {
            try
            {
                double secondNumber = double.Parse(currentInput);
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = firstNumber + secondNumber;
                        break;
                    case "-":
                        result = firstNumber - secondNumber;
                        break;
                    case "*":
                        result = firstNumber * secondNumber;
                        break;
                    case "/":
                        if (secondNumber != 0)
                            result = firstNumber / secondNumber;
                        else
                        {
                            UpdateDisplay("Error");
                            currentInput = "0";
                            return;
                        }
                        break;
                    default:
                        return;
                }

                string resultString = result.ToString();
                if (resultString.Contains("E"))
                {
                    currentInput = resultString;
                }
                else
                {
                    resultString = resultString.TrimEnd('0').TrimEnd(',');
                    if (string.IsNullOrEmpty(resultString))
                        resultString = "0";
                    currentInput = resultString;
                }
                UpdateDisplay(currentInput);
            }
            catch (Exception)
            {
                UpdateDisplay("Error");
                currentInput = "0";
            }
        }

        private void ClearAll()
        {
            currentInput = "0";
            operation = "";
            firstNumber = 0;
            isNewInput = true;
            isResultShown = false;
            UpdateDisplay(currentInput);
        }

        private void ClearEntry()
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
        }

        private void UpdateDisplay(string text)
        {
            var display = this.FindControl<TextBlock>("DisplayText");
            if (display != null)
            {
                if (text.Length > 20)
                {
                    display.Text = text.Substring(0, 20);
                }
                else
                {
                    display.Text = text;
                }
            }
        }
    }
}