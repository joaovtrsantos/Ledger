using Ledger.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;

namespace Ledger.Infrastructure.Tests
{
    public class TestInfrastructure
    {
        [Fact]
        public async Task TestInsertEventsInWrongOrder_ShouldReturnEventsInWrongOrderToo()
        {
            var streamId = Guid.NewGuid();
            var eventStore = await CreateEventStore();

            var eventRecord = new EventRecord(streamId, 1, "AccountCreated", """{"amount":100,"currency":"BRL"}""", DateTime.Now);
            var eventRecord2 = new EventRecord(streamId, 2, "DepositFinished", """{"amount":100,"currency":"BRL"}""", DateTime.Now);

            await eventStore.AppendAsync(eventRecord2);
            await eventStore.AppendAsync(eventRecord);

            var eventRecords = await eventStore.ReadStreamAsync(streamId);
            Assert.Equal(1, eventRecords.First().Version);
            Assert.Equal(2, eventRecords[1].Version);
        }


        private static async Task<EventStore> CreateEventStore()
        {
            var configuration = new ConfigurationBuilder().AddUserSecrets<TestInfrastructure>().Build();
            var connectionString = configuration.GetConnectionString("Ledger")
                ?? throw new InvalidOperationException("Connection string 'Ledger' not found.");

            return new EventStore(connectionString);
        }
    }
}