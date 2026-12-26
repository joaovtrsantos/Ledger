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
                new Entry("111112-4", Enums.EntryType.Credit, moneyWithNegativeAmount)
            );
        }

        [Fact]
        public void SumOfTransactionsDifferentFromZero_ShouldThrowApplicationException()
        {
            var moneyCredit = new Money("USD", 39.99m);
            var moneyDebit = new Money("USD", 60m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            Assert.Throws<ApplicationException>(() =>
                new LedgerTransaction(new List<Entry>([transactionCredit, transactionDebit]), DateTime.Now)
            );
        }

        [Fact]
        public void SumOfTransactionsDifferentFromOneHundred_ShouldPass()
        {
            var moneyCredit = new Money("USD", 39.99m);
            var moneyCredit2 = new Money("USD", 60m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionCredit2 = new Entry("111111", EntryType.Credit, moneyCredit2);

            var sumShouldntBeThisValue = 100m;

            var sum = transactionCredit.Money.Amount + transactionCredit2.Money.Amount;
            Assert.True(sum != sumShouldntBeThisValue);
        }

        [Fact]
        public void OneDebitAndTwoCreditsThatTheSubtractionsIsEqualToZero_ShouldPass()
        {
            var moneyCredit = new Money("USD", 40m);
            var moneyCredit2 = new Money("USD", 60m);

            var moneyDebit = new Money("USD", 100m);

            var transactionCredit = new Entry("111111", EntryType.Credit, moneyCredit);
            var transactionCredit2 = new Entry("111111", EntryType.Credit, moneyCredit2);

            var transactionDebit = new Entry("111111", EntryType.Debit, moneyDebit);

            var transactionLedger = new LedgerTransaction(
                new List<Entry>([transactionCredit, transactionCredit2, transactionDebit]), DateTime.Now);

            var sum = moneyDebit.Amount - moneyCredit.Amount - moneyCredit2.Amount;

            Assert.Equal(3, transactionLedger.Entries.Count);
            Assert.Equal(0, sum);
        }
    }
}
