using System.Net;

namespace Tickets.Api.Services;

public record AgentInfo(Guid Id, string FullName);

public class IdentityClient(HttpClient http)
{
    public async Task<AgentInfo?> GetAgentAsync(Guid id, string authorization, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/agents/{id}");

        request.Headers.Add("Authorization", authorization);

        using var response = await http.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AgentInfo>(cancellationToken);
    }
}