using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

public class AzureDevOpsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AzureDevOpsService> _logger;
    public AzureDevOpsService(HttpClient httpClient, ILogger<AzureDevOpsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<int> TriggerPipelineAsync(string organization, string project, int pipelineId, string pat)
    {
        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

        var url = $"https://dev.azure.com/{organization}/{project}/_apis/pipelines/{pipelineId}/runs?api-version=7.1";

        var request = new HttpRequestMessage(HttpMethod.Post, url);

        request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();

        var document = JsonDocument.Parse(json);

        return document.RootElement.GetProperty("id").GetInt32();
    }


    public async Task<string> GetPipelineStatusAsync(string organization, string project, int pipelineId, int runId)
    {
        var url = $"https://dev.azure.com/{organization}/{project}/_apis/pipelines/{pipelineId}/runs/{runId}?api-version=7.1";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("state").GetString();
    }
}