USE IronmanDB;


GO
CREATE TABLE [dbo].[Coach] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [AspNetUserId] NVARCHAR (450) NOT NULL,
    [Name]         NVARCHAR (50)  NULL,
    [Age]          INT            NULL,
    [LocationArea] NVARCHAR (50)  NULL,
    CONSTRAINT [PK_Coach] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Coach_AspNetUsers_AspNetUserId] FOREIGN KEY ([AspNetUserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);


GO
CREATE TABLE [dbo].[Athlete] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [AspNetUserId] NVARCHAR (450) NOT NULL,
    [Name]         NVARCHAR (50)  NULL,
    CONSTRAINT [PK_Athlete] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Athlete_AspNetUsers_AspNetUserId] FOREIGN KEY ([AspNetUserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
);


GO
CREATE TABLE [dbo].[SavedCoaches] (
    [AthleteId] INT NOT NULL,
    [CoachId]   INT NOT NULL,
    CONSTRAINT [PK_SavedCoaches] PRIMARY KEY CLUSTERED ([AthleteId], [CoachId] ASC),
    CONSTRAINT [UQ_SavedCoaches_Athlete_Coach] UNIQUE ([AthleteId], [CoachId]),
    CONSTRAINT [FK_SavedCoaches_Athlete] FOREIGN KEY ([AthleteId]) REFERENCES [dbo].[Athlete] ([Id]),
    CONSTRAINT [FK_SavedCoaches_Coach] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coach] ([Id])
);


GO
CREATE TABLE [dbo].[Offer] (
    [Id]      INT            IDENTITY (1, 1) NOT NULL,
    [CoachId] INT            NOT NULL,
    [Type]    NVARCHAR (50)  NOT NULL,
    [Price]   INT            NOT NULL,
    [Info]    NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_Offer] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Offer_Coach] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coach] ([Id])
);


GO
CREATE TABLE [dbo].[CoachProfile] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [CoachId]      INT            NOT NULL,
    [OfferId]      INT            NOT NULL,
    [Image]        NVARCHAR (MAX) NULL,
    [Logo]         NVARCHAR (MAX) NULL,
    [InfoText]     NVARCHAR (MAX) NULL,
    [ContactInfo]  NVARCHAR (500) NULL,
    [Testimonials] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CoachProfile] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CoachId_To_Coach] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coach] ([Id])
);


GO
CREATE TABLE [dbo].[Review] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [AthleteId]   INT            NOT NULL,
    [CoachId]     INT            NOT NULL,
    [Rating]      INT            NOT NULL,
    [ReviewTitle] NVARCHAR (50)  NOT NULL,
    [ReviewText]  NVARCHAR (MAX) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  CONSTRAINT [DF_Review_CreatedAt] DEFAULT (SYSUTCDATETIME()) NOT NULL,
    CONSTRAINT [PK_Review] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [CK_Review_Rating] CHECK ([Rating] BETWEEN 1 AND 5),
    CONSTRAINT [UQ_Review_Athlete_Coach] UNIQUE ([AthleteId], [CoachId]),
    CONSTRAINT [FK_Review_Athlete] FOREIGN KEY ([AthleteId]) REFERENCES [dbo].[Athlete] ([Id]),
    CONSTRAINT [FK_Review_Coach] FOREIGN KEY ([CoachId]) REFERENCES [dbo].[Coach] ([Id])
);