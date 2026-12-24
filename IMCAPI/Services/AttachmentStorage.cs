using SkiaSharp;

namespace IMCAPI.Services;

public sealed class AttachmentStorage
{
    public const long MaxBytes = 20L * 1024 * 1024;

    private const int ThumbnailEdge = 320;
    private const int ThumbnailQuality = 72;

    private readonly string _contentRoot;

    public AttachmentStorage(IWebHostEnvironment environment, IConfiguration configuration)
    {
        _contentRoot = configuration["Media:Root"] is { Length: > 0 } root
            ? root
            : environment.ContentRootPath;
    }

    public sealed record StoredAttachment(string RelativePath, string? ThumbnailBase64);

    public async Task<string?> ApplyUploadAsync(IMCAPI.DB.Entities.Attachment attachment,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(attachment.UploadBase64))
        {
            return null;
        }

        var bytes = DecodePayload(attachment.UploadBase64);
        if (bytes is null || bytes.Length == 0)
        {
            return "The attachment payload is not valid base64.";
        }

        if (bytes.Length > MaxBytes)
        {
            return $"The attachment is larger than {MaxBytes / (1024 * 1024)} MB.";
        }

        var stored = await SaveAsync(attachment.ItemId, attachment.FileName, bytes, cancellationToken);
        attachment.FilePath = stored.RelativePath;
        attachment.ThumbnailBase64 = stored.ThumbnailBase64;
        attachment.UploadBase64 = null;
        return null;
    }

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".bmp", ".heic", ".heif",
        ".pdf", ".txt", ".csv", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".zip", ".rar", ".7z",
    };

    public async Task<StoredAttachment> SaveAsync(int itemId, string? fileName, byte[] content,
        CancellationToken cancellationToken = default)
    {
        var relativeDirectory = Path.Combine("media", "items", itemId.ToString());
        var absoluteDirectory = Path.Combine(_contentRoot, relativeDirectory);
        Directory.CreateDirectory(absoluteDirectory);

        var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            extension = DetectExtension(content);
        }

        var thumbnail = CreateThumbnail(content);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(Path.Combine(absoluteDirectory, storedName), content, cancellationToken);

        var relativePath = Path.Combine(relativeDirectory, storedName).Replace('\\', '/');
        return new StoredAttachment(relativePath, thumbnail);
    }

    public static byte[]? DecodePayload(string? payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return null;
        }

        var comma = payload.IndexOf(',');
        var base64 = payload.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && comma >= 0
            ? payload[(comma + 1)..]
            : payload;

        try
        {
            return Convert.FromBase64String(base64);
        }
        catch (FormatException)
        {
            return null;
        }
    }

    public string ToAbsolute(string relativePath) => ResolveLive(relativePath) ?? string.Empty;

    public void Delete(string? relativePath) => DeleteFile(ResolveLive(relativePath));

    public void MoveToTrash(IEnumerable<string?> relativePaths)
    {
        foreach (var relativePath in relativePaths)
        {
            var source = ResolveLive(relativePath);
            var destination = ResolveTrash(relativePath);
            if (source is null || destination is null)
            {
                continue;
            }

            try
            {
                if (!File.Exists(source))
                {
                    RemoveEmptyFolder(Path.GetDirectoryName(source));
                    continue;
                }

                var folder = Path.GetDirectoryName(destination);
                if (folder is not null)
                {
                    Directory.CreateDirectory(folder);
                }

                File.Move(source, destination, overwrite: true);
                RemoveEmptyFolder(Path.GetDirectoryName(source));
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    public IReadOnlyList<string> RestoreFromTrash(IEnumerable<string?> relativePaths)
    {
        var missing = new List<string>();
        foreach (var relativePath in relativePaths)
        {
            var source = ResolveTrash(relativePath);
            var destination = ResolveLive(relativePath);
            if (source is null || destination is null)
            {
                missing.Add(relativePath ?? string.Empty);
                continue;
            }

            try
            {
                if (!File.Exists(source))
                {
                    missing.Add(relativePath!);
                    continue;
                }

                var folder = Path.GetDirectoryName(destination);
                if (folder is not null)
                {
                    Directory.CreateDirectory(folder);
                }

                File.Move(source, destination, overwrite: true);
                RemoveEmptyFolder(Path.GetDirectoryName(source));
            }
            catch (IOException)
            {
                missing.Add(relativePath!);
            }
            catch (UnauthorizedAccessException)
            {
                missing.Add(relativePath!);
            }
        }

        return missing;
    }

    public void DeleteFromTrash(IEnumerable<string?> relativePaths)
    {
        foreach (var relativePath in relativePaths)
        {
            DeleteFile(ResolveTrash(relativePath));
        }
    }

    private void DeleteFile(string? absolute)
    {
        if (absolute is null)
        {
            return;
        }

        try
        {
            if (File.Exists(absolute))
            {
                File.Delete(absolute);
            }

            RemoveEmptyFolder(Path.GetDirectoryName(absolute));
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private static void RemoveEmptyFolder(string? folder)
    {
        try
        {
            if (folder is not null
                && Directory.Exists(folder)
                && !Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Directory.Delete(folder);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private const string MediaFolder = "media";
    private const string TrashFolder = "trash";

    private string? ResolveLive(string? relativePath) => ResolveUnderMedia(SafeSegments(relativePath));

    private string? ResolveTrash(string? relativePath)
    {
        var segments = SafeSegments(relativePath);
        if (segments is null)
        {
            return null;
        }

        var skip = string.Equals(segments[0], MediaFolder, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        if (segments.Length == skip)
        {
            return null;
        }

        var mirrored = new string[segments.Length - skip + 2];
        mirrored[0] = MediaFolder;
        mirrored[1] = TrashFolder;
        Array.Copy(segments, skip, mirrored, 2, segments.Length - skip);
        return ResolveUnderMedia(mirrored);
    }

    private string? ResolveUnderMedia(string[]? segments)
    {
        if (segments is null)
        {
            return null;
        }

        var root = Path.Combine(_contentRoot, MediaFolder);
        var absolute = Path.Combine(new[] { _contentRoot }.Concat(segments).ToArray());
        return IsInside(absolute, root) ? absolute : null;
    }

    private static bool IsInside(string candidate, string root)
    {
        try
        {
            var resolvedRoot = RealPath(root);
            var resolved = RealPath(candidate);
            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;
            return resolved.StartsWith(resolvedRoot + Path.DirectorySeparatorChar, comparison)
                || string.Equals(resolved, resolvedRoot, comparison);
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static string RealPath(string absolute)
    {
        var full = Path.GetFullPath(absolute);
        var root = Path.GetPathRoot(full) ?? string.Empty;
        var current = root.Length == 0 ? Path.DirectorySeparatorChar.ToString() : root;
        var segments = full[root.Length..].Split(
            new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar },
            StringSplitOptions.RemoveEmptyEntries);
        foreach (var segment in segments)
        {
            var next = Path.Combine(current, segment);
            var info = Directory.Exists(next)
                ? (FileSystemInfo)new DirectoryInfo(next)
                : new FileInfo(next);
            var link = info.LinkTarget;
            if (link is null)
            {
                current = next;
                continue;
            }

            var target = info.ResolveLinkTarget(returnFinalTarget: true);
            current = target is null
                ? Path.GetFullPath(link, current)
                : Path.GetFullPath(target.FullName);
        }

        return current;
    }

    private static string[]? SafeSegments(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        var normalized = relativePath.Replace('\\', '/').Trim();
        if (normalized.Length == 0
            || normalized.StartsWith('/')
            || Path.IsPathRooted(normalized)
            || normalized.Contains(':'))
        {
            return null;
        }

        var segments = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0)
        {
            return null;
        }

        foreach (var segment in segments)
        {
            if (segment is "." or "..")
            {
                return null;
            }
        }

        return segments;
    }

    public static string ContentTypeFor(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            ".heic" => "image/heic",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream",
        };

    public static string? CreateThumbnail(byte[] content)
    {
        try
        {
            using var bitmap = SKBitmap.Decode(content);
            if (bitmap is null || bitmap.Width == 0 || bitmap.Height == 0)
            {
                return null;
            }

            var scale = Math.Min(1f, ThumbnailEdge / (float)Math.Max(bitmap.Width, bitmap.Height));
            var width = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var height = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(
                new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
            if (resized is null)
            {
                return null;
            }

            using var image = SKImage.FromBitmap(resized);
            using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, ThumbnailQuality);
            return encoded is null ? null : $"data:image/jpeg;base64,{Convert.ToBase64String(encoded.ToArray())}";
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string DetectExtension(byte[] content)
    {
        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8)
        {
            return ".jpg";
        }

        if (content.Length >= 8 && content[0] == 0x89 && content[1] == 0x50 && content[2] == 0x4E && content[3] == 0x47)
        {
            return ".png";
        }

        if (content.Length >= 4 && content[0] == 0x25 && content[1] == 0x50 && content[2] == 0x44 && content[3] == 0x46)
        {
            return ".pdf";
        }

        return ".bin";
    }
}