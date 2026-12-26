using Ledger.Domain.Enums;

namespace Ledger.Domain
{
    public class LedgerTransaction
    {
        public List<Entry> Entries { get; }
        public DateTime TransactionDate { get; } = DateTime.Now;

        public LedgerTransaction(List<Entry> entries, DateTime transactionDate)
        {
            ValidateLedgerTransaction(entries, transactionDate);
            Entries = entries;
            TransactionDate = transactionDate;
        }

        private static void ValidateLedgerTransaction(List<Entry> entries, DateTime transactionDate)
        {
            if(entries == null || entries.Count == 0)
            {
                throw new ArgumentNullException(nameof(entries), "No entries in transaction.");
            }   
            else if(transactionDate > DateTime.Now)
            {
                throw new ApplicationException("Transaction date greater than now.");
            }
            
            ValidateEntriesAmounts(entries);
        }

        private static void ValidateEntriesAmounts(List<Entry> entries)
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
