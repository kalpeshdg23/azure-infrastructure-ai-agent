using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace AgentDeploymentFunction;

public class GetResourceGroups
{
    private readonly AzureResourceService _service;
    private readonly ILogger<GetResourceGroups> _logger;
    public GetResourceGroups(AzureResourceService service, ILogger<GetResourceGroups> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function("GetResourceGroups")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        try
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var request = JsonSerializer.Deserialize<SubscriptionRequest>(body);

            var resourceGroups = await _service.GetResourceGroupsAsync(request.SubscriptionId);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(resourceGroups);
            return response;
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            var response = req.CreateResponse(HttpStatusCode.InternalServerError);
            await response.WriteStringAsync("An unexpected error occurred");

            return response;
        }
    }
}