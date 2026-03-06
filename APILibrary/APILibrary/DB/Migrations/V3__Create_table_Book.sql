CREATE TABLE dbo.book (
    [id] BIGINT IDENTITY(1,1) NOT NULL,
    [name_author] VARCHAR(200) NOT NULL,
    [launch_date] DATETIME2 NOT NULL,
    [price] DECIMAL(18,2) NOT NULL,
    [title] VARCHAR(300) NOT NULL,
    [category] VARCHAR(150) NOT NULL,
    PRIMARY KEY ([id])
)