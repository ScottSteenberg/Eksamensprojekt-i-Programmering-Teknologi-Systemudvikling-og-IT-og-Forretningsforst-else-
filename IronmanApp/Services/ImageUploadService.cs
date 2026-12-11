using Microsoft.Extensions.Localization;

namespace IronmanApp.Services;

// Validerer og gemmer uploadede billeder under wwwroot
public class ImageUploadService(
    IWebHostEnvironment webHostEnvironment,
    IStringLocalizer<SharedResource> localizer) : IImageUploadService
{
    private const int MaximumImageFileSizeInMegabytes = 5;
    private const long BytesPerMegabyte = 1024 * 1024;
    private const long MaximumImageFileSize = MaximumImageFileSizeInMegabytes * BytesPerMegabyte;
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
            string invalidTypeMessage = localizer["ImageUpload_InvalidType", fileDescription];
            validationErrors.Add(invalidTypeMessage);
        }

        if (uploadedFile.Length > MaximumImageFileSize)
        {
            string tooLargeMessage = localizer["ImageUpload_TooLarge", fileDescription, MaximumImageFileSizeInMegabytes];
            validationErrors.Add(tooLargeMessage);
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
