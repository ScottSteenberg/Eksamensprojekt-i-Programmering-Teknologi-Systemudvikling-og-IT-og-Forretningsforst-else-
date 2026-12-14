namespace IronmanApp.Services;

public interface IImageUploadService
{
    public List<string> ValidateImageFile(IFormFile? uploadedFile, string fileDescription);
    public Task<string?> SaveImageAsync(IFormFile? uploadedFile, string folderName);
}
