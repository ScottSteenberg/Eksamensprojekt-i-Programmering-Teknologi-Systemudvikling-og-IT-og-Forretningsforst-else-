CREATE DATABASE IronmanDB;


GO
USE IronmanDB;


GO
-- This script creates the table for coaches:
-- Script was made manually, but I made them with "Script as Create" afterwards, to show how it looks as sql command<3
CREATE TABLE [dbo].[Coaches] (
	[Id]			INT				IDENTITY (1, 1) NOT NULL,
	[Name]			NVARCHAR (50)	NOT NULL,
	[Age]			INT				NULL,
	[LocationArea]	NVARCHAR (50)	NULL,
	[UserId]		NVARCHAR (450)	NULL
) ON [PRIMARY];


GO
ALTER TABLE [dbo].[Coaches]
	ADD CONSTRAINT [PK_Coaches] PRIMARY KEY CLUSTERED ([Id] ASC);


GO
-- This script creates the table for coach profiles:
CREATE TABLE [dbo].[CoachProfile] (
	[CoachProfileId]	INT				IDENTITY (1, 1) NOT NULL,
	[CoachId]			INT				NOT NULL,
	[Image]				NVARCHAR (MAX)	NULL,
	[Logo]				NVARCHAR (MAX)	NULL,
	[InfoText]			NVARCHAR (MAX)	NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];


GO
ALTER TABLE [dbo].[CoachProfile]
	ADD CONSTRAINT [PK_CoachProfile] PRIMARY KEY CLUSTERED ([CoachProfileId] ASC);


GO
ALTER TABLE [dbo].[CoachProfile] WITH CHECK
	ADD CONSTRAINT [FK_CoachId_To_Coaches] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coaches] ([Id]);


GO
ALTER TABLE [dbo].[CoachProfile] CHECK CONSTRAINT [FK_CoachId_To_Coaches];