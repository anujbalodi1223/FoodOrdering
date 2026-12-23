using FoodOrdering.Shared.Errors;

namespace FoodOrdering.RestaurantService.Storage;

// saves uploaded photos in the uploads folder, served at /uploads/...
public class LocalImageStorage
{
    public const long MaxBytes = 2 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    private readonly string _folder;

    public LocalImageStorage(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "uploads", "food");
    }

    public async Task<string> SaveAsync(Stream content, string fileName, long length, CancellationToken ct)
    {
        if (length == 0)
            throw new BadRequestException("The image is empty.");

        if (length > MaxBytes)
            throw new BadRequestException("Image must be 2 MB or smaller.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new BadRequestException("Only JPG, PNG or WEBP images are allowed.");

        Directory.CreateDirectory(_folder);

        var newName = $"{Guid.NewGuid():N}{extension}";
        await using (var file = File.Create(Path.Combine(_folder, newName)))
        {
            await content.CopyToAsync(file, ct);
        }

        return $"/uploads/food/{newName}";
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/food/"))
            return;

        var path = Path.Combine(_folder, Path.GetFileName(url));
        if (File.Exists(path))
            File.Delete(path);
    }
}
