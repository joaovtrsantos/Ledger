using Ledger.Domain.Enums;

namespace Ledger.Domain.Tests
{
    public class TestsDomain
    {
        [Fact]
        public void NegativeAmountOnEntry_ShouldThrowArgumentException()
        {
            var moneyWithNegativeAmount = new Money("BRL", -80);
            Assert.Throws<ArgumentException>(() => 
                new Entry("111112-4", EntryType.Credit, moneyWithNegativeAmount)
            );
        }

        [Fact]
        public void SumOfTransactionsDifferentFromZero_ShouldThrowApplicationException()
        {
            var moneyCredit = new Money("USD", 39.99m);
            var moneyCredit2 = new Money("USD", 60m);
            var moneyDebit = new Money("USD", 100m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionCredit2 = new Entry("111111", EntryType.Credit, moneyCredit2);

            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            Assert.Throws<ApplicationException>(() =>
                new LedgerTransaction(new List<Entry>([transactionCredit, transactionCredit2, transactionDebit]), DateTime.Now)
            );
        }

        [Fact]
        public void OneDebitAndTwoCreditsThatTheBalanceIsEqualToZero_ShouldPass()
        {
            var moneyCredit = new Money("USD", 40m);
            var moneyCredit2 = new Money("USD", 60m);

            var moneyDebit = new Money("USD", 100m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionCredit2 = new Entry("111111", EntryType.Credit, moneyCredit2);

            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            var transactionLedger = new LedgerTransaction(
                new List<Entry>([transactionCredit, transactionCredit2, transactionDebit]), DateTime.Now);

            Assert.Equal(3, transactionLedger.Entries.Count);
        }

        [Fact]
        public void ClearEntriesListAfterLedgerTransactionHasTheseEntriesShouldKeepTheEntries_ShouldPass()
        {
            var moneyCredit = new Money("USD", 40m);
            var moneyCredit2 = new Money("USD", 60m);

            var moneyDebit = new Money("USD", 100m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionCredit2 = new Entry("111111", EntryType.Credit, moneyCredit2);

            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            var transactions = new List<Entry>([transactionCredit, transactionCredit2, transactionDebit]);

            var transactionLedger = new LedgerTransaction(
               transactions, DateTime.Now);

            transactions.Clear();

            Assert.Equal(3, transactionLedger.Entries.Count);
        }

        [Fact]
        public void EntryAmountEqualToZero_ShouldThrowArgumentException()
        {
            var moneyCredit = new Money("USD", 0m);
            var moneyDebit = new Money("USD", 60m);

            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            Assert.Throws<ArgumentException>(() =>
                 new Entry("111111", EntryType.Credit, moneyCredit)
            );
        }

        [Fact]
        public void FewerThanTwoEntries_ShouldThrowArgumentException()
        {
            var moneyDebit = new Money("USD", 60m);

            var entryDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            Assert.Throws<ArgumentException>(() =>
                 new LedgerTransaction(new List<Entry>([entryDebit]), DateTime.Now)
            );
        }

        [Fact]
        public void TwoDifferentCurrencies_ShouldThrowApplicationException()
        {
            var moneyCredit = new Money("USD", 60m);
            var moneyDebit = new Money("BRL", 60m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            Assert.Throws<ApplicationException>(() =>
                new LedgerTransaction(new List<Entry>([transactionCredit, transactionDebit]), DateTime.Now)
            );
        }

        [Fact]
        public void InvalidEntryType_ShouldFail()
        {
            var money = new Money("BRL", 100m);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Entry("111111", 0, money)
            );
        }

        [Fact]
        public void CastEntriesToList_ShouldThrowInvalidCastException()
        {
            var moneyCredit = new Money("USD", 60m);
            var moneyDebit = new Money("USD", 60m);

            var transactionCredit = new Entry("111111-0", EntryType.Credit, moneyCredit);
            var transactionDebit = new Entry("111110-1", EntryType.Debit, moneyDebit);

            var ledgerTransaction = new LedgerTransaction(new List<Entry>([transactionCredit, transactionDebit]), DateTime.Now);

            Assert.Throws<InvalidCastException>(() =>
                (List<Entry>)ledgerTransaction.Entries
            );
        }
    }
}
