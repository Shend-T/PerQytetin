namespace PerQytetin.Api.Data.Reporting;

public class PhotoStorage
{
    private readonly string _directory;

    public PhotoStorage(IWebHostEnvironment environment)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        _directory = Path.Combine(webRoot, "uploads", "reports");
    }

    public async Task<string> SaveAsync(IFormFile photo, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_directory);

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(photo.FileName).ToLowerInvariant()}";
        var path = Path.Combine(_directory, fileName);

        try
        {
            await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await photo.CopyToAsync(stream, cancellationToken);
            return $"/uploads/reports/{fileName}";
        }
        catch
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            throw;
        }
    }

    public void Delete(string fileUrl)
    {
        var path = Path.Combine(_directory, Path.GetFileName(fileUrl));
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
