USE IronmanDB;


GO
CREATE TABLE [dbo].[Coach] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [AspNetUserId] NVARCHAR (450) NOT NULL,
    [Name]         NVARCHAR (50)  NOT NULL,
    [Age]          INT            NULL,
    [LocationArea] NVARCHAR (50)  NULL,
    CONSTRAINT [PK_Coach] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
ALTER TABLE [dbo].[Coach] WITH CHECK
    ADD CONSTRAINT [FK_AspNetUserId_To_AspNetUsers] FOREIGN KEY ([AspNetUserId]) REFERENCES [dbo].[AspNetUsers] ([Id]);


GO
ALTER TABLE [dbo].[Coach] CHECK CONSTRAINT [FK_AspNetUserId_To_AspNetUsers];


GO
CREATE TABLE [dbo].[Offer] (
    [Id]    INT            IDENTITY (1, 1) NOT NULL,
    [Type]  NVARCHAR (50)  NOT NULL,
    [Price] INT            NOT NULL,
    [Info]  NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_Offer] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE TABLE [dbo].[CoachProfile] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [CoachId]      INT            NOT NULL,
    [OfferId]      INT            NOT NULL,
    [ImagePath]    NVARCHAR (MAX) NULL,
    [LogoPath]     NVARCHAR (MAX) NULL,
    [InfoText]     NVARCHAR (MAX) NULL,
    [ContactInfo]  NVARCHAR (MAX) NULL,
    [Testimonials] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CoachProfile] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
ALTER TABLE [dbo].[CoachProfile] WITH CHECK
    ADD CONSTRAINT [FK_CoachId_To_Coach] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coach] ([Id]);


GO
ALTER TABLE [dbo].[CoachProfile] CHECK CONSTRAINT [FK_CoachId_To_Coach];