using System;
using System.Windows;
using CurrencyExchangeClient.ExchangeServiceReference;

namespace CurrencyExchangeClient
{
    public partial class MainWindow : Window
    {
        ExchangeServiceClient client = new ExchangeServiceClient();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string result = client.RegisterUser(
                UsernameBox.Text,
                PasswordBox.Password
            );

            ResultBox.Text = result;
        }

        private void GetRateButton_Click(object sender, RoutedEventArgs e)
        {
            string result = client.GetCurrentRate(
                RateCurrencyBox.Text
            );

            ResultBox.Text = result;
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            double amount = double.Parse(AmountBox.Text);

            double result = client.ConvertCurrency(
                FromCurrencyBox.Text,
                ToCurrencyBox.Text,
                amount
            );

            client.SaveTransaction(
                1,
                FromCurrencyBox.Text,
                ToCurrencyBox.Text,
                amount,
                result
            );

            ResultBox.Text =
                $"Converted amount: {result}\nTransaction saved.";
        }

        private void AddBalanceButton_Click(object sender, RoutedEventArgs e)
        {
            int userId = int.Parse(UserIdBox.Text);
            double amount = double.Parse(BalanceAmountBox.Text);

            string result = client.AddBalance(
                userId,
                BalanceCurrencyBox.Text,
                amount
            );

            ResultBox.Text = result;
        }
    }
}