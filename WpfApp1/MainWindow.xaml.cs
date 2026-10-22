using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private double _counter = 0;
        private double _costAdd5 = 10;
        private double _costAdd10 = 50;
        private double _costAdd50 = 200;
        private double _costPower = 1000;
        private double _autoAddAmount = 0;

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
        }

        private void IncrementBtn_Click(object sender, RoutedEventArgs e)
        {
            _counter += 1 + _autoAddAmount;
            CheckWinCondition();
            UpdateUI();
        }

        private void IncrementBtn_Click5(object sender, RoutedEventArgs e)
        {
            if (_counter >= _costAdd5)
            {
                _counter -= _costAdd5;
                _autoAddAmount += 5;
                _costAdd5 *= 1.5;
                UpdateUI();
            }
        }

        private void IncrementBtn_Click10(object sender, RoutedEventArgs e)
        {
            if (_counter >= _costAdd10)
            {
                _counter -= _costAdd10;
                _autoAddAmount += 10;
                _costAdd10 *= 1.6;
                UpdateUI();
            }
        }

        private void IncrementBtn_Click50(object sender, RoutedEventArgs e)
        {
            if (_counter >= _costAdd50)
            {
                _counter -= _costAdd50;
                _autoAddAmount += 50;
                _costAdd50 *= 1.7;
                UpdateUI();
            }
        }

        private void PowerBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_counter >= _costPower)
            {
                _counter -= _costPower;
                _counter = _counter * _counter;
                _costPower *= 3.0;
                CheckWinCondition();
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            CounterBlock.Text = _counter.ToString("N0");

            IncrementBtn2.Content = $"Kup 'Dodaj 5' (Koszt: {_costAdd5:F0})";
            IncrementBtn3.Content = $"Kup 'Dodaj 10' (Koszt: {_costAdd10:F0})";
            IncrementBtn4.Content = $"Kup 'Dodaj 50' (Koszt: {_costAdd50:F0})";
            PowerBtn.Content = $"Kup 'Potęguj' (Koszt: {_costPower:F0})";

            IncrementBtn2.IsEnabled = _counter >= _costAdd5;
            IncrementBtn3.IsEnabled = _counter >= _costAdd10;
            IncrementBtn4.IsEnabled = _counter >= _costAdd50;
            PowerBtn.IsEnabled = _counter >= _costPower;
        }

        private void CheckWinCondition()
        {
            if (double.IsPositiveInfinity(_counter))
            {
                MessageBox.Show("GRATULACJE! Rozwaliłeś system i przekroczyłeś double! Wygrałeś grę!", "Koniec Gry", MessageBoxButton.OK, MessageBoxImage.Information);

                _counter = 0;
                _autoAddAmount = 0;
                _costAdd5 = 10;
                _costAdd10 = 50;
                _costAdd50 = 200;
                _costPower = 1000;
            }
        }
    }
}
