IF OBJECT_ID(N'dbo.WorkflowRecords', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WorkflowRecords]
    (
        [WorkflowId] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        [WorkflowType] INT NOT NULL,
        [Status] INT NOT NULL,
        [CreatedAt] DATETIMEOFFSET(7) NOT NULL,
        [CompletedAt] DATETIMEOFFSET(7) NULL,
        [CorrelationId] NVARCHAR(128) NOT NULL,
        [SourceSystem] NVARCHAR(64) NOT NULL,
        [Message] NVARCHAR(4000) NOT NULL,
        [OutputsJson] NVARCHAR(MAX) NOT NULL,
        [UpdatedAt] DATETIMEOFFSET(7) NOT NULL
    );

    CREATE INDEX [IX_WorkflowRecords_CorrelationId] ON [dbo].[WorkflowRecords]([CorrelationId]);
    CREATE INDEX [IX_WorkflowRecords_CreatedAt] ON [dbo].[WorkflowRecords]([CreatedAt] DESC);
END;
GO
