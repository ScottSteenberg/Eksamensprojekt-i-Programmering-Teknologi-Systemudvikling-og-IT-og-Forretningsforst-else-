using IronmanApp.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

namespace UnitTests;

public class ImageUploadServiceTests : IDisposable
{
    private readonly string _webRootPath = Path.Combine(Path.GetTempPath(), "ironman-tests", Guid.NewGuid().ToString("N"));

    private ImageUploadService CreateService()
    {
        var webHostEnvironment = new TestWebHostEnvironment(_webRootPath);
        return new ImageUploadService(webHostEnvironment, new FakeStringLocalizer());
    }

    private static IFormFile CreateFormFile(string fileName, long lengthInBytes)
    {
        var stream = new MemoryStream(new byte[] { 1, 2, 3 });
        return new FormFile(stream, baseStreamOffset: 0, length: lengthInBytes, name: "file", fileName: fileName);
    }

    [Fact]
    public void ValidateImageFile_WithNoFile_ReturnsNoErrors()
    {
        var service = CreateService();

        var errors = service.ValidateImageFile(uploadedFile: null, fileDescription: "Profile image");

        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateImageFile_WithEmptyFile_ReturnsNoErrors()
    {
        var service = CreateService();
        var file = CreateFormFile("picture.jpg", lengthInBytes: 0);

        var errors = service.ValidateImageFile(file, fileDescription: "Profile image");

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("picture.jpg")]
    [InlineData("picture.jpeg")]
    [InlineData("picture.png")]
    [InlineData("picture.gif")]
    [InlineData("picture.webp")]
    [InlineData("picture.WEBP")]
    public void ValidateImageFile_WithAllowedExtensionAndSmallFile_ReturnsNoErrors(string fileName)
    {
        var service = CreateService();
        var file = CreateFormFile(fileName, lengthInBytes: 1024);

        var errors = service.ValidateImageFile(file, fileDescription: "Profile image");

        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateImageFile_WithDisallowedExtension_ReturnsExtensionError()
    {
        var service = CreateService();
        var file = CreateFormFile("document.pdf", lengthInBytes: 1024);

        var errors = service.ValidateImageFile(file, fileDescription: "Profile image");

        var error = Assert.Single(errors);
        Assert.Contains("ImageUpload_InvalidType", error);
        Assert.Contains("Profile image", error);
    }

    [Fact]
    public void ValidateImageFile_WithFileAbove5MB_ReturnsFileSizeError()
    {
        var service = CreateService();
        var file = CreateFormFile("picture.png", lengthInBytes: 5 * 1024 * 1024 + 1);

        var errors = service.ValidateImageFile(file, fileDescription: "Logo");

        var error = Assert.Single(errors);
        Assert.Contains("ImageUpload_TooLarge", error);
        Assert.Contains("Logo", error);
        Assert.Contains("5", error);
    }

    [Fact]
    public void ValidateImageFile_WithDisallowedExtensionAndTooLargeFile_ReturnsBothErrors()
    {
        var service = CreateService();
        var file = CreateFormFile("document.pdf", lengthInBytes: 5 * 1024 * 1024 + 1);

        var errors = service.ValidateImageFile(file, fileDescription: "Profile image");

        Assert.Equal(2, errors.Count);
    }

    [Fact]
    public void ValidateImageFile_WithFileExactly5MB_ReturnsNoErrors()
    {
        var service = CreateService();
        var file = CreateFormFile("picture.png", lengthInBytes: 5 * 1024 * 1024);

        var errors = service.ValidateImageFile(file, fileDescription: "Profile image");

        Assert.Empty(errors);
    }

    [Fact]
    public async Task SaveImageAsync_WithNoFile_ReturnsNull()
    {
        var service = CreateService();

        var savedPath = await service.SaveImageAsync(uploadedFile: null, folderName: "images");

        Assert.Null(savedPath);
    }

    [Fact]
    public async Task SaveImageAsync_WithEmptyFile_ReturnsNull()
    {
        var service = CreateService();
        var file = CreateFormFile("picture.png", lengthInBytes: 0);

        var savedPath = await service.SaveImageAsync(file, folderName: "images");

        Assert.Null(savedPath);
    }

    [Fact]
    public async Task SaveImageAsync_WithFile_SavesFileInFolderAndReturnsUrl()
    {
        var service = CreateService();
        var content = new MemoryStream(new byte[] { 1, 2, 3, 4 });
        var file = new FormFile(content, baseStreamOffset: 0, length: content.Length, name: "file", fileName: "picture.png");

        var savedPath = await service.SaveImageAsync(file, folderName: "images");

        Assert.NotNull(savedPath);
        Assert.StartsWith("/images/", savedPath);
        Assert.EndsWith(".png", savedPath);

        var fileNameOnDisk = Path.GetFileName(savedPath);
        var filePathOnDisk = Path.Combine(_webRootPath, "images", fileNameOnDisk);
        Assert.True(File.Exists(filePathOnDisk));

        var savedBytes = await File.ReadAllBytesAsync(filePathOnDisk);
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, savedBytes);
    }

    [Fact]
    public async Task SaveImageAsync_WithFile_CreatesMissingFolder()
    {
        var service = CreateService();

        var content = new MemoryStream(new byte[] { 1 });
        var file = new FormFile(content, baseStreamOffset: 0, length: content.Length, name: "file", fileName: "logo.gif");

        var savedPath = await service.SaveImageAsync(file, folderName: "logos");

        Assert.True(Directory.Exists(Path.Combine(_webRootPath, "logos")));
        Assert.StartsWith("/logos/", savedPath);
    }

    public void Dispose()
    {
        if (Directory.Exists(_webRootPath))
        {
            Directory.Delete(_webRootPath, recursive: true);
        }
    }

    private sealed class TestWebHostEnvironment(string webRootPath) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "UnitTests";
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = webRootPath;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
