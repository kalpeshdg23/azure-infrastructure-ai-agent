using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace AgentDeploymentFunction;

public class GetDeploymentStatus
{
    private readonly DeploymentStore _store;
    private readonly AzureDevOpsService _devOps;
    private readonly ILogger<GetDeploymentStatus> _logger;

    public GetDeploymentStatus(DeploymentStore store, AzureDevOpsService devOps, ILogger<GetDeploymentStatus> logger)
    {
        _store = store;
        _devOps = devOps;
        _logger = logger;
    }

    [Function("GetDeploymentStatus")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();

        var request = JsonSerializer.Deserialize<DeploymentStatusRequest>(body);

        var deployment = _store.Get(request.DeploymentId);

        if (deployment == null)
        {
            var notFoundResponse = req.CreateResponse(HttpStatusCode.OK);
            await notFoundResponse.WriteAsJsonAsync(
                new
                {
                    status = "Deployment Not Found"
                });
            return notFoundResponse;
        }
        var status = await _devOps.GetPipelineStatusAsync(
                    organization: "ReleaseTest-K",
                    project: "KPMG-AgenticAI-Demo",
                    pipelineId: 5,
                    deployment.PipelineRunId);
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(
            new
            {
                deploymentId = deployment.DeploymentId,
                pipelineRunId = deployment.PipelineRunId,
                status
            });
        return response;
    }
}