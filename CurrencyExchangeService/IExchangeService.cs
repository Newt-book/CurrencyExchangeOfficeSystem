using System.ServiceModel;

namespace CurrencyExchangeService
{
    [ServiceContract]
    public interface IExchangeService
    {
        [OperationContract]
        string GetCurrentRate(string currencyCode);

        [OperationContract]
        double ConvertCurrency(string fromCurrency,
                               string toCurrency,
                               double amount);

        [OperationContract]
        string RegisterUser(string username,
                            string password);

        [OperationContract]
        string AddBalance(int userId,
                          string currencyCode,
                          double amount);

        [OperationContract]
        string SaveTransaction(int userId,
                               string fromCurrency,
                               string toCurrency,
                               double amount,
                               double convertedAmount);
    }
}