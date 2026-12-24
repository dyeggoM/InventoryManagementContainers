using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace Testing;

[NonParallelizable]
[TestFixture]
public sealed class AttachmentTrashTests : ApiTestBase
{

    [Test]
    public async Task Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()
    {
        var itemId = await CreateItem("trash-" + Guid.NewGuid().ToString("N"));
        var bytes = PhotoBytes();
        var uploaded = await UploadAsync(itemId, "trash-photo.png", bytes);
        var filePath = uploaded.GetProperty("filePath").GetString()!;
        var live = Live(filePath);
        var trashed = Trashed(filePath);
        Assert.That(File.Exists(live), Is.True, "the upload is on disk before the delete");

        var deleted = await Client.DeleteAsync($"/api/item/{itemId}");
        Assert.That(deleted.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), await deleted.Content.ReadAsStringAsync());

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var archive = await context.ItemArchives.SingleAsync(row => row.ItemId == itemId);
        Assert.Multiple(() =>
        {
            Assert.That(archive.AttachmentsJson, Does.Contain(filePath), "the ledger keeps the file it is holding");
            Assert.That(File.Exists(live), Is.False, "the live tree no longer holds the file");
            Assert.That(File.Exists(trashed), Is.True, "it waits in the mirrored trash instead");
            Assert.That(Directory.Exists(Path.GetDirectoryName(live)), Is.False,
                "the record's folder goes with its last file");
            Assert.That(File.ReadAllBytes(trashed), Is.EqualTo(bytes), "the delete did not rewrite the bytes");
        });
        Assert.That(await context.Attachments.IgnoreQueryFilters().AnyAsync(row => row.ItemId == itemId), Is.False,
            "the attachment row is gone; the ledger is what remembers the file");
    }

    [Test]
    public async Task Restore_BringsTheFileAndTheRowBack()
    {
        var itemId = await CreateItem("restore-" + Guid.NewGuid().ToString("N"));
        var bytes = PhotoBytes();
        var uploaded = await UploadAsync(itemId, "restore-photo.png", bytes);
        var archivedPath = uploaded.GetProperty("filePath").GetString()!;
        Assert.That((await Client.DeleteAsync($"/api/item/{itemId}")).StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var response = await Client.PatchAsync($"/api/item/{itemId}/activate", content: null);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        Assert.Multiple(() =>
        {
            Assert.That(response.Headers.TryGetValues("X-Restored-Attachments", out var restoredHeader), Is.True,
                "the caller is told what came back");
            Assert.That(restoredHeader!.Single(), Is.EqualTo("1"));
            Assert.That(response.Headers.Contains("X-Missing-Attachments"), Is.False);
        });
        Assert.That(File.Exists(Live(archivedPath)), Is.True, "the file is back where the ledger says it was");
        Assert.That(File.Exists(Trashed(archivedPath)), Is.False, "and no longer sits in the trash");

        var list = await Client.GetFromJsonAsync<JsonElement>("/api/item", Json);
        var node = list.GetProperty("tree").EnumerateArray().Single(item => item.GetProperty("id").GetInt32() == itemId);
        Assert.That(node.GetProperty("attachmentCount").GetInt32(), Is.EqualTo(1));

        var attachments = await Client.GetFromJsonAsync<JsonElement>($"/api/attachment/item/{itemId}", Json);
        var attachment = attachments.EnumerateArray().Single();
        Assert.Multiple(() =>
        {
            Assert.That(attachment.GetProperty("fileName").GetString(), Is.EqualTo("restore-photo.png"));
            Assert.That(attachment.GetProperty("type").GetString(), Is.EqualTo("Photo"));
            Assert.That(attachment.GetProperty("filePath").GetString(), Is.EqualTo(archivedPath),
                "the archived path is used as it is");
        });

        var file = await Client.GetAsync($"/api/attachment/{attachment.GetProperty("id").GetInt32()}/file");
        Assert.That(file.StatusCode, Is.EqualTo(HttpStatusCode.OK), await file.Content.ReadAsStringAsync());
        Assert.That(await file.Content.ReadAsByteArrayAsync(), Is.EqualTo(bytes), "byte-identical to the upload");
    }

    [Test]
    public async Task Purge_DestroysTheFilesTheLedgerWasHolding()
    {
        var itemId = await CreateItem("purge-trash-" + Guid.NewGuid().ToString("N"));
        var uploaded = await UploadAsync(itemId, "purge-photo.png", PhotoBytes());
        var filePath = uploaded.GetProperty("filePath").GetString()!;
        Assert.That((await Client.DeleteAsync($"/api/item/{itemId}")).StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(File.Exists(Trashed(filePath)), Is.True);

        using (var scope = PersonaScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
            var archive = await context.ItemArchives.SingleAsync(row => row.ItemId == itemId && row.RestoredAtUtc == null);
            archive.DeletedAtUtc = DateTime.UtcNow.AddDays(-40);
            await context.SaveChangesAsync();
        }

        var response = await Client.PostAsync("/api/item/archive/purge?olderThanDays=30", content: null);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        var payload = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.That(payload.GetProperty("deleted").GetInt32(), Is.GreaterThanOrEqualTo(1));

        Assert.That(File.Exists(Trashed(filePath)), Is.False, "a purge is where a file is finally destroyed");
        using var check = PersonaScope();
        var db = check.ServiceProvider.GetRequiredService<ApplicationContext>();
        Assert.That(await db.ItemArchives.AnyAsync(row => row.ItemId == itemId), Is.False);
    }

    [Test]
    public async Task Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()
    {
        var itemId = await CreateItem("lost-" + Guid.NewGuid().ToString("N"));
        var uploaded = await UploadAsync(itemId, "lost-photo.png", PhotoBytes());
        var filePath = uploaded.GetProperty("filePath").GetString()!;
        Assert.That((await Client.DeleteAsync($"/api/item/{itemId}")).StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        var trashed = Trashed(filePath);
        Assert.That(File.Exists(trashed), Is.True);
        File.Delete(trashed);

        var response = await Client.PatchAsync($"/api/item/{itemId}/activate", content: null);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "a missing file is reported, not turned into a failed restore: " + await response.Content.ReadAsStringAsync());
        var restored = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Multiple(() =>
        {
            Assert.That(restored.GetProperty("id").GetInt32(), Is.EqualTo(itemId));
            Assert.That(response.Headers.TryGetValues("X-Missing-Attachments", out var missing), Is.True);
            Assert.That(missing!.Single(), Is.EqualTo("1"));
            Assert.That(response.Headers.GetValues("X-Restored-Attachments").Single(), Is.EqualTo("0"));
        });

        Assert.That((await Client.GetAsync($"/api/item/{itemId}")).StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "the record itself comes back");
        Assert.That((await Client.GetAsync($"/api/attachment/item/{itemId}")).StatusCode,
            Is.EqualTo(HttpStatusCode.NoContent),
            "a row naming a file nobody could bring back is not restored");
    }

    [Test]
    public void TrashOperations_RefuseAPathThatEscapesTheMediaRoot()
    {
        var storage = Factory.Services.GetRequiredService<IMCAPI.Services.AttachmentStorage>();
        var mediaRoot = Factory.MediaRoot;
        var media = Path.Combine(mediaRoot, "media");
        var outside = Path.Combine(Path.GetDirectoryName(mediaRoot)!, "loot");
        var link = Path.Combine(media, "items", "link");
        Directory.CreateDirectory(Path.Combine(media, "items"));

        try
        {
            Directory.CreateSymbolicLink(link, outside);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Assert.Ignore("This platform does not let the test create a directory symlink.");
        }

        Directory.CreateDirectory(outside);
        var victim = Path.Combine(outside, "keep-me.png");
        File.WriteAllBytes(victim, new byte[] { 1, 2, 3 });

        var escaped = new[] { "../loot/keep-me.png", victim, Path.Combine("media", "items", "link", "keep-me.png") };
        storage.MoveToTrash(escaped);
        storage.DeleteFromTrash(escaped);
        storage.Delete(Path.Combine("..", "loot", "keep-me.png"));
        storage.Delete(victim);

        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(victim), Is.True, "no operation may reach a file outside media/");
            Assert.That(File.Exists(Path.Combine(media, "items", "keep-me.png")), Is.False,
                "and the escaped path was not left inside the live tree");
            var trash = Path.Combine(media, "trash");
            Assert.That(Directory.Exists(trash) ? Directory.EnumerateFiles(trash, "keep-me.png", SearchOption.AllDirectories) : [],
                Is.Empty, "nothing was moved into the trash from a path that escapes the media root");
        });
    }

    private async Task<JsonElement> UploadAsync(int itemId, string fileName, byte[] bytes)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(itemId.ToString()), "itemId" },
            { new StringContent("Photo"), "type" },
        };
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(content, "file", fileName);

        var response = await Client.PostAsync("/api/attachment/upload", form);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<JsonElement>(Json);
    }

    private string Live(string relativePath) =>
        Path.Combine(Factory.MediaRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));

    private string Trashed(string relativePath)
    {
        var normalized = relativePath.Replace('\\', '/');
        const string media = "media/";
        var tail = normalized.StartsWith(media, StringComparison.OrdinalIgnoreCase)
            ? normalized[media.Length..]
            : normalized;
        return Path.Combine(Factory.MediaRoot, "media", "trash", tail.Replace('/', Path.DirectorySeparatorChar));
    }

    private static byte[] PhotoBytes()
    {
        using var bitmap = new SKBitmap(48, 32);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            using var paint = new SKPaint { Color = SKColors.DarkOrange };
            canvas.DrawCircle(24, 16, 10, paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 90);
        return data.ToArray();
    }
}
