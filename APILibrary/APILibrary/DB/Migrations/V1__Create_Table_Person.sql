CREATE TABLE dbo.person(
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[first_name] varchar(80) NOT NULL,
	[last_name] varchar(80) NOT NULL,
	[address] varchar(200) NOT NULL,
	[gender] varchar(9) NOT NULL,
PRIMARY KEY([id]))