using Ledger.Domain.Enums;

namespace Ledger.Domain
{
    public class Entry
    {
        public string Account { get; }

        public EntryType Type { get; }

        public Money Money { get; }

        public Entry(string account, EntryType type, Money money)
        {
            ValidateEntry(account, type, money);

            Account = account;
            Type = type;
            Money = money;
        }

        private static void ValidateEntry(string account, EntryType type, Money money)
        {
            if (money.Amount <= 0)
            {
                throw new ArgumentException("The amount needs to be bigger than 0.");
            }
            if (string.IsNullOrEmpty(account))
            {
                throw new ArgumentNullException(nameof(account), "The account cannot be null or empty");
            }
            if (type != EntryType.Credit && type != EntryType.Debit)
            {
                throw new ArgumentOutOfRangeException(nameof(type), "Entry type invalid.");
            }
        }
    }
}
