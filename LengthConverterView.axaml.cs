using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Calculator
{
    public partial class LengthConverterView : UserControl
    {
        private Dictionary<string, double> lengthUnits;
        private string currentInput = "0";
        private string fromUnit = "m";
        private string toUnit = "cm";
        private bool isNewInput = true;

        public LengthConverterView()
        {
            InitializeComponent();
            InitializeLengthUnits();
            SubscribeEvents();
            UpdateDisplay("0");
            UpdateInfoDisplay();
            ConvertLength();
        }

        private void InitializeLengthUnits()
        {
            lengthUnits = new Dictionary<string, double>
            {
                {"m", 1.0},          // Метр
                {"km", 0.001},       // Километр
                {"cm", 100.0},       // Сантиметр
                {"mm", 1000.0},      // Миллиметр
                {"µm", 1000000.0},   // Микрометр
                {"nm", 1000000000.0},// Нанометр
                {"mi", 0.000621371}, // Миля
                {"yd", 1.09361},     // Ярд
                {"ft", 3.28084},     // Фут
                {"in", 39.3701},     // Дюйм
                {"nmi", 0.000539957} // Морская миля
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
            ConvertLength();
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
                ConvertLength();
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
                ConvertLength();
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
                ConvertLength();
            }
            else
            {
                currentInput = "0";
                isNewInput = true;
                UpdateDisplay(currentInput);
                ConvertLength();
            }
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertLength();
        }

        private void OnCEClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            ConvertLength();
        }

        private void OnConvertClick(object sender, RoutedEventArgs e)
        {
            ConvertLength();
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
            ConvertLength();
        }

        private string GetUnitCode(string content)
        {
            if (content.Contains("m") && !content.Contains("km") && !content.Contains("cm") &&
                !content.Contains("mm") && !content.Contains("µm") && !content.Contains("nm") &&
                !content.Contains("mi") && !content.Contains("yd") && !content.Contains("ft") &&
                !content.Contains("in") && !content.Contains("nmi"))
                return "m";
            if (content.Contains("km")) return "km";
            if (content.Contains("cm")) return "cm";
            if (content.Contains("mm")) return "mm";
            if (content.Contains("µm")) return "µm";
            if (content.Contains("nm")) return "nm";
            if (content.Contains("mi") && !content.Contains("nmi")) return "mi";
            if (content.Contains("yd")) return "yd";
            if (content.Contains("ft")) return "ft";
            if (content.Contains("in")) return "in";
            if (content.Contains("nmi")) return "nmi";
            return "m";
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
                ConvertLength();
            }
        }

        private void ConvertLength()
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

                if (!lengthUnits.ContainsKey(fromUnit) || !lengthUnits.ContainsKey(toUnit))
                {
                    resultDisplay.Text = "Not supported";
                    return;
                }

                // Конвертация в метры, затем в нужную единицу
                double inMeters = amount / lengthUnits[fromUnit];
                double result = inMeters * lengthUnits[toUnit];

                string formattedResult;
                if (result >= 1000)
                    formattedResult = result.ToString("N2", CultureInfo.InvariantCulture);
                else if (result >= 1)
                    formattedResult = result.ToString("N4", CultureInfo.InvariantCulture);
                else if (result >= 0.001)
                    formattedResult = result.ToString("N6", CultureInfo.InvariantCulture);
                else if (result >= 0.000001)
                    formattedResult = result.ToString("N8", CultureInfo.InvariantCulture);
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
                if (!lengthUnits.ContainsKey(fromUnit) || !lengthUnits.ContainsKey(toUnit))
                {
                    infoDisplay.Text = "Info: N/A";
                    return;
                }

                double fromRate = lengthUnits[fromUnit];
                double toRate = lengthUnits[toUnit];
                double rate = toRate / fromRate;

                string fromName = GetUnitName(fromUnit);
                string toName = GetUnitName(toUnit);

                string rateStr;
                if (rate >= 1000)
                    rateStr = rate.ToString("N2", CultureInfo.InvariantCulture);
                else if (rate >= 1)
                    rateStr = rate.ToString("N4", CultureInfo.InvariantCulture);
                else if (rate >= 0.001)
                    rateStr = rate.ToString("N6", CultureInfo.InvariantCulture);
                else
                    rateStr = rate.ToString("E", CultureInfo.InvariantCulture);

                infoDisplay.Text = $"📏 1 {fromName} = {rateStr} {toName}";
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
                case "m": return "m";
                case "km": return "km";
                case "cm": return "cm";
                case "mm": return "mm";
                case "µm": return "µm";
                case "nm": return "nm";
                case "mi": return "mi";
                case "yd": return "yd";
                case "ft": return "ft";
                case "in": return "in";
                case "nmi": return "nmi";
                default: return code;
            }
        }
    }
}