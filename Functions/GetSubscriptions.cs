using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace AgentDeploymentFunction;

public class GetSubscriptions
{
    private readonly AzureResourceService _service;
    private readonly ILogger<GetResourceGroups> _logger;
    public GetSubscriptions(AzureResourceService service, ILogger<GetResourceGroups> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function("GetSubscriptions")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        try
        {
            var subscriptions = await _service.GetSubscriptionsAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(subscriptions);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            var response = req.CreateResponse(HttpStatusCode.InternalServerError);
            await response.WriteStringAsync("An unexpected error occurred");

            return response;
        }
    }
}