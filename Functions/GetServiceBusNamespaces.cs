using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace AgentDeploymentFunction;

public class GetServiceBusNamespaces
{
    private readonly AzureResourceService _service;
    public GetServiceBusNamespaces(AzureResourceService service)
    {
        _service = service;
    }

    [Function("GetServiceBusNamespaces")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var request = JsonSerializer.Deserialize<SubscriptionRequest>(body);
        var namespaces = await _service.GetServiceBusNamespacesAsync(request.SubscriptionId);
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(namespaces);
        return response;
    }
}