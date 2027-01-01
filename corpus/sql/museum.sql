USE [master]
GO
/****** Object:  Database [Museum]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE DATABASE [Museum]
 CONTAINMENT = NONE
 ON  PRIMARY
( NAME = N'Museum', FILENAME = N'C:\Data\Museum.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON
( NAME = N'Museum_log', FILENAME = N'C:\Data\' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [Museum] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [Museum].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [Museum] SET ANSI_NULL_DEFAULT OFF
GO
USE [Museum]
GO
/****** Object:  Schema [loans]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE SCHEMA [loans]
GO
/****** Object:  UserDefinedDataType [dbo].[Code]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE TYPE [dbo].[Code] FROM [nvarchar](20) NOT NULL
GO
/****** Object:  UserDefinedTableType [dbo].[CodeList]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE TYPE [dbo].[CodeList] AS TABLE(
	[Code] [nvarchar](20) NOT NULL,
	PRIMARY KEY CLUSTERED
(
	[Code] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO
/****** Object:  UserDefinedFunction [dbo].[RoomName]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[RoomName](@id int)
RETURNS nvarchar(100)
AS
BEGIN
	-- It's the room's name; or nothing
	DECLARE @name nvarchar(100);
	SELECT @name = CASE WHEN [Name] = N'' THEN N'[none]' ELSE [Name] END FROM [dbo].[Room] WHERE [Id] = @id;
	RETURN @name;
END
GO
/****** Object:  Table [dbo].[Room]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Room](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Floor] [smallint] NOT NULL,
	[Height ]] in m] [decimal](5, 2) NULL,
 CONSTRAINT [PK_Room] PRIMARY KEY CLUSTERED
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Room_Name] UNIQUE NONCLUSTERED
(
	[Floor] ASC,
	[Name] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Exhibit]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Exhibit](
	[Id] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
	[Code] [dbo].[Code] NOT NULL,
	[RoomId] [int] NULL,
	[Title] [nvarchar](max) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Value] [money] NULL,
	[Insured]  AS ([Value]*(1.1)) PERSISTED,
	[Label]  AS (case when [Title]='' then 'none; yet' else [Title] end),
	[ValidFrom] [datetime2](7) GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo] [datetime2](7) GENERATED ALWAYS AS ROW END NOT NULL,
 CONSTRAINT [PK_Exhibit] PRIMARY KEY CLUSTERED
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
WITH
(
SYSTEM_VERSIONING = ON (HISTORY_TABLE = [dbo].[ExhibitHistory])
)
GO
/****** Object:  View [dbo].[OnShow]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[OnShow]
AS
SELECT e.[Id], r.[Name]
FROM [dbo].[Exhibit] e
INNER JOIN [dbo].[Room] r ON r.[Id] = e.[RoomId]
GO
/****** Object:  Table [loans].[Loan]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [loans].[Loan](
	[ExhibitId] [uniqueidentifier] NOT NULL,
	[Start] [date] NOT NULL,
	[Borrower] [varchar](80) NULL,
	[Insurance] [xml] NULL,
 CONSTRAINT [PK_Loan] PRIMARY KEY NONCLUSTERED
(
	[ExhibitId] ASC,
	[Start] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Guide]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Guide](
	[Id] [int] NOT NULL,
	[RoomId] [int] NULL,
	[Since] [datetime] NOT NULL
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Room] ON

INSERT [dbo].[Room] ([Id], [Name], [Floor], [Height ]] in m]) VALUES (1, N'The King''s hall; east', 0, CAST(6.50 AS Decimal(5, 2)))
INSERT [dbo].[Room] ([Id], [Name], [Floor], [Height ]] in m]) VALUES (2, N'Path C:\', 1, NULL)
INSERT [dbo].[Room] ([Id], [Name], [Floor], [Height ]] in m]) VALUES (3, N'/* open
GO
CREATE TABLE [Fake]([Id] [int])', 1, NULL)
SET IDENTITY_INSERT [dbo].[Room] OFF
GO
INSERT [dbo].[Guide] ([Id], [RoomId], [Since]) VALUES (1, 1, CAST(N'2026-05-01T00:00:00.000' AS DateTime))
GO
/****** Object:  Index [IX_Guide_Id]    Script Date: 1/1/2027 10:15:02 AM ******/
ALTER TABLE [dbo].[Guide] ADD  CONSTRAINT [PK_Guide] PRIMARY KEY NONCLUSTERED
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UX_Exhibit_Code]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Exhibit_Code] ON [dbo].[Exhibit]
(
	[Code] ASC
)
INCLUDE([RoomId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_Guide_Room]    Script Date: 1/1/2027 10:15:02 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Guide_Room] ON [dbo].[Guide]
(
	[RoomId] ASC
)
WHERE ([RoomId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Exhibit] ADD  CONSTRAINT [DF_Exhibit_Id]  DEFAULT (newsequentialid()) FOR [Id]
GO
ALTER TABLE [dbo].[Guide] ADD  DEFAULT (getdate()) FOR [Since]
GO
ALTER TABLE [dbo].[Exhibit]  WITH CHECK ADD  CONSTRAINT [FK_Exhibit_Room] FOREIGN KEY([RoomId])
REFERENCES [dbo].[Room] ([Id])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[Exhibit] CHECK CONSTRAINT [FK_Exhibit_Room]
GO
ALTER TABLE [dbo].[Guide]  WITH NOCHECK ADD  CONSTRAINT [FK_Guide_Room] FOREIGN KEY([RoomId])
REFERENCES [dbo].[Room] ([Id])
GO
ALTER TABLE [dbo].[Guide] CHECK CONSTRAINT [FK_Guide_Room]
GO
ALTER TABLE [loans].[Loan]  WITH CHECK ADD  CONSTRAINT [FK_Loan_Exhibit] FOREIGN KEY([ExhibitId])
REFERENCES [dbo].[Exhibit] ([Id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [loans].[Loan] CHECK CONSTRAINT [FK_Loan_Exhibit]
GO
ALTER TABLE [dbo].[Exhibit]  WITH CHECK ADD  CONSTRAINT [CK_Exhibit_Value] CHECK  (([Value]>=(0)))
GO
ALTER TABLE [dbo].[Exhibit] CHECK CONSTRAINT [CK_Exhibit_Value]
GO
/****** Object:  StoredProcedure [dbo].[MoveExhibits]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[MoveExhibits] @from int, @to int
AS
BEGIN
	SET NOCOUNT ON;
	/* The moved ones; /* kept for the log */ it's short */
	CREATE TABLE #moved ([Id] uniqueidentifier NOT NULL);
	BEGIN TRY
		BEGIN TRANSACTION;
		UPDATE [dbo].[Exhibit] SET [RoomId] = @to OUTPUT inserted.[Id] INTO #moved WHERE [RoomId] = @from;
		COMMIT;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK;
		THROW;
	END CATCH;
	DROP TABLE #moved;
END
GO
/****** Object:  Trigger [dbo].[GuideAdded]    Script Date: 1/1/2027 10:15:02 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[GuideAdded] ON [dbo].[Guide] AFTER INSERT
AS
IF EXISTS (SELECT 1 FROM inserted WHERE [RoomId] IS NULL)
	PRINT 'A guide; without a room';
SELECT 1;
GO
ALTER TABLE [dbo].[Guide] ENABLE TRIGGER [GuideAdded]
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Who shows; the rooms' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Guide'
GO
USE [master]
GO
ALTER DATABASE [Museum] SET  READ_WRITE
GO
