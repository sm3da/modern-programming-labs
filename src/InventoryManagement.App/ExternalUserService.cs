using System.Net.Http.Json;

public class ExternalUserService
{
    private readonly HttpClient _client;

    public ExternalUserService(HttpClient client)
    {
        _client = client;
    }

    public async Task<ExternalUser?> GetUserAsync(
        int id, CancellationToken token)
    {
        return await _client.GetFromJsonAsync<ExternalUser>(
            $"users/{id}", token);
    }
}