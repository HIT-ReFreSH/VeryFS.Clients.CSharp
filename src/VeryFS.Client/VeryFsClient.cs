using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace VeryFS.Client;

public sealed class VeryFsClient(HttpClient httpClient)
{
    public Task<object?> HealthAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/health", cancellationToken);

    public Task<object?> MountsAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/mounts", cancellationToken);

    public Task<object?> DriversAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/drivers", cancellationToken);

    public async Task<object?> CreateMountAsync(
        string name,
        string mountPath,
        string driver,
        Dictionary<string, string> config,
        MountCachePolicy? cachePolicy = null,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/v1/mounts", new { name, mountPath, driver, config, cachePolicy }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<object>(cancellationToken);
    }

    public Task<object?> SecretsAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/secrets", cancellationToken);

    public async Task<object?> CreateSecretAsync(string name, string provider, string value, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/v1/secrets", new { name, provider, value }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<object>(cancellationToken);
    }

    public Task<object?> OAuthProvidersAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/oauth/providers", cancellationToken);

    public Task<object?> OAuthConnectionsAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/oauth/connections", cancellationToken);

    public Task<object?> ListAsync(string path, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/list?path={Uri.EscapeDataString(path)}", cancellationToken);

    public Task<object?> RecentAsync(string path, int limit = 50, string kind = "file", CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/recent?path={Uri.EscapeDataString(path)}&limit={limit}&kind={Uri.EscapeDataString(kind)}", cancellationToken);

    public Task<object?> ManifestAsync(string path, int limit = 5000, string kind = "any", CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/manifest?path={Uri.EscapeDataString(path)}&limit={limit}&kind={Uri.EscapeDataString(kind)}", cancellationToken);

    public async Task<object?> BatchStatAsync(IEnumerable<string> paths, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/v1/fs/batch/stat", new { paths = paths.ToArray() }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<object>(cancellationToken);
    }

    public Task<object?> StatAsync(string path, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/stat?path={Uri.EscapeDataString(path)}", cancellationToken);

    public Task<object?> ReadAsync(string path, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/read?path={Uri.EscapeDataString(path)}", cancellationToken);

    public Task<object?> VersionsAsync(string path, int limit = 50, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/versions?path={Uri.EscapeDataString(path)}&limit={limit}", cancellationToken);

    public Task<object?> ReadVersionAsync(long versionId, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>($"/v1/fs/versions/{versionId}/read", cancellationToken);

    public Task<object?> RetentionPoliciesAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/retention/policies", cancellationToken);

    public async Task<object?> RetentionGcDryRunAsync(string scopeType = "global", string scopeValue = "*", CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/v1/retention/gc/dry-run", new { scopeType, scopeValue }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<object>(cancellationToken);
    }

    public Task<object?> RetentionGcRunsAsync(CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<object>("/v1/retention/gc/runs", cancellationToken);

    public async Task<byte[]> ReadContentAsync(string path, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetByteArrayAsync($"/v1/fs/content?path={Uri.EscapeDataString(path)}", cancellationToken);
    }

    public async Task WriteContentAsync(string path, byte[] content, bool createParents = false, string? ifMatch = null, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, $"/v1/fs/content?path={Uri.EscapeDataString(path)}&createParents={createParents}")
        {
            Content = new ByteArrayContent(content)
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        if (!string.IsNullOrWhiteSpace(ifMatch))
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task WriteAsync(string path, string content, string encoding = "utf-8", bool createParents = false, string? ifMatch = null, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"/v1/fs/write?path={Uri.EscapeDataString(path)}",
            new { encoding, content, createParents, ifMatch },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task MakeDirectoryAsync(string path, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/v1/fs/mkdir", new { path }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string path, bool recursive = false, string? ifMatch = null, CancellationToken cancellationToken = default)
    {
        var url = $"/v1/fs/delete?path={Uri.EscapeDataString(path)}&recursive={recursive}";
        if (!string.IsNullOrWhiteSpace(ifMatch))
        {
            url += $"&ifMatch={Uri.EscapeDataString(ifMatch)}";
        }

        var response = await httpClient.DeleteAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RenameAsync(string sourcePath, string targetPath, string? sourceIfMatch = null, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "/v1/fs/rename",
            new { sourcePath, targetPath, sourceIfMatch },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RestoreVersionAsync(string path, long versionId, string? ifMatch = null, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "/v1/fs/restore",
            new { path, versionId, ifMatch },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task PinVersionAsync(long versionId, string reason, DateTimeOffset? expiresAt = null, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/v1/fs/versions/{versionId}/pin", new { reason, expiresAt }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UnpinVersionAsync(long versionId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"/v1/fs/versions/{versionId}/pin", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

public sealed record MountCachePolicy(
    string Mode,
    int? MaxTtlSeconds = null,
    string? EncryptionKeyRef = null)
{
    public const string NoCache = "no-cache";
    public const string MetadataOnly = "metadata-only";
    public const string EncryptedContent = "encrypted-content";
}
