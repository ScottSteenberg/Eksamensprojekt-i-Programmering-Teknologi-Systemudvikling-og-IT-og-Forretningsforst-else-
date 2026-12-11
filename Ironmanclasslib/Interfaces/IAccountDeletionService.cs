namespace Ironmanclasslib.Interfaces;

public interface IAccountDeletionService
{
    // Sletter brugerens coach/athlete-data, så AspNetUsers-rækken bagefter kan slettes
    void DeleteProfileData(string aspNetUserId);
}
