using System.Net;
using System.Net.Mime;
using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;

namespace AgentDeploymentFunction;

public class DeployResource
{
    private readonly ILogger<DeployResource> _logger;
    private readonly TerraformGenerator _generator;
    private readonly GitService _gitService;
    private readonly AzureDevOpsService _pipelineService;
    private readonly DeploymentStore _store;

    public DeployResource(ILogger<DeployResource> logger, TerraformGenerator generator, GitService gitService,
        AzureDevOpsService pipelineService, DeploymentStore store)
    {
        _logger = logger;
        _generator = generator;
        _gitService = gitService;
        _pipelineService = pipelineService;
        _store = store;
    }

    [Function("DeployResource")]
    [OpenApiOperation(operationId: "DeployResource", tags: new[] { "Deployment" })]
    [OpenApiRequestBody("application/json", typeof(DeployRequest))]
    [OpenApiResponseWithBody(System.Net.HttpStatusCode.OK, "application/json", typeof(string))]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();

        var request = JsonConvert.DeserializeObject<DeployRequest>(body);

        string terraform = _generator.Generate(request);

        string fileName = $"{request.ResourceType}-{request.ResourceName}.tf";

        await _gitService.CommitTerraformFileAsync(
            organization: "ReleaseTest-K",
            project: "KPMG-AgenticAI-Demo",
            repositoryId: "3db92ae4-cc5d-440d-9b78-734b0b23bb39",
            pat: Environment.GetEnvironmentVariable("DevOpsPAT"),
            fileName: fileName,
            terraformContent: terraform);

        var runId = await _pipelineService.TriggerPipelineAsync(
            organization: "ReleaseTest-K",
            project: "KPMG-AgenticAI-Demo",
            pipelineId: 5,
            pat: Environment.GetEnvironmentVariable("DevOpsPAT"));

        var response = req.CreateResponse(HttpStatusCode.OK);

        var deploymentId = Guid.NewGuid().ToString();

        _store.Save(new DeploymentRecord
        {
            DeploymentId = deploymentId,
            PipelineRunId = runId,
            Status = "Queue"
        });

        await response.WriteAsJsonAsync(new
        {
            deploymentId,
            pipelineRunId = runId,
            Status = "Queued"
        });

        return response;
    }
}