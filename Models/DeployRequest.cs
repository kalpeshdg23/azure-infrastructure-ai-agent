public class DeployRequest
{
    public string ResourceType { get; set; }
    public string ResourceName { get; set; }
    public string Location { get; set; }
    public string ResourceGroup { get; set; }
    public string? Sku { get; set; }
    public string? QueueName { get; set; }
    public string? TopicName { get; set; }
    public string? ServiceBusNamespace { get; set; }
    public string? AppServicePlanName { get; set; }
    public bool UseExistingAppServicePlan { get; set; }
    public string? ApimSku { get; set; }
    public string? PublisherName { get; set; }
    public string? PublisherEmail { get; set; }
}