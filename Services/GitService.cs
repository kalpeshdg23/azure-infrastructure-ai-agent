using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

public class GitService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GitService> _logger;
    public GitService(HttpClient httpClient, ILogger<GitService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task CommitTerraformFileAsync(string organization, string project, string repositoryId,
        string pat, string fileName, string terraformContent)
    {
        var latestCommitId = await GetLatestCommitIdAsync(organization, project, repositoryId, pat);

        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

        var payload = new
        {
            refUpdates = new[]
            {
                new
                {
                    name = "refs/heads/main",
                    oldObjectId = latestCommitId
                }
            },
            commits = new[]
            {
                new
                {
                    comment = $"AI deployment - {fileName}",
                    changes = new[]
                    {
                        new
                        {
                            changeType = "add",
                            item = new
                            {
                                path = $"/{fileName}"
                            },
                            newContent = new
                            {
                                content = terraformContent,
                                contentType = "rawtext"
                            }
                        }
                    }
                }
            }
        };

        var url = $"https://dev.azure.com/{organization}/{project}/_apis/git/repositories/{repositoryId}/pushes?api-version=7.1";

        var json = JsonConvert.SerializeObject(payload);

        _logger.LogInformation(json);

        var response = await _httpClient.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
        
        response.EnsureSuccessStatusCode();
    }

    public async Task<string> GetLatestCommitIdAsync(string organization, string project, string repositoryId,
        string pat)
    {
        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

        var url = $"https://dev.azure.com/{organization}/{project}/_apis/git/repositories/{repositoryId}/refs?filter=heads/main&api-version=7.1";

        var response = await _httpClient.GetAsync(url);

        var content = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        dynamic result = JsonConvert.DeserializeObject(content);

        return result.value[0].objectId.ToString();
    }
}