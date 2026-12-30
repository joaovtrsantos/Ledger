namespace Ledger.Infrastructure.Persistence
{
    public class EventRecord
    {
        public Guid StreamId { get; }
        public int Version { get; }
        public string EventType { get; }
        public string Data { get; }
        public DateTime OccurredAt { get; }

        public EventRecord(Guid streamId, int version, string eventType, string data, DateTime occurredAt)
        {
            StreamId = streamId;
            Version = version;
            EventType = eventType;
            Data = data;
            OccurredAt = occurredAt;
        }
    }
}
