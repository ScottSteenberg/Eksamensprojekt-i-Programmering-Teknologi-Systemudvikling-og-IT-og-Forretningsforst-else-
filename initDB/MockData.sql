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
    DECLARE @GeneratedCoachSeed TABLE (
        [UserId]      NVARCHAR (450) NOT NULL PRIMARY KEY,
        [UserName]    NVARCHAR (256) NOT NULL,
        [Email]       NVARCHAR (256) NOT NULL,
        [Name]        NVARCHAR (50)  NOT NULL,
        [Age]         INT            NOT NULL,
        [LocationArea] NVARCHAR (50) NOT NULL,
        [Type]        NVARCHAR (50)  NOT NULL,
        [Price]       INT            NOT NULL,
        [Duration]    NVARCHAR (50)  NOT NULL,
        [OfferInfo]   NVARCHAR (MAX) NOT NULL,
        [ProfileInfo] NVARCHAR (MAX) NOT NULL,
        [Website]     NVARCHAR (MAX) NOT NULL);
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
                           (N'mock-coach-jonas', N'mock.coach.jonas', N'jonas@example.test'),
                           (N'mock-coach-anna', N'mock.coach.anna', N'anna@example.test'),
                           (N'mock-coach-kasper', N'mock.coach.kasper', N'kasper@example.test'),
                           (N'mock-coach-ida', N'mock.coach.ida', N'ida@example.test'),
                           (N'mock-coach-mikkel', N'mock.coach.mikkel', N'mikkel@example.test'),
                           (N'mock-coach-clara', N'mock.coach.clara', N'clara@example.test'),
                           (N'mock-coach-victor', N'mock.coach.victor', N'victor@example.test'),
                           (N'mock-coach-lucas', N'mock.coach.lucas', N'lucas@example.test'),
                           (N'mock-coach-oliver', N'mock.coach.oliver', N'oliver@example.test'),
                           (N'mock-coach-magnus', N'mock.coach.magnus', N'magnus@example.test'),
                           (N'mock-coach-frederik', N'mock.coach.frederik', N'frederik@example.test'),
                           (N'mock-coach-mathias', N'mock.coach.mathias', N'mathias@example.test'),
                           (N'mock-coach-william', N'mock.coach.william', N'william@example.test'),
                           (N'mock-coach-sebastian', N'mock.coach.sebastian', N'sebastian@example.test'),
                           (N'mock-coach-rasmus', N'mock.coach.rasmus', N'rasmus@example.test'),
                           (N'mock-coach-christian', N'mock.coach.christian', N'christian@example.test');
    ;WITH CoachNumbers AS (
        SELECT 1 AS [Number]
        UNION ALL
        SELECT [Number] + 1
        FROM   CoachNumbers
        WHERE  [Number] < 90
    ),
    CoachDetails AS (
        SELECT numbers.[Number],
               CONCAT(N'mock-coach-extra-', RIGHT(N'000' + CONVERT(NVARCHAR (3), numbers.[Number] + 10), 3)) AS [UserId],
               CONCAT(N'mock.coach.extra.', numbers.[Number] + 10) AS [UserName],
               CONCAT(N'coach', numbers.[Number] + 10, N'@example.test') AS [Email],
               CONCAT(names.[FirstName], N' ', names.[LastName]) AS [Name],
               25 + numbers.[Number] % 26 AS [Age],
               CASE numbers.[Number] % 12
                   WHEN 0 THEN N'Copenhagen'
                   WHEN 1 THEN N'Aarhus'
                   WHEN 2 THEN N'Odense'
                   WHEN 3 THEN N'Aalborg'
                   WHEN 4 THEN N'Esbjerg'
                   WHEN 5 THEN N'Randers'
                   WHEN 6 THEN N'Kolding'
                   WHEN 7 THEN N'Vejle'
                   WHEN 8 THEN N'Roskilde'
                   WHEN 9 THEN N'Herning'
                   WHEN 10 THEN N'Horsens'
                   ELSE N'Helsingør'
               END AS [LocationArea],
               CASE numbers.[Number] % 7
                   WHEN 0 THEN N'Swimming'
                   WHEN 1 THEN N'Cycling'
                   WHEN 2 THEN N'Running'
                   WHEN 3 THEN N'Triathlon'
                   WHEN 4 THEN N'Ironman'
                   WHEN 5 THEN N'StrengthTraining'
                   ELSE N'Other'
               END AS [Type],
               350 + numbers.[Number] % 8 * 50 AS [Price],
               CASE numbers.[Number] % 4
                   WHEN 0 THEN N'Hour'
                   WHEN 1 THEN N'Day'
                   WHEN 2 THEN N'Week'
                   ELSE N'Month'
               END AS [Duration],
               CASE numbers.[Number] % 4
                   WHEN 0 THEN N'hourly'
                   WHEN 1 THEN N'daily'
                   WHEN 2 THEN N'weekly'
                   ELSE N'monthly'
               END AS [DurationLabel],
               CASE numbers.[Number] % 5
                   WHEN 0 THEN N'https://www.ironman.com'
                   WHEN 1 THEN N'https://www.trainingpeaks.com'
                   WHEN 2 THEN N'https://www.triathlon.org'
                   WHEN 3 THEN N'https://www.strava.com'
                   ELSE N'https://www.runnersworld.com'
               END AS [Website]
        FROM   CoachNumbers AS numbers
               CROSS APPLY (
                   SELECT CASE (numbers.[Number] - 1) % 10
                              WHEN 0 THEN N'Emma'
                              WHEN 1 THEN N'Oliver'
                              WHEN 2 THEN N'William'
                              WHEN 3 THEN N'Oscar'
                              WHEN 4 THEN N'Elias'
                              WHEN 5 THEN N'Mathilde'
                              WHEN 6 THEN N'Tobias'
                              WHEN 7 THEN N'Benjamin'
                              WHEN 8 THEN N'Julie'
                              ELSE N'Simon'
                          END AS [FirstName],
                          CASE (numbers.[Number] - 1) / 10
                              WHEN 0 THEN N'Lund'
                              WHEN 1 THEN N'Holm'
                              WHEN 2 THEN N'Jensen'
                              WHEN 3 THEN N'Nielsen'
                              WHEN 4 THEN N'Andersen'
                              WHEN 5 THEN N'Kristensen'
                              WHEN 6 THEN N'Madsen'
                              WHEN 7 THEN N'Pedersen'
                              ELSE N'Sørensen'
                          END AS [LastName]
               ) AS names
    )
    INSERT INTO @GeneratedCoachSeed (
        [UserId], [UserName], [Email], [Name], [Age], [LocationArea],
        [Type], [Price], [Duration], [OfferInfo], [ProfileInfo], [Website]
    )
    SELECT [UserId],
           [UserName],
           [Email],
           [Name],
           [Age],
           [LocationArea],
           [Type],
           [Price],
           [Duration],
           CONCAT(N'A ', [DurationLabel], N' coaching offer with personalized guidance, practical training, and a plan tailored to your goals.'),
           CONCAT([Name], N' helps athletes improve with a structured ', LOWER([Type]), N' program tailored to their experience, schedule, and goals.'),
           [Website]
    FROM   CoachDetails
    OPTION (MAXRECURSION 100);
    INSERT INTO @UserSeed ([Id], [UserName], [Email])
    SELECT [UserId], [UserName], [Email]
    FROM   @GeneratedCoachSeed;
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
                            (N'mock-coach-jonas', N'Jonas Berg', 37, N'Aalborg'),
                            (N'mock-coach-anna', N'Anna Nielsen', 32, N'Roskilde'),
                            (N'mock-coach-kasper', N'Kasper Dahl', 39, N'Vejle'),
                            (N'mock-coach-ida', N'Ida Sørensen', 27, N'Esbjerg'),
                            (N'mock-coach-mikkel', N'Mikkel Thomsen', 45, N'Randers'),
                            (N'mock-coach-clara', N'Clara Pedersen', 35, N'Helsingør'),
                            (N'mock-coach-victor', N'Victor Madsen', 30, N'Herning'),
                            (N'mock-coach-lucas', N'Lucas Dahl', 31, N'Esbjerg'),
                            (N'mock-coach-oliver', N'Oliver Krogh', 33, N'Vejle'),
                            (N'mock-coach-magnus', N'Magnus Friis', 28, N'Roskilde'),
                            (N'mock-coach-frederik', N'Frederik Holt', 35, N'Horsens'),
                            (N'mock-coach-mathias', N'Mathias Brandt', 24, N'Silkeborg'),
                            (N'mock-coach-william', N'William Skov', 27, N'Herning'),
                            (N'mock-coach-sebastian', N'Sebastian Lind', 22, N'Kolding'),
                            (N'mock-coach-rasmus', N'Rasmus Rask', 30, N'Randers'),
                            (N'mock-coach-christian', N'Christian Bach', 39, N'Helsingør');
    INSERT INTO @CoachSeed ([UserId], [Name], [Age], [LocationArea])
    SELECT [UserId], [Name], [Age], [LocationArea]
    FROM   @GeneratedCoachSeed;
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
                            (N'mock-coach-jonas', N'Cycling', 550, N'Hour', N'One-hour cycling coaching session with structured training guidance.'),
                            (N'mock-coach-anna', N'Running', 400, N'Hour', N'One-hour running session focused on efficient form, pacing, and injury-aware progress.'),
                            (N'mock-coach-anna', N'StrengthTraining', 900, N'Month', N'Monthly strength plan for runners, including progressive sessions and recovery guidance.'),
                            (N'mock-coach-kasper', N'Cycling', 700, N'Hour', N'One-hour cycling session covering training zones, climbing, and race tactics.'),
                            (N'mock-coach-kasper', N'Triathlon', 3200, N'Week', N'Weekly triathlon plan with coordinated swim, bike, and run sessions.'),
                            (N'mock-coach-ida', N'Swimming', 500, N'Hour', N'One-hour swim coaching for open-water confidence, breathing, and technique.'),
                            (N'mock-coach-ida', N'Triathlon', 2200, N'Week', N'Weekly sprint and Olympic-distance triathlon plan tailored to your schedule.'),
                            (N'mock-coach-mikkel', N'Running', 1500, N'Month', N'Monthly running plan for building endurance and preparing for race day.'),
                            (N'mock-coach-mikkel', N'Ironman', 750, N'Hour', N'One-hour long-course race strategy session for Ironman athletes.'),
                            (N'mock-coach-clara', N'StrengthTraining', 550, N'Hour', N'One-hour strength coaching session focused on safe lifting and athletic conditioning.'),
                            (N'mock-coach-clara', N'Cycling', 2800, N'Week', N'Weekly cycling schedule balancing endurance, intervals, and recovery.'),
                            (N'mock-coach-victor', N'Triathlon', 520, N'Hour', N'One-hour triathlon coaching session with practical race preparation and pacing advice.'),
                            (N'mock-coach-victor', N'Running', 1100, N'Month', N'Monthly running plan that builds speed and endurance through manageable sessions.'),
                            (N'mock-coach-lucas', N'Cycling', 520, N'Hour', N'One-hour bike session with power-based pacing and position tips.'),
                            (N'mock-coach-oliver', N'Ironman', 2400, N'Month', N'Full monthly Ironman plan with weekly check-ins and race-day strategy.'),
                            (N'mock-coach-magnus', N'Cycling', 900, N'Week', N'A week of structured time trial training with an aero position check.'),
                            (N'mock-coach-frederik', N'Triathlon', 650, N'Hour', N'One-hour triathlon session covering transitions, pacing and nutrition.'),
                            (N'mock-coach-mathias', N'Swimming', 400, N'Hour', N'One-hour open water session focused on sighting, drafting and calm starts.'),
                            (N'mock-coach-william', N'Running', 450, N'Hour', N'One-hour run session with technique drills and race-pace intervals.'),
                            (N'mock-coach-sebastian', N'Triathlon', 1500, N'Month', N'Monthly sprint and Olympic distance plan for young and ambitious athletes.'),
                            (N'mock-coach-rasmus', N'StrengthTraining', 600, N'Hour', N'One-hour strength session built to prevent injuries and add power.'),
                            (N'mock-coach-christian', N'Running', 1200, N'Month', N'Monthly marathon and half-marathon plan with weekly feedback.');
    INSERT INTO @OfferSeed ([CoachUserId], [Type], [Price], [Duration], [Info])
    SELECT [UserId], [Type], [Price], [Duration], [OfferInfo]
    FROM   @GeneratedCoachSeed;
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
    WHERE  offer.[Type] = seed.[Type]
           OR (offer.[Type] = N'Ironman coaching' AND seed.[Type] = N'Ironman')
           OR (offer.[Type] = N'Race preparation' AND seed.[Type] = N'Triathlon')
           OR (offer.[Type] = N'Swim technique' AND seed.[Type] = N'Swimming')
           OR (offer.[Type] = N'Cycling coaching' AND seed.[Type] = N'Cycling');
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
        [Website]      NVARCHAR (MAX) NOT NULL,
        [Image]        NVARCHAR (MAX) NULL,
        [Logo]         NVARCHAR (MAX) NULL);
    -- Photos and logos are files in IronmanApp/wwwroot/mockdata.
    -- Most coaches have both, some only one of them, and a few have neither.
    INSERT  INTO @ProfileSeed (
        [CoachUserId],
        [InfoText],
        [ContactInfo],
        [Website],
        [Image],
        [Logo]
    )
    VALUES                    (N'mock-coach-maja', N'I help athletes build balanced training habits across all three disciplines, with a plan that fits around everyday life.', N'maja@example.test', N'https://www.ironman.com', NULL, N'/mockdata/logos/holm-triathlon.svg'),
                              (N'mock-coach-emil', N'Long-course coach specializing in steady progress, thoughtful pacing, and confident race-day execution.', N'emil@example.test', N'https://www.trainingpeaks.com', N'/mockdata/coaches/emil-vester.jpg', N'/mockdata/logos/vester-endurance.svg'),
                              (N'mock-coach-sofie', N'Swim coach helping triathletes improve technique and feel more relaxed in open water.', N'sofie@example.test', N'https://www.triathlon.org', NULL, NULL),
                              (N'mock-coach-jonas', N'Cycling-focused coaching for athletes who want to get stronger while keeping training sustainable.', N'jonas@example.test', N'https://www.strava.com', N'/mockdata/coaches/jonas-berg.jpg', N'/mockdata/logos/berg-cycling.svg'),
                              (N'mock-coach-anna', N'Running coach helping new and experienced runners build consistency, improve form, and prepare for their next goal.', N'anna@example.test', N'https://www.runnersworld.com', N'/mockdata/coaches/rasmus-rask.jpg', N'/mockdata/logos/brandt-swim.svg'),
                              (N'mock-coach-kasper', N'Cycling and triathlon coach focused on practical training, sustainable progression, and confident race execution.', N'kasper@example.test', N'https://www.trainingpeaks.com', N'/mockdata/coaches/oliver-krogh.jpg', N'/mockdata/logos/friis-aero.svg'),
                              (N'mock-coach-ida', N'Swim and triathlon coach specializing in relaxed open-water technique and balanced training plans.', N'ida@example.test', N'https://www.triathlon.org', NULL, NULL),
                              (N'mock-coach-mikkel', N'Endurance coach supporting runners and long-course athletes with structured plans and clear race strategies.', N'mikkel@example.test', N'https://www.ironman.com', N'/mockdata/coaches/william-skov.jpg', N'/mockdata/logos/krogh-performance.svg'),
                              (N'mock-coach-clara', N'Strength and cycling coach helping athletes develop durable fitness with effective sessions and recovery.', N'clara@example.test', N'https://www.strava.com', N'/mockdata/coaches/mathias-brandt.jpg', NULL),
                              (N'mock-coach-victor', N'Triathlon coach helping busy athletes improve speed and endurance with focused, flexible training.', N'victor@example.test', N'https://www.trainingpeaks.com', N'/mockdata/coaches/sebastian-lind.jpg', N'/mockdata/logos/dahl-tri.svg'),
                              (N'mock-coach-lucas', N'Former elite cyclist who helps triathletes ride stronger and save their legs for the run.', N'lucas@example.test', N'https://www.zwift.com', N'/mockdata/coaches/lucas-dahl.jpg', N'/mockdata/logos/dahl-tri.svg'),
                              (N'mock-coach-oliver', N'Ironman finisher many times over. I build long-distance plans that get you to the finish line strong.', N'oliver@example.test', N'https://www.ironman.com', N'/mockdata/coaches/oliver-krogh.jpg', N'/mockdata/logos/krogh-performance.svg'),
                              (N'mock-coach-magnus', N'Time trial specialist focused on aerodynamics, pacing and getting the most out of every watt.', N'magnus@example.test', N'https://www.trainingpeaks.com', N'/mockdata/coaches/magnus-friis.jpg', N'/mockdata/logos/friis-aero.svg'),
                              (N'mock-coach-frederik', N'Endurance coach for busy athletes who want a sustainable plan around work and family.', N'frederik@example.test', N'https://www.triathlon.org', N'/mockdata/coaches/frederik-holt.jpg', N'/mockdata/logos/holt-endurance.svg'),
                              (N'mock-coach-mathias', N'Open water swim coach who helps triathletes feel confident from the very first stroke.', N'mathias@example.test', N'https://www.swimsmooth.com', N'/mockdata/coaches/mathias-brandt.jpg', N'/mockdata/logos/brandt-swim.svg'),
                              (N'mock-coach-william', N'Run coach who helps triathletes hold their pace off the bike.', N'william@example.test', N'https://www.strava.com', N'/mockdata/coaches/william-skov.jpg', NULL),
                              (N'mock-coach-sebastian', N'Young triathlete and coach specializing in short-distance racing and fast transitions.', N'sebastian@example.test', N'https://www.triathlon.org', N'/mockdata/coaches/sebastian-lind.jpg', NULL),
                              (N'mock-coach-rasmus', N'Strength and conditioning coach for endurance athletes. Stronger body, fewer injuries.', N'rasmus@example.test', N'https://www.trainingpeaks.com', N'/mockdata/coaches/rasmus-rask.jpg', NULL),
                              (N'mock-coach-christian', N'Marathon runner and coach. I help triathletes build a run that lasts the whole race.', N'christian@example.test', N'https://www.strava.com', N'/mockdata/coaches/frederik-holt.jpg', N'/mockdata/logos/bach-run-club.svg');
    -- The generated coaches reuse the same photos and logos, taking turns through them.
    -- Every fifth coach has a photo but no logo, and every 22nd has neither.
    DECLARE @MockPhoto TABLE (
        [Slot] INT            NOT NULL PRIMARY KEY,
        [Path] NVARCHAR (200) NOT NULL);
    INSERT INTO @MockPhoto ([Slot], [Path])
    VALUES (0, N'/mockdata/coaches/emil-vester.jpg'),
           (1, N'/mockdata/coaches/jonas-berg.jpg'),
           (2, N'/mockdata/coaches/lucas-dahl.jpg'),
           (3, N'/mockdata/coaches/oliver-krogh.jpg'),
           (4, N'/mockdata/coaches/magnus-friis.jpg'),
           (5, N'/mockdata/coaches/frederik-holt.jpg'),
           (6, N'/mockdata/coaches/mathias-brandt.jpg'),
           (7, N'/mockdata/coaches/william-skov.jpg'),
           (8, N'/mockdata/coaches/sebastian-lind.jpg'),
           (9, N'/mockdata/coaches/rasmus-rask.jpg');
    DECLARE @MockLogo TABLE (
        [Slot] INT            NOT NULL PRIMARY KEY,
        [Path] NVARCHAR (200) NOT NULL);
    INSERT INTO @MockLogo ([Slot], [Path])
    VALUES (0, N'/mockdata/logos/vester-endurance.svg'),
           (1, N'/mockdata/logos/berg-cycling.svg'),
           (2, N'/mockdata/logos/dahl-tri.svg'),
           (3, N'/mockdata/logos/krogh-performance.svg'),
           (4, N'/mockdata/logos/friis-aero.svg'),
           (5, N'/mockdata/logos/holt-endurance.svg'),
           (6, N'/mockdata/logos/brandt-swim.svg'),
           (7, N'/mockdata/logos/holm-triathlon.svg'),
           (8, N'/mockdata/logos/bach-run-club.svg');
    INSERT INTO @ProfileSeed ([CoachUserId], [InfoText], [ContactInfo], [Website], [Image], [Logo])
    SELECT generated.[UserId],
           generated.[ProfileInfo],
           generated.[Email],
           generated.[Website],
           photo.[Path],
           logo.[Path]
    FROM   @GeneratedCoachSeed AS generated
           -- The coach's number (1-90) is the last part of the user id (011-100)
           CROSS APPLY (SELECT CONVERT (INT, RIGHT(generated.[UserId], 3)) - 10 AS [Number]) AS coachNumber
           LEFT OUTER JOIN @MockPhoto AS photo
           ON photo.[Slot] = coachNumber.[Number] % 10
              AND coachNumber.[Number] % 22 <> 0
           LEFT OUTER JOIN @MockLogo AS logo
           ON logo.[Slot] = coachNumber.[Number] % 9
              AND coachNumber.[Number] % 22 <> 0
              AND coachNumber.[Number] % 5 <> 3;
    INSERT INTO dbo.CoachProfile (
        [CoachId],
        [InfoText],
        [ContactInfo],
        [Website],
        [Image],
        [Logo]
    )
    SELECT coach.[Id],
           seed.[InfoText],
           seed.[ContactInfo],
           seed.[Website],
           seed.[Image],
           seed.[Logo]
    FROM   @ProfileSeed AS seed
           INNER JOIN
           dbo.Coach AS coach
           ON coach.[AspNetUserId] = seed.[CoachUserId]
    WHERE  NOT EXISTS (SELECT 1
                       FROM   dbo.CoachProfile AS existing
                       WHERE  existing.[CoachId] = coach.[Id]);
    UPDATE profile
    SET    profile.[Website] = seed.[Website],
           profile.[Image] = seed.[Image],
           profile.[Logo] = seed.[Logo]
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