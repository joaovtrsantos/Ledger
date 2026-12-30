CREATE TABLE Events
(
	StreamId uniqueidentifier NOT NULL,
	Version int NOT NULL,
	EventType varchar(100) NOT NULL,
	Data nvarchar(max) NOT NULL,
	OccurredAt datetime2 NOT NULL,
	CONSTRAINT PK_Events PRIMARY KEY (StreamId, Version),
	CONSTRAINT CK_Events_Data CHECK (ISJSON(Data) = 1)
)


