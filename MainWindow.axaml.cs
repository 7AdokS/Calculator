using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        private StandardCalculatorView standardView;
        private CurrencyExchangeView currencyView;
        private WeightConverterView weightView;
        private LengthConverterView lengthView;
        private TemperatureConverterView temperatureView;

        public MainWindow()
        {
            InitializeComponent();

            // Создаем все вью
            standardView = new StandardCalculatorView();
            currencyView = new CurrencyExchangeView();
            weightView = new WeightConverterView();
            lengthView = new LengthConverterView();
            temperatureView = new TemperatureConverterView();

            // Показываем стандартный калькулятор по умолчанию
            var mainContent = this.FindControl<ContentControl>("MainContent");
            if (mainContent != null)
            {
                mainContent.Content = standardView;
            }

            // Подписываемся на выбор режима
            var modeSelector = this.FindControl<ComboBox>("ModeSelector");
            if (modeSelector != null)
                modeSelector.SelectionChanged += OnModeChanged;
        }

        private void OnModeChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox == null) return;

            var mainContent = this.FindControl<ContentControl>("MainContent");
            if (mainContent == null) return;

            switch (comboBox.SelectedIndex)
            {
                case 0: // Standart
                    mainContent.Content = standardView;
                    break;

                case 1: // Currency exchange
                    mainContent.Content = currencyView;
                    break;

                case 2: // Weight
                    mainContent.Content = weightView;
                    break;

                case 3: // Length
                    mainContent.Content = lengthView;
                    break;

                case 4: // Temperature
                    mainContent.Content = temperatureView;
                    break;

                default:
                    mainContent.Content = standardView;
                    break;
            }
        }
    }
}