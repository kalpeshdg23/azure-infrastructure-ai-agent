using System.Text.Json.Serialization;
using Newtonsoft.Json;

public class SubscriptionRequest
{
    [JsonPropertyName("subscriptionId")]
    public string SubscriptionId { get; set; }
}