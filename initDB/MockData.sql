USE IronmanDB;


GO
SET NOCOUNT ON;

SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
    BEGIN
        THROW 50000, 'Run the Identity migrations and CreateTables.sql before MockData.sql.', 1;
    END

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @UserSeed TABLE (
        [Id]       NVARCHAR (450) NOT NULL PRIMARY KEY,
        [UserName] NVARCHAR (256) NOT NULL,
        [Email]    NVARCHAR (256) NOT NULL);
    INSERT  INTO @UserSeed (
        [Id],
        [UserName],
        [Email]
    )
    VALUES                 (N'mock-athlete-alma', N'mock.athlete.alma', N'alma@example.test'),
                           (N'mock-athlete-noah', N'mock.athlete.noah', N'noah@example.test'),
                           (N'mock-athlete-freja', N'mock.athlete.freja', N'freja@example.test'),
                           (N'mock-coach-maja', N'mock.coach.maja', N'maja@example.test'),
                           (N'mock-coach-emil', N'mock.coach.emil', N'emil@example.test'),
                           (N'mock-coach-sofie', N'mock.coach.sofie', N'sofie@example.test'),
                           (N'mock-coach-jonas', N'mock.coach.jonas', N'jonas@example.test');
    INSERT INTO dbo.AspNetUsers (
        [Id],
        [UserName],
        [NormalizedUserName],
        [Email],
        [NormalizedEmail],
        [EmailConfirmed],
        [PhoneNumberConfirmed],
        [TwoFactorEnabled],
        [LockoutEnabled],
        [AccessFailedCount]
    )
    SELECT seed.[Id],
           seed.[UserName],
           UPPER(seed.[UserName]),
           seed.[Email],
           UPPER(seed.[Email]),
           0,
           0,
           0,
           1,
           0
    FROM   @UserSeed AS seed
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.AspNetUsers AS existing
                       WHERE  existing.[Id] = seed.[Id]);
    -- These mock Identity rows have no password hashes and are not sign-in accounts.
    DECLARE @AthleteSeed TABLE (
        [UserId] NVARCHAR (450) NOT NULL PRIMARY KEY,
        [Name]   NVARCHAR (50)  NOT NULL);
    INSERT  INTO @AthleteSeed (
        [UserId],
        [Name]
    )
    VALUES                    (N'mock-athlete-alma', N'Alma Jensen'),
                              (N'mock-athlete-noah', N'Noah Mikkelsen'),
                              (N'mock-athlete-freja', N'Freja Larsen');
    INSERT INTO dbo.Athlete (
        [AspNetUserId],
        [Name]
    )
    SELECT seed.[UserId],
           seed.[Name]
    FROM   @AthleteSeed AS seed
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.Athlete AS existing
                       WHERE  existing.[AspNetUserId] = seed.[UserId]);
    DECLARE @CoachSeed TABLE (
        [UserId]       NVARCHAR (450) NOT NULL PRIMARY KEY,
        [Name]         NVARCHAR (50)  NOT NULL,
        [Age]          INT            NOT NULL,
        [LocationArea] NVARCHAR (50)  NOT NULL);
    INSERT  INTO @CoachSeed (
        [UserId],
        [Name],
        [Age],
        [LocationArea]
    )
    VALUES                  (N'mock-coach-maja', N'Maja Holm', 34, N'Copenhagen'),
                            (N'mock-coach-emil', N'Emil Vester', 41, N'Aarhus'),
                            (N'mock-coach-sofie', N'Sofie Lund', 29, N'Odense'),
                            (N'mock-coach-jonas', N'Jonas Berg', 37, N'Aalborg');
    INSERT INTO dbo.Coach (
        [AspNetUserId],
        [Name],
        [Age],
        [LocationArea]
    )
    SELECT seed.[UserId],
           seed.[Name],
           seed.[Age],
           seed.[LocationArea]
    FROM   @CoachSeed AS seed
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.Coach AS existing
                       WHERE  existing.[AspNetUserId] = seed.[UserId]);
    DECLARE @OfferSeed TABLE (
        [CoachUserId] NVARCHAR (450) NOT NULL,
        [Type]        NVARCHAR (50)  NOT NULL,
        [Price]       INT            NOT NULL,
        [Duration]    NVARCHAR (50)  NOT NULL,
        [Info]        NVARCHAR (MAX) NOT NULL,
        PRIMARY KEY ([CoachUserId], [Type]));
    INSERT  INTO @OfferSeed (
        [CoachUserId],
        [Type],
        [Price],
        [Duration],
        [Info]
    )
    VALUES                  (N'mock-coach-maja', N'Ironman', 600, N'Hour', N'One-hour swim, bike, and run coaching session with race-specific guidance.'),
                            (N'mock-coach-emil', N'Triathlon', 500, N'Hour', N'One-hour triathlon coaching session focused on pacing and race preparation.'),
                            (N'mock-coach-sofie', N'Swimming', 450, N'Hour', N'One-hour swim technique session focused on form and efficiency.'),
                            (N'mock-coach-jonas', N'Cycling', 550, N'Hour', N'One-hour cycling coaching session with structured training guidance.');
    UPDATE offer
    SET    offer.[Type] = seed.[Type],
           offer.[Price] = seed.[Price],
           offer.[Duration] = seed.[Duration],
           offer.[Info] = seed.[Info]
    FROM   dbo.Offer AS offer
           INNER JOIN dbo.Coach AS coach
           ON coach.[Id] = offer.[CoachId]
           INNER JOIN @OfferSeed AS seed
           ON seed.[CoachUserId] = coach.[AspNetUserId]
    WHERE  offer.[Type] IN (N'Ironman coaching', N'Race preparation', N'Swim technique', N'Cycling coaching',
                            N'Ironman', N'Triathlon', N'Swimming', N'Cycling');
    INSERT INTO dbo.Offer (
        [CoachId],
        [Type],
        [Price],
        [Duration],
        [Info]
    )
    SELECT coach.[Id],
           seed.[Type],
           seed.[Price],
           seed.[Duration],
           seed.[Info]
    FROM   @OfferSeed AS seed
           INNER JOIN
           dbo.Coach AS coach
           ON coach.[AspNetUserId] = seed.[CoachUserId]
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.Offer AS existing
                       WHERE  existing.[CoachId] = coach.[Id]
                              AND existing.[Type] = seed.[Type]);
    DECLARE @ProfileSeed TABLE (
        [CoachUserId]  NVARCHAR (450) NOT NULL PRIMARY KEY,
        [InfoText]     NVARCHAR (MAX) NOT NULL,
        [ContactInfo]  NVARCHAR (500) NOT NULL,
        [Website]      NVARCHAR (MAX) NOT NULL);
    INSERT  INTO @ProfileSeed (
        [CoachUserId],
        [InfoText],
        [ContactInfo],
        [Website]
    )
    VALUES                    (N'mock-coach-maja', N'I help athletes build balanced training habits across all three disciplines, with a plan that fits around everyday life.', N'maja@example.test', N'https://www.ironman.com'),
                              (N'mock-coach-emil', N'Long-course coach specializing in steady progress, thoughtful pacing, and confident race-day execution.', N'emil@example.test', N'https://www.trainingpeaks.com'),
                              (N'mock-coach-sofie', N'Swim coach helping triathletes improve technique and feel more relaxed in open water.', N'sofie@example.test', N'https://www.triathlon.org'),
                              (N'mock-coach-jonas', N'Cycling-focused coaching for athletes who want to get stronger while keeping training sustainable.', N'jonas@example.test', N'https://www.strava.com');
    INSERT INTO dbo.CoachProfile (
        [CoachId],
        [InfoText],
        [ContactInfo],
        [Website]
    )
    SELECT coach.[Id],
           seed.[InfoText],
           seed.[ContactInfo],
           seed.[Website]
    FROM   @ProfileSeed AS seed
           INNER JOIN
           dbo.Coach AS coach
           ON coach.[AspNetUserId] = seed.[CoachUserId]
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.CoachProfile AS existing
                       WHERE  existing.[CoachId] = coach.[Id]);
    UPDATE profile
    SET    profile.[Website] = seed.[Website]
    FROM   dbo.CoachProfile AS profile
           INNER JOIN dbo.Coach AS coach
           ON coach.[Id] = profile.[CoachId]
           INNER JOIN @ProfileSeed AS seed
           ON seed.[CoachUserId] = coach.[AspNetUserId];
    DECLARE @SavedCoachSeed TABLE (
        [AthleteUserId] NVARCHAR (450) NOT NULL,
        [CoachUserId]   NVARCHAR (450) NOT NULL,
        PRIMARY KEY ([AthleteUserId], [CoachUserId]));
    INSERT  INTO @SavedCoachSeed (
        [AthleteUserId],
        [CoachUserId]
    )
    VALUES                       (N'mock-athlete-alma', N'mock-coach-maja'),
                                 (N'mock-athlete-alma', N'mock-coach-sofie'),
                                 (N'mock-athlete-noah', N'mock-coach-emil'),
                                 (N'mock-athlete-freja', N'mock-coach-jonas');
    INSERT INTO dbo.SavedCoaches (
        [AthleteId],
        [CoachId]
    )
    SELECT athlete.[Id],
           coach.[Id]
    FROM   @SavedCoachSeed AS seed
           INNER JOIN
           dbo.Athlete AS athlete
           ON athlete.[AspNetUserId] = seed.[AthleteUserId]
           INNER JOIN
           dbo.Coach AS coach
           ON coach.[AspNetUserId] = seed.[CoachUserId]
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.SavedCoaches AS existing
                       WHERE  existing.[AthleteId] = athlete.[Id]
                              AND existing.[CoachId] = coach.[Id]);
    DECLARE @ReviewSeed TABLE (
        [AthleteUserId] NVARCHAR (450) NOT NULL,
        [CoachUserId]   NVARCHAR (450) NOT NULL,
        [Rating]        INT            NOT NULL,
        [ReviewTitle]   NVARCHAR (50)  NOT NULL,
        [ReviewText]    NVARCHAR (MAX) NOT NULL,
        PRIMARY KEY ([AthleteUserId], [CoachUserId]));
    INSERT  INTO @ReviewSeed (
        [AthleteUserId],
        [CoachUserId],
        [Rating],
        [ReviewTitle],
        [ReviewText]
    )
    VALUES                   (N'mock-athlete-alma', N'mock-coach-maja', 5, N'Great all-round plan', N'The training plan was structured, encouraging, and easy to follow.'),
                             (N'mock-athlete-noah', N'mock-coach-emil', 4, N'Helpful race prep', N'The pacing advice helped me feel more confident about race day.'),
                             (N'mock-athlete-freja', N'mock-coach-jonas', 5, N'Stronger on the bike', N'The sessions were clear and helped me make steady progress.');
    INSERT INTO dbo.Review (
        [AthleteId],
        [CoachId],
        [Rating],
        [ReviewTitle],
        [ReviewText]
    )
    SELECT athlete.[Id],
           coach.[Id],
           seed.[Rating],
           seed.[ReviewTitle],
           seed.[ReviewText]
    FROM   @ReviewSeed AS seed
           INNER JOIN
           dbo.Athlete AS athlete
           ON athlete.[AspNetUserId] = seed.[AthleteUserId]
           INNER JOIN
           dbo.Coach AS coach
           ON coach.[AspNetUserId] = seed.[CoachUserId]
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.Review AS existing
                       WHERE  existing.[AthleteId] = athlete.[Id]
                              AND existing.[CoachId] = coach.[Id]);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK;
        END;
    THROW;
END CATCH