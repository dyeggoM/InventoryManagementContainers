using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using IMCAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Testing;

[TestFixture]
public sealed class OfflineContractTests : ApiTestBase
{
    protected override bool FreshApiPerTest => true;

    private static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    private const string Stale = "2000-01-01T00:00:00.0000000Z";

    private static object ItemBody(string label, int? parentId = null, string? attributes = "{}", int? id = null) => id is null
        ? new { label, icon = "", parentId, attributes, children = Array.Empty<object>(), attachments = Array.Empty<object>() }
        : new { id, label, icon = "", parentId, attributes, children = Array.Empty<object>(), attachments = Array.Empty<object>() };

    private async Task<HttpResponseMessage> PostItem(string label, int? parentId = null, string? key = null,
        string? attributes = "{}")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/item")
        {
            Content = JsonContent.Create(ItemBody(label, parentId, attributes))
        };
        if (key is not null) request.Headers.Add("Idempotency-Key", key);
        return await Client.SendAsync(request);
    }

    private static async Task<string> BodyOf(HttpResponseMessage response) =>
        await response.Content.ReadAsStringAsync();

    private static async Task<JsonElement> AsJson(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>(Json)).Clone();

    private async Task<string> PanelUpdatedAt(int id)
    {
        var payload = await Client.GetFromJsonAsync<JsonElement>("/api/item", Json);
        return payload.GetProperty("panels").EnumerateArray()
            .Single(node => node.GetProperty("id").GetInt32() == id)
            .GetProperty("updatedAt").GetString()!;
    }

    private static string WithExpected(string route, string value) =>
        $"{route}?expectedUpdatedAt={Uri.EscapeDataString(value)}";

    private async Task<(int Id, string UpdatedAt)> CreateAndGetUpdatedAt(string label)
    {
        var created = await PostItem(label);
        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(created));
        var id = (await AsJson(created)).GetProperty("id").GetInt32();
        return (id, await PanelUpdatedAt(id));
    }

    [Test]
    public async Task ItemTree_Panels_AndPost_CarryUpdatedAt_AndItRoundTripsThroughPut()
    {
        var (id, updatedAt) = await CreateAndGetUpdatedAt(Unique("roundtrip"));

        var payload = await Client.GetFromJsonAsync<JsonElement>("/api/item", Json);
        var root = payload.GetProperty("tree").EnumerateArray()
            .Single(node => node.GetProperty("id").GetInt32() == id);
        Assert.That(root.GetProperty("updatedAt").GetString(), Is.EqualTo(updatedAt),
            "the tree node carries the same updatedAt as the panel");

        var put = await Client.PutAsJsonAsync(WithExpected($"/api/item/{id}", updatedAt),
            ItemBody("renamed", id: id));
        Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), await BodyOf(put));
        var stored = await Client.GetFromJsonAsync<JsonElement>($"/api/item/{id}", Json);
        Assert.That(stored.GetProperty("label").GetString(), Is.EqualTo("renamed"));
    }

    [Test]
    public async Task Put_WithAStaleVersion_ConflictsWithCurrentAndWritesNothing()
    {
        var label = Unique("stale-put");
        var id = (await CreateAndGetUpdatedAt(label)).Id;

        var put = await Client.PutAsJsonAsync(WithExpected($"/api/item/{id}", Stale),
            ItemBody("SHOULD NOT LAND", id: id));
        Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(put));
        var problem = await AsJson(put);
        Assert.Multiple(() =>
        {
            Assert.That(problem.GetProperty("title").GetString(), Is.EqualTo("Stale version"));
            Assert.That(problem.GetProperty("current").GetProperty("id").GetInt32(), Is.EqualTo(id));
            Assert.That(problem.GetProperty("current").GetProperty("label").GetString(), Is.EqualTo(label));
        });

        var stored = await Client.GetFromJsonAsync<JsonElement>($"/api/item/{id}", Json);
        Assert.That(stored.GetProperty("label").GetString(), Is.EqualTo(label), "the 409 wrote nothing");
    }

    [Test]
    public async Task MoveChildren_WithExpectedUpdatedAt_GuardsTheParent()
    {
        var (parentId, parentUpdatedAt) = await CreateAndGetUpdatedAt(Unique("move-guard-parent"));
        var child = await PostItem(Unique("move-guard-child"));
        var childId = (await AsJson(child)).GetProperty("id").GetInt32();

        var stale = await Client.PostAsJsonAsync(WithExpected($"/api/item/{parentId}/children", Stale),
            new { ids = new[] { childId } });
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(stale));
        Assert.That((await AsJson(stale)).GetProperty("title").GetString(), Is.EqualTo("Stale version"));

        var stillFree = await Client.GetFromJsonAsync<JsonElement>($"/api/item/{childId}", Json);
        Assert.That(stillFree.TryGetProperty("parentId", out _), Is.False,
            "the guarded parent did not take the child");

        var moved = await Client.PostAsJsonAsync(WithExpected($"/api/item/{parentId}/children", parentUpdatedAt),
            new { ids = new[] { childId } });
        Assert.That(moved.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(moved));
        Assert.That((await AsJson(moved)).GetProperty("moved").GetInt32(), Is.EqualTo(1));
    }

    [Test]
    public async Task DetachChild_WithExpectedUpdatedAt_GuardsTheParent()
    {
        var (parentId, parentUpdatedAt) = await CreateAndGetUpdatedAt(Unique("detach-guard-parent"));
        var child = await PostItem(Unique("detach-guard-child"), parentId);
        var childId = (await AsJson(child)).GetProperty("id").GetInt32();

        var stale = await Client.DeleteAsync(WithExpected($"/api/item/{parentId}/children/{childId}", Stale));
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(stale));
        var stillAttached = await Client.GetFromJsonAsync<JsonElement>($"/api/item/{childId}", Json);
        Assert.That(stillAttached.GetProperty("parentId").GetInt32(), Is.EqualTo(parentId),
            "the 409 left the child attached");

        var detached = await Client.DeleteAsync(WithExpected($"/api/item/{parentId}/children/{childId}", parentUpdatedAt));
        Assert.That(detached.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), await BodyOf(detached));
        var released = await Client.GetFromJsonAsync<JsonElement>($"/api/item/{childId}", Json);
        Assert.That(released.TryGetProperty("parentId", out _), Is.False, "the 204 released the child");
    }

    [Test]
    public async Task Activate_WithExpectedUpdatedAt_GuardsTheArchivedRow()
    {
        var label = Unique("activate-guard");
        var id = (await CreateAndGetUpdatedAt(label)).Id;
        Assert.That((await Client.DeleteAsync($"/api/item/{id}")).StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var stale = await Client.PatchAsync(WithExpected($"/api/item/{id}/activate", Stale), null);
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(stale));
        var problem = await AsJson(stale);
        Assert.Multiple(() =>
        {
            Assert.That(problem.GetProperty("title").GetString(), Is.EqualTo("Stale version"));
            Assert.That(problem.GetProperty("current").GetProperty("id").GetInt32(), Is.EqualTo(id));
        });
        Assert.That((await Client.GetAsync($"/api/item/{id}")).StatusCode, Is.EqualTo(HttpStatusCode.NotFound),
            "the guarded archive stayed dormant");

        var restored = await Client.PatchAsync($"/api/item/{id}/activate", null);
        Assert.That(restored.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(restored));
    }

    [Test]
    public async Task Delete_WithExpectedUpdatedAt_GuardsTheRow()
    {
        var without = await PostItem(Unique("delete-without-guard"));
        var withoutId = (await AsJson(without)).GetProperty("id").GetInt32();
        Assert.That((await Client.DeleteAsync($"/api/item/{withoutId}")).StatusCode,
            Is.EqualTo(HttpStatusCode.NoContent), "without expectedUpdatedAt delete behaves as today");

        var label = Unique("delete-guard");
        var (id, updatedAt) = await CreateAndGetUpdatedAt(label);
        var stale = await Client.DeleteAsync(WithExpected($"/api/item/{id}", Stale));
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(stale));
        var problem = await AsJson(stale);
        Assert.Multiple(() =>
        {
            Assert.That(problem.GetProperty("title").GetString(), Is.EqualTo("Stale version"));
            Assert.That(problem.GetProperty("current").GetProperty("label").GetString(),
                Is.EqualTo(label));
        });
        Assert.That((await Client.GetAsync($"/api/item/{id}")).StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "the guarded delete wrote nothing");

        var deleted = await Client.DeleteAsync(WithExpected($"/api/item/{id}", updatedAt));
        Assert.That(deleted.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), await BodyOf(deleted));
        Assert.That((await Client.GetAsync($"/api/item/{id}")).StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task AGarbageExpectedUpdatedAt_IsABadRequest()
    {
        var id = (await CreateAndGetUpdatedAt(Unique("garbage-guard"))).Id;

        var put = await Client.PutAsJsonAsync(WithExpected($"/api/item/{id}", "not-a-date"),
            ItemBody("renamed", id: id));
        Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(put));
        Assert.That((await AsJson(put)).GetProperty("title").GetString(), Is.EqualTo("Invalid expectedUpdatedAt"));

        var delete = await Client.DeleteAsync(WithExpected($"/api/item/{id}", "2026-13-99"));
        Assert.That(delete.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(delete));
        var move = await Client.PostAsJsonAsync(WithExpected($"/api/item/{id}/children", "definitely not a date"),
            new { ids = Array.Empty<int>() });
        Assert.That(move.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(move));
    }

    [Test]
    public async Task PostItem_WithARepeatedIdempotencyKey_ReplaysTheSameResponseAndCreatesOneRow()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var label = Unique("idempotent");
        var first = await PostItem(label, key: key);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(first));
        var firstBody = await BodyOf(first);
        var firstId = (await AsJson(first)).GetProperty("id").GetInt32();

        var second = await PostItem(Unique("idempotent-retry"), key: key);
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(second));
        Assert.That(await BodyOf(second), Is.EqualTo(firstBody), "the replay returns the same body");
        Assert.That((await AsJson(second)).GetProperty("id").GetInt32(), Is.EqualTo(firstId));

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var matching = await context.Items.IgnoreQueryFilters()
            .Where(row => row.Label == label || row.Label.StartsWith("idempotent"))
            .Select(row => row.Id)
            .ToListAsync();
        Assert.That(matching, Is.EqualTo(new[] { firstId }), "the replayed POST created no second row");
    }

    [Test]
    public async Task PostItem_WithDifferentKeys_OrNoKey_CreatesOneRowEach()
    {
        var one = await PostItem(Unique("each-1"), key: $"key-{Guid.NewGuid():N}");
        var two = await PostItem(Unique("each-2"), key: $"key-{Guid.NewGuid():N}");
        var three = await PostItem(Unique("each-3"));
        var four = await PostItem(Unique("each-4"));

        var ids = new[]
        {
            (await AsJson(one)).GetProperty("id").GetInt32(),
            (await AsJson(two)).GetProperty("id").GetInt32(),
            (await AsJson(three)).GetProperty("id").GetInt32(),
            (await AsJson(four)).GetProperty("id").GetInt32(),
        };
        Assert.That(ids.Distinct().Count(), Is.EqualTo(4), "every attempt created its own row");
    }

    [Test]
    public async Task PostItem_AFailedAttempt_DoesNotConsumeTheKey()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var refused = await PostItem(Unique("failed-key"), key: key,
            attributes: "{\"Brand\":\"NoSuchBrand-XYZ\"}");
        Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(refused));

        var retried = await PostItem(Unique("failed-key"), key: key);
        Assert.That(retried.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(retried));
        var retriedId = (await AsJson(retried)).GetProperty("id").GetInt32();

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var stored = await context.IdempotencyRecords.IgnoreQueryFilters()
            .SingleAsync(record => record.Key == key);
        Assert.That(stored.StatusCode, Is.EqualTo(200));
        Assert.That(stored.Body, Does.Contain($"\"id\":{retriedId}"));
    }

    [Test]
    public async Task PostItem_WithATooLongKey_IsRefused()
    {
        var refused = await PostItem(Unique("long-key"), key: new string('k', 201));
        Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(refused));
        Assert.That((await AsJson(refused)).GetProperty("title").GetString(), Is.EqualTo("Idempotency key too long"));
    }

    [Test]
    public async Task PostItem_TheSameKeyInTwoOrganizations_DoesNotCollide()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var first = await PostItem(Unique("org-key-first"), key: key);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(first));
        var firstId = (await AsJson(first)).GetProperty("id").GetInt32();

        using (var superadmin = await LoginAsSuperadmin())
        {
            var switched = await superadmin.PostAsJsonAsync("/api/auth/switch-organization",
                new { organizationId = 900002 });
            Assert.That(switched.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(switched));
            var token = (await AsJson(switched)).GetProperty("access_token").GetString();
            using var other = Factory.CreateClient();
            other.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/item")
            {
                Content = JsonContent.Create(ItemBody(Unique("org-key-second")))
            };
            request.Headers.Add("Idempotency-Key", key);
            var second = await other.SendAsync(request);
            Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(second));
            Assert.That((await AsJson(second)).GetProperty("id").GetInt32(), Is.Not.EqualTo(firstId),
                "the other organization created its own row");
        }

        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantScope>().SelectSystemTenant(900002);
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var visible = await context.IdempotencyRecords.CountAsync(record => record.Key == key);
        Assert.That(visible, Is.EqualTo(1), "the organization filter keeps the other row invisible");
        var total = await context.IdempotencyRecords.IgnoreQueryFilters().CountAsync(record => record.Key == key);
        Assert.That(total, Is.EqualTo(2), "both organizations stored their own record");
    }

    [Test]
    public async Task PostConstants_WithARepeatedIdempotencyKey_ReplaysTheSameResponseAndCreatesOneRow()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var label = Unique("constant-idempotent");
        var firstRequest = new HttpRequestMessage(HttpMethod.Post, "/api/constants")
        {
            Content = JsonContent.Create(new { label, group = "Brand", parentId = (int?)null })
        };
        firstRequest.Headers.Add("Idempotency-Key", key);
        var first = await Client.SendAsync(firstRequest);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(first));
        var firstBody = await BodyOf(first);
        var firstId = (await AsJson(first)).GetProperty("id").GetInt32();

        var replayRequest = new HttpRequestMessage(HttpMethod.Post, "/api/constants")
        {
            Content = JsonContent.Create(new { label = Unique("constant-idempotent-retry"), group = "Brand" })
        };
        replayRequest.Headers.Add("Idempotency-Key", key);
        var replay = await Client.SendAsync(replayRequest);
        Assert.That(replay.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(replay));
        Assert.That(await BodyOf(replay), Is.EqualTo(firstBody), "the replay returns the same body");

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var rows = await context.Constants.IgnoreQueryFilters()
            .Where(row => row.Label == label || row.Label.StartsWith("constant-idempotent"))
            .Select(row => row.Id)
            .ToListAsync();
        Assert.That(rows, Is.EqualTo(new[] { firstId }), "the replayed POST created no second constant");
    }

    [Test]
    public async Task Constants_Tree_Panels_AndGroup_CarryUpdatedAt()
    {
        var payload = await Client.GetFromJsonAsync<JsonElement>("/api/constants", Json);
        Assert.Multiple(() =>
        {
            Assert.That(payload.GetProperty("tree").EnumerateArray()
                .All(node => node.GetProperty("updatedAt").GetString() is { Length: > 0 }), Is.True,
                "every tree node carries updatedAt");
            Assert.That(payload.GetProperty("panels").EnumerateArray()
                .All(node => node.GetProperty("updatedAt").GetString() is { Length: > 0 }), Is.True,
                "every panel entry carries updatedAt");
        });

        var label = Unique("group-updated");
        var created = await Client.PostAsJsonAsync("/api/constants",
            new { label, group = "Brand", parentId = (int?)null });
        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(created));
        var parentId = (await AsJson(created)).GetProperty("id").GetInt32();
        var child = await Client.PostAsJsonAsync("/api/constants",
            new { label = Unique("group-updated-child"), group = "Brand", parentId });
        Assert.That(child.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(child));

        var group = await Client.GetFromJsonAsync<JsonElement>("/api/constants/group/Brand", Json);
        Assert.That(group.ValueKind, Is.EqualTo(JsonValueKind.Array));
        var rows = group.EnumerateArray()
            .Where(row => row.GetProperty("label").GetString()!.StartsWith("group-updated"))
            .ToList();
        Assert.That(rows, Has.Count.EqualTo(1), "the child is listed for its group");
        Assert.That(rows.Single().GetProperty("updatedAt").GetString(), Is.Not.Null.And.Not.Empty,
            "the group endpoint carries updatedAt");
    }

    private static HttpRequestMessage PostItemRequest(string label, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/item")
        {
            Content = JsonContent.Create(ItemBody(label))
        };
        request.Headers.Add("Idempotency-Key", key);
        return request;
    }

    private static byte[] Png(int width, int height)
    {
        using var image = new SkiaSharp.SKBitmap(width, height);
        using var canvas = new SkiaSharp.SKCanvas(image);
        canvas.Clear(SkiaSharp.SKColors.SteelBlue);
        using var encoded = image.Encode(SkiaSharp.SKEncodedImageFormat.Png, 90);
        return encoded.ToArray();
    }

    [Test]
    public async Task TwoConcurrentPosts_WithTheSameKey_CreateOneRowAndReturnTheSameBody()
    {
        var key = $"key-{Guid.NewGuid():N}";
        using var first = await LoginAsSuperadmin();
        using var second = await LoginAsSuperadmin();

        var winner = first.SendAsync(PostItemRequest(Unique("concurrent-key"), key));
        var loser = second.SendAsync(PostItemRequest(Unique("concurrent-key-loser"), key));
        var responses = await Task.WhenAll(winner, loser);

        Assert.Multiple(async () =>
        {
            Assert.That(responses[0].StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(responses[0]));
            Assert.That(responses[1].StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(responses[1]));
        });
        var bodyA = await BodyOf(responses[0]);
        var bodyB = await BodyOf(responses[1]);
        Assert.That(bodyB, Is.EqualTo(bodyA), "both responses replay the winner's body byte for byte");
        var idA = (await AsJson(responses[0])).GetProperty("id").GetInt32();
        var idB = (await AsJson(responses[1])).GetProperty("id").GetInt32();
        Assert.That(idB, Is.EqualTo(idA));

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var rows = await context.Items.IgnoreQueryFilters()
            .Where(row => row.Label.StartsWith("concurrent-key"))
            .Select(row => row.Id)
            .ToListAsync();
        Assert.That(rows, Is.EqualTo(new[] { idA }), "the race created exactly one row");
    }

    [Test]
    public async Task AClaimInProgress_Returns503WithRetryAfter()
    {
        var key = $"key-{Guid.NewGuid():N}";
        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var superadminId = await context.Users.Where(user => user.Email == SuperadminEmail)
            .Select(user => user.Id).SingleAsync();
        context.IdempotencyRecords.Add(new IdempotencyRecord
        {
            TenantId = 900001,
            UserId = superadminId,
            Scope = IdempotencyStore.ScopeItem,
            Key = key,
            StatusCode = 0,
            Body = string.Empty,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var response = await PostItem(Unique("in-progress-key"), key: key);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable), await BodyOf(response));
        Assert.That(response.Headers.TryGetValues("Retry-After", out var retry) && retry.Single() == "1",
            Is.True, "the 503 carries Retry-After: 1");
        Assert.That((await AsJson(response)).GetProperty("title").GetString(),
            Is.EqualTo("Idempotent request in progress"));

        var claims = await context.IdempotencyRecords.IgnoreQueryFilters()
            .Where(record => record.Key == key)
            .ToListAsync();
        Assert.That(claims, Has.Count.EqualTo(1), "the stuck claim is kept for its owner");
    }

    [Test]
    public async Task AnAbandonedClaim_IsReclaimed_AndTheKeyReplaysTheNewAttempt()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var label = Unique("abandoned-key");
        using (var seed = PersonaScope())
        {
            var context = seed.ServiceProvider.GetRequiredService<ApplicationContext>();
            var superadminId = await context.Users.Where(user => user.Email == SuperadminEmail)
                .Select(user => user.Id).SingleAsync();
            context.IdempotencyRecords.Add(new IdempotencyRecord
            {
                TenantId = 900001,
                UserId = superadminId,
                Scope = IdempotencyStore.ScopeItem,
                Key = key,
                StatusCode = 0,
                Body = string.Empty,
                CreatedAt = DateTime.UtcNow.AddMinutes(-2)
            });
            await context.SaveChangesAsync();
        }

        var first = await PostItem(label, key: key);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(first));
        var firstBody = await BodyOf(first);
        var firstId = (await AsJson(first)).GetProperty("id").GetInt32();

        var replay = await PostItem(Unique("abandoned-key-retry"), key: key);
        Assert.That(replay.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(replay));
        Assert.That(await BodyOf(replay), Is.EqualTo(firstBody), "the replay returns the reclaimed attempt's body");
        Assert.That((await AsJson(replay)).GetProperty("id").GetInt32(), Is.EqualTo(firstId));

        using var scope = PersonaScope();
        var storedContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var stored = await storedContext.IdempotencyRecords.IgnoreQueryFilters()
            .SingleAsync(record => record.Key == key);
        Assert.That(stored.StatusCode, Is.EqualTo(200), "the reclaimed record ends complete, not stuck in 0");
        Assert.That(stored.Body, Does.Contain($"\"id\":{firstId}"));
    }

    [Test]
    public async Task AFailedAttempt_ReleasesTheClaim()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var refused = await PostItem(Unique("release-key"), key: key,
            attributes: "{\"Brand\":\"NoSuchBrand-XYZ\"}");
        Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await BodyOf(refused));

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var claims = await context.IdempotencyRecords.IgnoreQueryFilters()
            .Where(record => record.Key == key)
            .ToListAsync();
        Assert.That(claims, Is.Empty, "a non-2xx attempt deletes its claim");

        var retried = await PostItem(Unique("release-key"), key: key);
        Assert.That(retried.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "the freed key accepts a fresh attempt");
    }

    [Test]
    public async Task TheSameKey_AcrossItemAndConstants_IsScopedPerResource()
    {
        var key = $"key-{Guid.NewGuid():N}";
        var item = await PostItem(Unique("scope-item"), key: key);
        Assert.That(item.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(item));
        var itemId = (await AsJson(item)).GetProperty("id").GetInt32();

        var constantRequest = new HttpRequestMessage(HttpMethod.Post, "/api/constants")
        {
            Content = JsonContent.Create(new { label = Unique("scope-constant"), group = "Brand", parentId = (int?)null })
        };
        constantRequest.Headers.Add("Idempotency-Key", key);
        var constant = await Client.SendAsync(constantRequest);
        Assert.That(constant.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(constant));
        var constantId = (await AsJson(constant)).GetProperty("id").GetInt32();

        Assert.That(constantId, Is.Not.EqualTo(itemId), "the constants POST ran, it did not replay the item body");
        Assert.That(await BodyOf(constant), Does.Contain("scope-constant"),
            "the constants POST returned its own resource");

        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var scopes = await context.IdempotencyRecords.IgnoreQueryFilters()
            .Where(record => record.Key == key)
            .Select(record => record.Scope)
            .ToListAsync();
        Assert.That(scopes.OrderBy(scope => scope).ToList(), Is.EqualTo(new[] { "constants", "item" }),
            "each resource stored its own record under the same key");
    }

    [Test]
    public async Task TheTreePanelsGroup_AndTheConflictCurrent_CarryUpdatedAtEndingInZ()
    {
        var id = (await CreateAndGetUpdatedAt(Unique("z-item"))).Id;

        var put = await Client.PutAsJsonAsync(WithExpected($"/api/item/{id}", Stale),
            ItemBody("SHOULD NOT LAND", id: id));
        Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(put));
        var current = (await AsJson(put)).GetProperty("current");
        Assert.Multiple(async () =>
        {
            Assert.That(current.GetProperty("updatedAt").GetString(), Does.EndWith("Z"),
                "the 409 current carries a UTC-suffixed updatedAt");
            Assert.That(current.GetProperty("updatedAt").GetString(),
                Is.EqualTo(await PanelUpdatedAt(id)),
                "the same row reads identically on the panel and inside the 409");
        });

        var parent = await Client.PostAsJsonAsync("/api/constants",
            new { label = Unique("z-group-parent"), group = "Brand", parentId = (int?)null });
        var parentId = (await AsJson(parent)).GetProperty("id").GetInt32();
        var child = await Client.PostAsJsonAsync("/api/constants",
            new { label = Unique("z-group-child"), group = "Brand", parentId });
        var childId = (await AsJson(child)).GetProperty("id").GetInt32();

        var payload = await Client.GetFromJsonAsync<JsonElement>("/api/constants", Json);
        var panel = payload.GetProperty("panels").EnumerateArray()
            .Single(node => node.GetProperty("id").GetInt32() == childId);
        Assert.That(panel.GetProperty("updatedAt").GetString(), Does.EndWith("Z"),
            "the constants panel carries a UTC-suffixed updatedAt");

        var group = await Client.GetFromJsonAsync<JsonElement>("/api/constants/group/Brand", Json);
        var row = group.EnumerateArray()
            .Single(node => node.GetProperty("id").GetInt32() == childId);
        Assert.That(row.GetProperty("updatedAt").GetString(), Does.EndWith("Z"),
            "the group route carries a UTC-suffixed updatedAt");
    }

    [Test]
    public async Task TheConflictCurrent_CarriesTheChild_AndTheAttachmentCount()
    {
        var parent = await PostItem(Unique("current-parent"));
        var parentId = (await AsJson(parent)).GetProperty("id").GetInt32();
        var child = await PostItem(Unique("current-child"), parentId);
        var childId = (await AsJson(child)).GetProperty("id").GetInt32();

        var attachment = await Client.PostAsJsonAsync("/api/attachment", new
        {
            itemId = parentId,
            type = "Photo",
            fileName = "proof.png",
            uploadBase64 = "data:image/png;base64," + Convert.ToBase64String(Png(24, 16)),
        });
        Assert.That(attachment.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(attachment));

        var stale = await Client.PutAsJsonAsync(WithExpected($"/api/item/{parentId}", Stale),
            ItemBody("SHOULD NOT LAND", id: parentId));
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict), await BodyOf(stale));
        var current = (await AsJson(stale)).GetProperty("current");
        Assert.Multiple(() =>
        {
            Assert.That(current.GetProperty("children").EnumerateArray()
                    .Any(node => node.GetProperty("id").GetInt32() == childId), Is.True,
                "the 409 current carries the subtree like the tree does");
            Assert.That(current.GetProperty("attachmentCount").GetInt32(), Is.EqualTo(1),
                "the 409 current carries the real attachment count");
        });

        var payload = await Client.GetFromJsonAsync<JsonElement>("/api/item", Json);
        var node = payload.GetProperty("tree").EnumerateArray()
            .Single(row => row.GetProperty("id").GetInt32() == parentId);
        Assert.Multiple(() =>
        {
            Assert.That(node.GetProperty("children").EnumerateArray()
                    .Any(inner => inner.GetProperty("id").GetInt32() == childId), Is.True);
            Assert.That(node.GetProperty("attachmentCount").GetInt32(), Is.EqualTo(1),
                "the GET tree and the 409 current agree on the row");
        });
    }

    [Test]
    public async Task MoveChildren_DoesNotChangeTheParentUpdatedAt()
    {
        var (parentId, parentUpdatedAt) = await CreateAndGetUpdatedAt(Unique("move-ts-parent"));
        var child = await PostItem(Unique("move-ts-child"));
        var childId = (await AsJson(child)).GetProperty("id").GetInt32();

        var moved = await Client.PostAsJsonAsync(WithExpected($"/api/item/{parentId}/children", parentUpdatedAt),
            new { ids = new[] { childId } });
        Assert.That(moved.StatusCode, Is.EqualTo(HttpStatusCode.OK), await BodyOf(moved));

        Assert.That(await PanelUpdatedAt(parentId), Is.EqualTo(parentUpdatedAt),
            "hanging a child under the parent does not touch the parent row");
    }
}
