using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Calculator
{
    public partial class WeightConverterView : UserControl
    {
        private Dictionary<string, double> weightUnits;
        private string currentInput = "0";
        private string fromUnit = "kg";
        private string toUnit = "g";
        private bool isNewInput = true;

        public WeightConverterView()
        {
            InitializeComponent();
            InitializeWeightUnits();
            SubscribeEvents();
            UpdateDisplay("0");
            UpdateInfoDisplay();
            ConvertWeight();
        }

        private void InitializeWeightUnits()
        {
            weightUnits = new Dictionary<string, double>
            {
                {"kg", 1.0},
                {"g", 1000.0},
                {"mg", 1000000.0},
                {"t", 0.001},
                {"lb", 2.20462},
                {"oz", 35.274},
                {"st", 0.157473},
                {"ct", 5000.0}
            };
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
            ConvertWeight();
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
                ConvertWeight();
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
                ConvertWeight();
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
                ConvertWeight();
            }
            else
            {
                currentInput = "0";
                isNewInput = true;
                UpdateDisplay(currentInput);
                ConvertWeight();
            }
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertWeight();
        }

        private void OnCEClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertWeight();
        }

        private void OnConvertClick(object sender, RoutedEventArgs e)
        {
            ConvertWeight();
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
            ConvertWeight();
        }

        private string GetUnitCode(string content)
        {
            if (content.Contains("kg")) return "kg";
            if (content.Contains("g") && !content.Contains("mg")) return "g";
            if (content.Contains("mg")) return "mg";
            if (content.Contains("t")) return "t";
            if (content.Contains("lb")) return "lb";
            if (content.Contains("oz")) return "oz";
            if (content.Contains("st")) return "st";
            if (content.Contains("ct")) return "ct";
            return "kg";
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
                ConvertWeight();
            }
        }

        private void ConvertWeight()
        {
            try
            {
                var resultDisplay = this.FindControl<TextBlock>("ResultDisplay");
                if (resultDisplay == null) return;

                string amountText = currentInput.Replace(',', '.');
                if (!double.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out double amount))
                {
                    resultDisplay.Text = "Invalid";
                    return;
                }

                if (amount < 0)
                {
                    resultDisplay.Text = "Positive only";
                    return;
                }

                if (!weightUnits.ContainsKey(fromUnit) || !weightUnits.ContainsKey(toUnit))
                {
                    resultDisplay.Text = "Not supported";
                    return;
                }

                double inKg = amount / weightUnits[fromUnit];
                double result = inKg * weightUnits[toUnit];

                string formattedResult;
                if (result >= 1000)
                    formattedResult = result.ToString("N2", CultureInfo.InvariantCulture);
                else if (result >= 1)
                    formattedResult = result.ToString("N4", CultureInfo.InvariantCulture);
                else if (result >= 0.001)
                    formattedResult = result.ToString("N6", CultureInfo.InvariantCulture);
                else
                    formattedResult = result.ToString("E", CultureInfo.InvariantCulture);

                resultDisplay.Text = formattedResult;
            }
            catch (Exception)
            {
                var resultDisplay = this.FindControl<TextBlock>("ResultDisplay");
                if (resultDisplay != null)
                    resultDisplay.Text = "Error";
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
                if (!weightUnits.ContainsKey(fromUnit) || !weightUnits.ContainsKey(toUnit))
                {
                    infoDisplay.Text = "Info: N/A";
                    return;
                }

                double fromRate = weightUnits[fromUnit];
                double toRate = weightUnits[toUnit];
                double rate = toRate / fromRate;

                string fromName = GetUnitName(fromUnit);
                string toName = GetUnitName(toUnit);

                infoDisplay.Text = $"⚖️ 1 {fromName} = {rate:F4} {toName}";
            }
            catch
            {
                infoDisplay.Text = "Info: N/A";
            }
        }

        private string GetUnitName(string code)
        {
            switch (code)
            {
                case "kg": return "kg";
                case "g": return "g";
                case "mg": return "mg";
                case "t": return "t";
                case "lb": return "lb";
                case "oz": return "oz";
                case "st": return "st";
                case "ct": return "ct";
                default: return code;
            }
        }
    }
}