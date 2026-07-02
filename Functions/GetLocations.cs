using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace AgentDeploymentFunction;

public class GetLocations
{
    private readonly AzureResourceService _service;
    public GetLocations(AzureResourceService service)
    {
        _service = service;
    }

    [Function("GetLocations")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(_service.GetLocations());
        return response;
    }
}