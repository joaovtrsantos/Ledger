namespace Ledger.Domain
{
    public class Money
    {
        public string CurrencyName { get; }

        public decimal Amount { get; }

        public Money(string currencyName, decimal amount)
        {
            ValidateMoney(currencyName);

            CurrencyName = currencyName;
            Amount = amount;
        }

        private static void ValidateMoney(string currencyName)
        {
            if (string.IsNullOrEmpty(currencyName))
            {
                throw new ArgumentNullException(nameof(currencyName));
            }
        }
    }
}
