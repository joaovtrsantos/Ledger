namespace Ledger.Domain.Tests
{
    public class UnitTest1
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
        public void NegativeAmountOnEntry_ShouldThrowArgumentException()
        {
            var moneyWithNegativeAmount = new Money("BRL", -80);
            Assert.Throws<ArgumentException>(() =>
                new Entry("111112-4", Enums.EntryType.Credit, moneyWithNegativeAmount)
            );
        }
    }
}
