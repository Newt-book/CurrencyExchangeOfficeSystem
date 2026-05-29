using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;

namespace CurrencyExchangeService
{
    public class ExchangeService : IExchangeService
    {
        public string GetCurrentRate(string currencyCode)
        {
            try
            {
                string url = $"https://api.nbp.pl/api/exchangerates/rates/a/{currencyCode}/?format=json";

                using (WebClient client = new WebClient())
                {
                    string response = client.DownloadString(url);

                    JObject data = JObject.Parse(response);

                    double rate = (double)data["rates"][0]["mid"];

                    return $"1 {currencyCode.ToUpper()} = {rate} PLN";
                }
            }
            catch
            {
                return "Currency not found.";
            }
        }

        public double ConvertCurrency(string fromCurrency, string toCurrency, double amount)
        {
            try
            {
                double fromRate = GetRate(fromCurrency);
                double toRate = GetRate(toCurrency);

                double amountInPln = amount * fromRate;

                double convertedAmount = amountInPln / toRate;

                return Math.Round(convertedAmount, 2);
            }
            catch
            {
                return 0;
            }
        }

        private double GetRate(string currencyCode)
        {
            string url = $"https://api.nbp.pl/api/exchangerates/rates/a/{currencyCode}/?format=json";

            using (WebClient client = new WebClient())
            {
                string response = client.DownloadString(url);

                JObject data = JObject.Parse(response);

                return (double)data["rates"][0]["mid"];
            }
        }

        public string RegisterUser(string username, string password)
        {
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["CurrencyExchangeDB"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    command.ExecuteNonQuery();
                }

                return "User registered successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string AddBalance(int userId, string currencyCode, double amount)
        {
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["CurrencyExchangeDB"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Balances (UserId, CurrencyCode, Amount) VALUES (@UserId, @CurrencyCode, @Amount)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@CurrencyCode", currencyCode);
                    command.Parameters.AddWithValue("@Amount", amount);

                    command.ExecuteNonQuery();
                }

                return "Balance added successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string SaveTransaction(int userId,
                                      string fromCurrency,
                                      string toCurrency,
                                      double amount,
                                      double convertedAmount)
        {
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["CurrencyExchangeDB"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        @"INSERT INTO Transactions
                          (UserId, FromCurrency, ToCurrency, Amount, ConvertedAmount)
                          VALUES
                          (@UserId, @FromCurrency, @ToCurrency, @Amount, @ConvertedAmount)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@FromCurrency", fromCurrency);
                    command.Parameters.AddWithValue("@ToCurrency", toCurrency);
                    command.Parameters.AddWithValue("@Amount", amount);
                    command.Parameters.AddWithValue("@ConvertedAmount", convertedAmount);

                    command.ExecuteNonQuery();
                }

                return "Transaction saved successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}