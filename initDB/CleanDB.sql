USE IronmanDB;
GO

-- Destructively removes application and Identity data while preserving the schema
-- and EF migration history. Run only when you intend to empty this database.
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DELETE FROM dbo.Review;
    DELETE FROM dbo.SavedCoaches;
    DELETE FROM dbo.Offer;
    DELETE FROM dbo.CoachProfile;
    DELETE FROM dbo.Athlete;
    DELETE FROM dbo.Coach;

    DELETE FROM dbo.AspNetRoleClaims;
    DELETE FROM dbo.AspNetUserClaims;
    DELETE FROM dbo.AspNetUserLogins;
    DELETE FROM dbo.AspNetUserRoles;
    DELETE FROM dbo.AspNetUserTokens;
    DELETE FROM dbo.AspNetRoles;
    DELETE FROM dbo.AspNetUsers;

    DBCC CHECKIDENT (N'dbo.Review', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.CoachProfile', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.Offer', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.Athlete', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.Coach', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.AspNetRoleClaims', RESEED, 0);
    DBCC CHECKIDENT (N'dbo.AspNetUserClaims', RESEED, 0);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO
