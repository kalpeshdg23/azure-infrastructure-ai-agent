using System.Text.Json.Serialization;
public class DeploymentStatusRequest
{
    [JsonPropertyName("deploymentId")]
    public string DeploymentId { get; set; }
}