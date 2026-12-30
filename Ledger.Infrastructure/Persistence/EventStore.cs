using Dapper;
using Microsoft.Data.SqlClient;

namespace Ledger.Infrastructure.Persistence
{
    public class EventStore
    {
        private readonly string _connectionString = string.Empty;

        public EventStore(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task AppendAsync(EventRecord eventRecord)
        {
            var connection = new SqlConnection(_connectionString);

            using (connection)
            {

                    var sql = @"INSERT INTO Events(StreamId, Version, EventType, Data, OccurredAt)
                                VALUES(@StreamId, @Version, @EventType, @Data, @OccurredAt);";

                    await connection.ExecuteAsync(sql, eventRecord);
            }
        }

        public async Task<List<EventRecord>> ReadStreamAsync(Guid streamId)
        {
            var connection = new SqlConnection(_connectionString);

            using (connection)
            {

                var sql = @"SELECT StreamId, Version, EventType, Data, OccurredAt
                            FROM Events WHERE StreamId = @streamId ORDER BY Version;";

                var result = await connection.QueryAsync<EventRecord>(sql, new { streamId });

                return result.ToList();
            }
        }
    }
}
