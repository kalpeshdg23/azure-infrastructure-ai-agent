using System.Text.Json.Serialization;
public class AppServicePlanRequest
{
    [JsonPropertyName("subscriptionId")]
    public string SubscriptionId { get; set; }
    [JsonPropertyName("resourceGroup")]
    public string ResourceGroup { get; set; }
}