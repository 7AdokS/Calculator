using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Calculator
{
    public partial class TemperatureConverterView : UserControl
    {
        private string currentInput = "0";
        private string fromUnit = "C";
        private string toUnit = "F";
        private bool isNewInput = true;

        public TemperatureConverterView()
        {
            InitializeComponent();
            SubscribeEvents();
            UpdateDisplay("0");
            UpdateInfoDisplay();
            ConvertTemperature();
        }

        private void SubscribeEvents()
        {
            var numbers = new Dictionary<string, string>
            {
                {"Btn0", "0"}, {"Btn1", "1"}, {"Btn2", "2"}, {"Btn3", "3"},
                {"Btn4", "4"}, {"Btn5", "5"}, {"Btn6", "6"}, {"Btn7", "7"},
                {"Btn8", "8"}, {"Btn9", "9"}
            };

            foreach (var kvp in numbers)
            {
                var button = this.FindControl<Button>(kvp.Key);
                if (button != null)
                {
                    button.Click += (sender, e) => OnDigitClick(kvp.Value);
                }
            }

            var btnDot = this.FindControl<Button>("BtnDot");
            if (btnDot != null) btnDot.Click += OnDotClick;

            var btnSign = this.FindControl<Button>("BtnSign");
            if (btnSign != null) btnSign.Click += OnSignClick;

            var btnDel = this.FindControl<Button>("BtnDel");
            if (btnDel != null) btnDel.Click += OnDeleteClick;

            var btnClear = this.FindControl<Button>("BtnClear");
            if (btnClear != null) btnClear.Click += OnClearClick;

            var btnCE = this.FindControl<Button>("BtnCE");
            if (btnCE != null) btnCE.Click += OnCEClick;

            var btnConvert = this.FindControl<Button>("BtnConvert");
            if (btnConvert != null) btnConvert.Click += OnConvertClick;

            var fromCombo = this.FindControl<ComboBox>("FromUnit");
            var toCombo = this.FindControl<ComboBox>("ToUnit");

            if (fromCombo != null)
                fromCombo.SelectionChanged += OnUnitChanged;

            if (toCombo != null)
                toCombo.SelectionChanged += OnUnitChanged;

            var swapButton = this.FindControl<Button>("SwapButton");
            if (swapButton != null)
                swapButton.Click += OnSwapClick;
        }

        private void OnDigitClick(string digit)
        {
            if (isNewInput || currentInput == "0")
            {
                currentInput = digit;
                isNewInput = false;
            }
            else
            {
                currentInput += digit;
            }
            UpdateDisplay(currentInput);
            ConvertTemperature();
        }

        private void OnDotClick(object sender, RoutedEventArgs e)
        {
            if (!currentInput.Contains(","))
            {
                if (isNewInput || currentInput == "0")
                {
                    currentInput = "0,";
                    isNewInput = false;
                }
                else
                {
                    currentInput += ",";
                }
                UpdateDisplay(currentInput);
                ConvertTemperature();
            }
        }

        private void OnSignClick(object sender, RoutedEventArgs e)
        {
            if (currentInput != "0")
            {
                if (currentInput.StartsWith("-"))
                    currentInput = currentInput.Substring(1);
                else
                    currentInput = "-" + currentInput;
                UpdateDisplay(currentInput);
                ConvertTemperature();
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (currentInput.Length > 1 && currentInput != "0")
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                if (currentInput == "-")
                    currentInput = "0";
                UpdateDisplay(currentInput);
                ConvertTemperature();
            }
            else
            {
                currentInput = "0";
                isNewInput = true;
                UpdateDisplay(currentInput);
                ConvertTemperature();
            }
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertTemperature();
        }

        private void OnCEClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertTemperature();
        }

        private void OnConvertClick(object sender, RoutedEventArgs e)
        {
            ConvertTemperature();
        }

        private void OnUnitChanged(object sender, SelectionChangedEventArgs e)
        {
            var fromCombo = this.FindControl<ComboBox>("FromUnit");
            var toCombo = this.FindControl<ComboBox>("ToUnit");

            if (fromCombo != null && fromCombo.SelectedItem != null)
            {
                string content = ((ComboBoxItem)fromCombo.SelectedItem).Content.ToString();
                fromUnit = GetUnitCode(content);
            }

            if (toCombo != null && toCombo.SelectedItem != null)
            {
                string content = ((ComboBoxItem)toCombo.SelectedItem).Content.ToString();
                toUnit = GetUnitCode(content);
            }

            UpdateInfoDisplay();
            ConvertTemperature();
        }

        private string GetUnitCode(string content)
        {
            if (content.Contains("Celsius") || content.Contains("°C")) return "C";
            if (content.Contains("Fahrenheit") || content.Contains("°F")) return "F";
            if (content.Contains("Kelvin") || content.Contains("K")) return "K";
            if (content.Contains("Rankine") || content.Contains("°R")) return "R";
            if (content.Contains("Réaumur") || content.Contains("°Ré")) return "Ré";
            return "C";
        }

        private string GetUnitName(string code)
        {
            switch (code)
            {
                case "C": return "°C";
                case "F": return "°F";
                case "K": return "K";
                case "R": return "°R";
                case "Ré": return "°Ré";
                default: return code;
            }
        }

        private void OnSwapClick(object sender, RoutedEventArgs e)
        {
            var fromCombo = this.FindControl<ComboBox>("FromUnit");
            var toCombo = this.FindControl<ComboBox>("ToUnit");

            if (fromCombo != null && toCombo != null)
            {
                int fromIndex = fromCombo.SelectedIndex;
                int toIndex = toCombo.SelectedIndex;

                fromCombo.SelectedIndex = toIndex;
                toCombo.SelectedIndex = fromIndex;

                string tempUnit = fromUnit;
                fromUnit = toUnit;
                toUnit = tempUnit;

                UpdateInfoDisplay();
                ConvertTemperature();
            }
        }

        private void ConvertTemperature()
        {
            try
            {
                var resultDisplay = this.FindControl<TextBlock>("ResultDisplay");
                if (resultDisplay == null) return;

                string amountText = currentInput.Replace(',', '.');
                if (!double.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                {
                    resultDisplay.Text = "Invalid";
                    return;
                }

                // Конвертируем в Celsius (базовая единица)
                double celsius = ConvertToCelsius(value, fromUnit);

                // Конвертируем из Celsius в нужную единицу
                double result = ConvertFromCelsius(celsius, toUnit);

                string formattedResult;
                if (Math.Abs(result) >= 1000)
                    formattedResult = result.ToString("N2", CultureInfo.InvariantCulture);
                else if (Math.Abs(result) >= 1)
                    formattedResult = result.ToString("N4", CultureInfo.InvariantCulture);
                else
                    formattedResult = result.ToString("N6", CultureInfo.InvariantCulture);

                resultDisplay.Text = formattedResult;
            }
            catch (Exception)
            {
                var resultDisplay = this.FindControl<TextBlock>("ResultDisplay");
                if (resultDisplay != null)
                    resultDisplay.Text = "Error";
            }
        }

        private double ConvertToCelsius(double value, string fromUnit)
        {
            switch (fromUnit)
            {
                case "C": return value;
                case "F": return (value - 32) * 5 / 9;
                case "K": return value - 273.15;
                case "R": return (value - 491.67) * 5 / 9;
                case "Ré": return value * 5 / 4;
                default: return value;
            }
        }

        private double ConvertFromCelsius(double celsius, string toUnit)
        {
            switch (toUnit)
            {
                case "C": return celsius;
                case "F": return celsius * 9 / 5 + 32;
                case "K": return celsius + 273.15;
                case "R": return (celsius + 273.15) * 9 / 5;
                case "Ré": return celsius * 4 / 5;
                default: return celsius;
            }
        }

        private void UpdateDisplay(string text)
        {
            var display = this.FindControl<TextBlock>("AmountDisplay");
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

        private void UpdateInfoDisplay()
        {
            var infoDisplay = this.FindControl<TextBlock>("InfoDisplay");
            if (infoDisplay == null) return;

            try
            {
                // Показываем пример конвертации 1 единицы
                double value = 1;
                double celsius = ConvertToCelsius(value, fromUnit);
                double result = ConvertFromCelsius(celsius, toUnit);

                string fromName = GetUnitName(fromUnit);
                string toName = GetUnitName(toUnit);

                string resultStr;
                if (Math.Abs(result) >= 1000)
                    resultStr = result.ToString("N2", CultureInfo.InvariantCulture);
                else if (Math.Abs(result) >= 1)
                    resultStr = result.ToString("N4", CultureInfo.InvariantCulture);
                else
                    resultStr = result.ToString("N6", CultureInfo.InvariantCulture);

                infoDisplay.Text = $"🌡️ 1{fromName} = {resultStr}{toName}";
            }
            catch
            {
                infoDisplay.Text = "Info: N/A";
            }
        }
    }
}