using Azure.Identity;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.ServiceBus;
using Azure.ResourceManager.AppService;

public class AzureResourceService
{
    private readonly ArmClient _armClient;
    public AzureResourceService()
    {
        _armClient = new ArmClient(new DefaultAzureCredential());
    }
    public async Task<List<object>> GetSubscriptionsAsync()
    {
        var subscriptions = new List<object>();
        await foreach (var sub in _armClient.GetSubscriptions().GetAllAsync())
        {
            subscriptions.Add(new
            {
                Id = sub.Data.SubscriptionId,
                Name = sub.Data.DisplayName
            });
        }
        return subscriptions;
    }

    public async Task<List<string>> GetResourceGroupsAsync(string subscriptionId)
    {
        var resourceGroups = new List<string>();
        var subscription = _armClient.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId));
        await foreach (var rg in subscription.GetResourceGroups().GetAllAsync())
        {
            resourceGroups.Add(rg.Data.Name);
        }
        return resourceGroups;
    }

    public List<string> GetLocations()
    {
        return new()
        {
            "East US",
            "East US 2",
            "Central India",
            "West Europe",
            "UK South",
            "Southeast Asia"
        };
    }

    public async Task<List<string>> GetServiceBusNamespacesAsync(string subscriptionId)
    {
        var result = new List<string>();
        var subscription = _armClient.GetSubscriptionResource(new ResourceIdentifier($"/subscriptions/{subscriptionId}"));
        await foreach (var rg in subscription.GetResourceGroups().GetAllAsync())
        {
            await foreach (var ns in rg.GetServiceBusNamespaces().GetAllAsync())
            {
                result.Add(ns.Data.Name);
            }
        }
        return result;
    }

    public async Task<List<AppServicePlanDto>> GetAppServicePlansAsync(string subscriptionId, string resourceGroup)
    {
        var result = new List<AppServicePlanDto>();
        var subscription = _armClient.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(subscriptionId));
        var rg = await subscription.GetResourceGroups().GetAsync(resourceGroup);
        await foreach (var plan in rg.Value.GetAppServicePlans().GetAllAsync())
        {
            result.Add(
                new AppServicePlanDto
                {
                    Name = plan.Data.Name,
                    Sku = plan.Data.Sku.Name,
                    Kind = plan.Data.Kind,
                    Location = plan.Data.Location
                });
        }
        return result;
    }
}