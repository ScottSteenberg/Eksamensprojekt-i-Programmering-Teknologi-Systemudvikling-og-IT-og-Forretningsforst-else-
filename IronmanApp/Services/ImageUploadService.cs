namespace IronmanApp.Services;

// Validerer og gemmer uploadede billeder under wwwroot
public class ImageUploadService(IWebHostEnvironment webHostEnvironment) : IImageUploadService
{
    private const long MaximumImageFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".gif",
        ".webp"
    };

    public List<string> ValidateImageFile(IFormFile? uploadedFile, string fileDescription)
    {
        List<string> validationErrors = new List<string>();

        if (uploadedFile == null || uploadedFile.Length == 0)
        {
            return validationErrors;
        }

        string fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
        bool extensionIsAllowed = Array.Exists(AllowedImageExtensions, extension => extension == fileExtension);
        if (!extensionIsAllowed)
        {
            validationErrors.Add($"{fileDescription} must be a JPG, PNG, GIF, or WEBP image.");
        }

        if (uploadedFile.Length > MaximumImageFileSize)
        {
            validationErrors.Add($"{fileDescription} must be 5 MB or smaller.");
        }

        return validationErrors;
    }

    public async Task<string?> SaveImageAsync(IFormFile? uploadedFile, string folderName)
    {
        if (uploadedFile == null || uploadedFile.Length == 0)
        {
            return null;
        }

        string fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
        string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        string uploadDirectory = Path.Combine(webHostEnvironment.WebRootPath, folderName);
        Directory.CreateDirectory(uploadDirectory);

        string filePath = Path.Combine(uploadDirectory, uniqueFileName);
        using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
        {
            await uploadedFile.CopyToAsync(fileStream);
        }

        return $"/{folderName}/{uniqueFileName}";
    }
}
