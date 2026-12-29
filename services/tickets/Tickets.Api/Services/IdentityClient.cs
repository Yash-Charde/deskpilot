using System.Net;

namespace Tickets.Api.Services;

public record AgentInfo(Guid Id, string FullName);
public record CustomerInfo(Guid Id, string FullName);

public class IdentityUnavailableException(Exception inner) : Exception("Identity did not answer.", inner);

public class IdentityClient(HttpClient http)
{
    public Task<AgentInfo?> GetAgentAsync(Guid id, string authorization, CancellationToken cancellationToken) =>
        GetAsync<AgentInfo>($"api/agents/{id}", authorization, cancellationToken);

    public Task<CustomerInfo?> GetCustomerAsync(Guid id, string authorization, CancellationToken cancellationToken) =>
        GetAsync<CustomerInfo>($"api/customers/{id}", authorization, cancellationToken);

    private async Task<T?> GetAsync<T>(string path, string authorization, CancellationToken cancellationToken) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("Authorization", authorization);

        try
        {
            using var response = await http.SendAsync(request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new IdentityUnavailableException(ex);
        }
    }
}