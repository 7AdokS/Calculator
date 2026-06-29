using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Calculator
{
    public partial class CurrencyExchangeView : UserControl
    {
        private Dictionary<string, double> exchangeRates;
        private string currentInput = "0";
        private string fromCurrency = "USD";
        private string toCurrency = "EUR";
        private bool isNewInput = true;

        public CurrencyExchangeView()
        {
            InitializeComponent();
            InitializeExchangeRates();
            SubscribeEvents();
            UpdateDisplay("0");
            UpdateRateDisplay();
            PerformExchange();
        }

        private void InitializeExchangeRates()
        {
            exchangeRates = new Dictionary<string, double>
            {
                {"USD", 1.0},
                {"EUR", 0.85},
                {"GBP", 0.73},
                {"JPY", 149.50},
                {"CHF", 0.88},
                {"CAD", 1.36},
                {"AUD", 1.52},
                {"CNY", 7.24},
                {"RUB", 92.50},
                {"UAH", 41.20},
                {"KZT", 450.00},
                {"BYN", 3.20}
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

            var btnExchange = this.FindControl<Button>("BtnExchange");
            if (btnExchange != null) btnExchange.Click += OnExchangeClick;

            var fromCombo = this.FindControl<ComboBox>("FromCurrency");
            var toCombo = this.FindControl<ComboBox>("ToCurrency");

            if (fromCombo != null)
                fromCombo.SelectionChanged += OnCurrencyChanged;

            if (toCombo != null)
                toCombo.SelectionChanged += OnCurrencyChanged;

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
            PerformExchange();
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
                PerformExchange();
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
                PerformExchange();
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
                PerformExchange();
            }
            else
            {
                currentInput = "0";
                isNewInput = true;
                UpdateDisplay(currentInput);
                PerformExchange();
            }
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            PerformExchange();
        }

        private void OnCEClick(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay(currentInput);
            PerformExchange();
        }

        private void OnExchangeClick(object sender, RoutedEventArgs e)
        {
            PerformExchange();
        }

        private void OnCurrencyChanged(object sender, SelectionChangedEventArgs e)
        {
            var fromCombo = this.FindControl<ComboBox>("FromCurrency");
            var toCombo = this.FindControl<ComboBox>("ToCurrency");

            if (fromCombo != null && fromCombo.SelectedItem != null)
            {
                string content = ((ComboBoxItem)fromCombo.SelectedItem).Content.ToString();
                fromCurrency = content.Split(' ')[1];
            }

            if (toCombo != null && toCombo.SelectedItem != null)
            {
                string content = ((ComboBoxItem)toCombo.SelectedItem).Content.ToString();
                toCurrency = content.Split(' ')[1];
            }

            UpdateRateDisplay();
            PerformExchange();
        }

        private void OnSwapClick(object sender, RoutedEventArgs e)
        {
            var fromCombo = this.FindControl<ComboBox>("FromCurrency");
            var toCombo = this.FindControl<ComboBox>("ToCurrency");

            if (fromCombo != null && toCombo != null)
            {
                int fromIndex = fromCombo.SelectedIndex;
                int toIndex = toCombo.SelectedIndex;

                fromCombo.SelectedIndex = toIndex;
                toCombo.SelectedIndex = fromIndex;

                string tempCurrency = fromCurrency;
                fromCurrency = toCurrency;
                toCurrency = tempCurrency;

                UpdateRateDisplay();
                PerformExchange();
            }
        }

        private void PerformExchange()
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

                if (!exchangeRates.ContainsKey(fromCurrency) || !exchangeRates.ContainsKey(toCurrency))
                {
                    resultDisplay.Text = "Not supported";
                    return;
                }

                double fromRate = exchangeRates[fromCurrency];
                double toRate = exchangeRates[toCurrency];
                double result = (amount / fromRate) * toRate;

                string formattedResult;
                if (result >= 1000)
                    formattedResult = result.ToString("N2", CultureInfo.InvariantCulture);
                else if (result >= 1)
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

        private void UpdateRateDisplay()
        {
            var rateDisplay = this.FindControl<TextBlock>("RateDisplay");
            if (rateDisplay == null) return;

            try
            {
                if (!exchangeRates.ContainsKey(fromCurrency) || !exchangeRates.ContainsKey(toCurrency))
                {
                    rateDisplay.Text = "Rate: N/A";
                    return;
                }

                double fromRate = exchangeRates[fromCurrency];
                double toRate = exchangeRates[toCurrency];
                double rate = toRate / fromRate;

                rateDisplay.Text = $"💰 1 {fromCurrency} = {rate:F4} {toCurrency}";
            }
            catch
            {
                rateDisplay.Text = "Rate: N/A";
            }
        }
    }
}