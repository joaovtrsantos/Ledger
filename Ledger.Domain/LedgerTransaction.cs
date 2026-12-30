using Ledger.Domain.Enums;

namespace Ledger.Domain
{
    public class LedgerTransaction
    {
        private readonly List<Entry> _entries;
        public IReadOnlyList<Entry> Entries => _entries.AsReadOnly();

        public DateTime TransactionDate { get; } = DateTime.Now;

        public LedgerTransaction(List<Entry> entries, DateTime transactionDate)
        {
            ValidateLedgerTransaction(entries, transactionDate);
            _entries = new List<Entry>(entries);
            TransactionDate = transactionDate;
        }

        private static void ValidateLedgerTransaction(List<Entry> entries, DateTime transactionDate)
        {
            if(entries == null || entries.Count == 0)
            {
                throw new ArgumentNullException(nameof(entries), "No entries in transaction.");
            }
            else if(entries.Count < 2)
            {
                throw new ArgumentException("Less than two entries in transaction.");
            }
            else if(transactionDate > DateTime.Now)
            {
                throw new ApplicationException("Transaction date greater than now.");
            }
            
            ValidateEntriesBalance(entries);
            ValidateEntriesCurrencies(entries);
        }

        private static void ValidateEntriesCurrencies(List<Entry> entries)
        {
            var currentCurrency = entries.First().Money.CurrencyName;

            for (int i = 1; i < entries.Count; i++)
            {
                if (entries[i].Money.CurrencyName != currentCurrency)
                {
                    throw new ApplicationException("More than one currency for the transaction is not allowed.");
                }
            }
        }

        private static void ValidateEntriesBalance(List<Entry> entries)
        {
            var sum = new decimal(0);

            foreach (Entry entry in entries)
            {
                if(entry.Type == EntryType.Credit)
                {
                    sum -= entry.Money.Amount;
                }
                if(entry.Type == EntryType.Debit)
                {
                    sum += entry.Money.Amount;
                }
            }

            if (sum != 0)
            {
                throw new ApplicationException("The sum of transaction debits and credtis needs to be equal to 0.");
            }
        }
    }
}
