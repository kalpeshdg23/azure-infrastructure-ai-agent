using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
namespace AgentDeploymentFunction;

public class GetAppServicePlans
{
    private readonly AzureResourceService _service;
    public GetAppServicePlans(AzureResourceService service)
    {
        _service = service;
    }

    [Function("GetAppServicePlans")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var request = JsonSerializer.Deserialize<AppServicePlanRequest>(body);
        var result = await _service.GetAppServicePlansAsync(request.SubscriptionId, request.ResourceGroup);
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(result);
        return response;
    }
}