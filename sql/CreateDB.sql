CREATE DATABASE IronmanDB;
GO
USE IronmanDB;
GO
-- This script creates the table for coaches:
-- Script was made manually, but I made them with "Script as Create" afterwards, to show how it looks as sql command<3
GO
CREATE TABLE [dbo].[Coaches](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Age] [int] NULL,
	[LocationArea] [nvarchar](50) NULL
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Coaches] ADD  CONSTRAINT [PK_Coaches] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)
GO
-- This script creates the table for coach profiles:
GO
CREATE TABLE [dbo].[CoachProfile](
	[CoachProfileId] [int] IDENTITY(1,1) NOT NULL,
	[CoachId] [int] NOT NULL,
	[Image] [nvarchar](max) NULL,
	[Logo] [nvarchar](max) NULL,
	[InfoText] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[CoachProfile] ADD  CONSTRAINT [PK_CoachProfile] PRIMARY KEY CLUSTERED 
(
	[CoachProfileId] ASC
)
GO
ALTER TABLE [dbo].[CoachProfile]  WITH CHECK ADD  CONSTRAINT [FK_CoachId_To_Coaches] FOREIGN KEY([CoachId])
REFERENCES [dbo].[Coaches] ([Id])
GO
ALTER TABLE [dbo].[CoachProfile] CHECK CONSTRAINT [FK_CoachId_To_Coaches]
GO
