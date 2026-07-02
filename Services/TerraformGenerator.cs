using System.Data.Common;
using System.Formats.Tar;
using System.Text.RegularExpressions;

public class TerraformGenerator
{
    public string Generate(DeployRequest request)
    {
        return request.ResourceType.ToLower() switch
        {
            "resourcegroup" => GenerateResourceGroup(request),
            "storageaccount" => GenerateStorageAccount(request),
            "keyvault" => GenerateKeyVault(request),
            "functionapp" => GenerateFunctionApp(request),
            "appservice" => GenerateAppService(request),
            "sqldatabase" => GenerateSqlDatabase(request),
            "logicapp" => GenerateLogicApp(request),
            "virtualnetwork" => GenerateVirtualNetwork(request),
            "virtualmachine" => GenerateVirtualMachine(request),
            "kubenetes" => GenerateAKS(request),
            "containerinstance" => GenerateContainerInstance(request),
            "servicebusnamespace" => GenerateServiceBusNamespace(request),
            "servicebusqueue" => GenerateServiceBusQueue(request),
            "servicebustopic" => GenerateServiceBusTopic(request),
            "apim" => GenerateApiManagement(request),
            "loganalyticsworkspace" => GenerateLogAnalyticsWorkspace(request),
            "appinsight" => GenerateAppInsight(request),
            "actiongroup" => GenerateAzureActionGroup(request),
            "alert" => GenerateAzureAlert(request),
            _ => throw new NotSupportedException(
                $"Resource type {request.ResourceType} not supported")
        };
    }

    private string GenerateResourceGroup(DeployRequest request)
    {
        return $@"
            resource ""azurerm_resource_group"" ""{request.ResourceName}"" {{
                name     = ""{request.ResourceName}""
                location = ""{request.Location}""
            }}";
    }

    private string GenerateStorageAccount(DeployRequest request)
    {
        return $@"
            resource ""azurerm_storage_account"" ""{request.ResourceName}"" {{
                name = ""{request.ResourceName}""
                resource_group_name = ""{request.ResourceGroup}""
                location = ""{request.Location}""
                account_tier = ""Standard""
                account_replication_type = ""LRS""
            }}
        ";
    }

    public string GenerateFunctionApp(DeployRequest request)
    {
        /*return request.Sku?.ToLower() == "consumption"
            ? GenerateFunctionAppConsumption(request) : 
            request.Sku?.ToLower() == "premium" ? GenerateFunctionAppPremium(request)  
            : GenerateFunctionAppAppServicePlan(request);*/
        return GenerateFunctionAppConsumption(request);
    }

    public string GenerateFunctionAppPremium(DeployRequest request)
    {
        return $@"
            resource ""azurerm_service_plan"" ""asp_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}-plan""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            os_type             = ""Windows""
            sku_name            = ""Y1""
        }}

        resource ""azurerm_storage_account"" ""sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}"" {{
            name                     = ""{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}sa""
            resource_group_name      = ""{request.ResourceGroup}""
            location                 = ""{request.Location}""
            account_tier             = ""Standard""
            account_replication_type = ""LRS""
        }}

        resource ""azurerm_windows_function_app"" ""func_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            service_plan_id     = azurerm_service_plan.asp_{request.ResourceName}.id

            storage_account_name       = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.name
            storage_account_access_key = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.primary_access_key

            site_config {{
                application_stack {{
                    dotnet_version = ""v8.0""
                }}
            }}

            app_settings = {{
                FUNCTIONS_WORKER_RUNTIME = ""dotnet-isolated""
            }}
        }}
        ";
    }

    public string GenerateFunctionAppConsumption(DeployRequest request)
    {
        if (request.UseExistingAppServicePlan == true)
        {
            return $@"
            data ""azurerm_service_plan"" ""existing_plan"" {{
                name                = ""{request.AppServicePlanName}""
                resource_group_name = ""{request.ResourceGroup}""            
            }}

            resource ""azurerm_storage_account"" ""sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}"" {{
                name                     = ""{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}sa""
                resource_group_name      = ""{request.ResourceGroup}""
                location                 = ""{request.Location}""
                account_tier             = ""Standard""
                account_replication_type = ""LRS""
            }}

            resource ""azurerm_windows_function_app"" ""func_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                service_plan_id     = data.azurerm_service_plan.existing_plan.id

                storage_account_name       = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.name
                storage_account_access_key = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.primary_access_key

                site_config {{
                    application_stack {{
                        dotnet_version = ""v8.0""
                    }}
                }}

                app_settings = {{
                    FUNCTIONS_WORKER_RUNTIME = ""dotnet-isolated""
                }}
            }}
            ";
        }
        else
        {
            return $@"
            resource ""azurerm_service_plan"" ""asp_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}-plan""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                os_type             = ""Windows""
                sku_name            = ""{request.Sku}""
            }}
            
            resource ""azurerm_storage_account"" ""sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}"" {{
                name                     = ""{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}sa""
                resource_group_name      = ""{request.ResourceGroup}""
                location                 = ""{request.Location}""
                account_tier             = ""Standard""
                account_replication_type = ""LRS""
            }}

            resource ""azurerm_windows_function_app"" ""func_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                service_plan_id     = azurerm_service_plan.asp_{request.ResourceName}.id

                storage_account_name       = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.name
                storage_account_access_key = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.primary_access_key

                site_config {{
                    application_stack {{
                        dotnet_version = ""v8.0""
                    }}
                }}

                app_settings = {{
                    FUNCTIONS_WORKER_RUNTIME = ""dotnet-isolated""
                }}
            }}
            ";
        }
    }

    public string GenerateFunctionAppAppServicePlan(DeployRequest request)
    {
        return $@"
            resource ""azurerm_service_plan"" ""asp_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}-plan""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                os_type             = ""Windows""
                sku_name            = ""Y1""
            }}

            resource ""azurerm_storage_account"" ""sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}"" {{
                name                     = ""{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}sa""
                resource_group_name      = ""{request.ResourceGroup}""
                location                 = ""{request.Location}""
                account_tier             = ""Standard""
                account_replication_type = ""LRS""
            }}

            resource ""azurerm_windows_function_app"" ""func_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                service_plan_id     = azurerm_service_plan.asp_{request.ResourceName}.id

                storage_account_name       = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.name
                storage_account_access_key = azurerm_storage_account.sa_{Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "")}.primary_access_key

                site_config {{
                    application_stack {{
                        dotnet_version = ""v8.0""
                    }}
                }}

                app_settings = {{
                    FUNCTIONS_WORKER_RUNTIME = ""dotnet-isolated""
                }}
            }}
            ";
    }

    public string GenerateAppService(DeployRequest request)
    {
        if (request.UseExistingAppServicePlan == true)
        {
            return $@"
                data ""azurerm_service_plan"" ""existing_plan"" {{
                    name                = ""{request.AppServicePlanName}-plan""
                    resource_group_name = ""{request.ResourceGroup}""
                }}

                resource ""azurerm_windows_web_app"" ""webapp_{request.ResourceName}"" {{
                    name                = ""{request.ResourceName}""
                    location            = ""{request.Location}""
                    resource_group_name = ""{request.ResourceGroup}""
                    service_plan_id     = data.azurerm_service_plan.existing_plan.id

                    site_config {{
                        always_on = true
                    }}
                }}
            ";
        }
        else
        {
            return $@"
                resource ""azurerm_service_plan"" ""plan_{request.ResourceName}"" {{
                    name                = ""{request.ResourceName}-plan""
                    location            = ""{request.Location}""
                    resource_group_name = ""{request.ResourceGroup}""
                    os_type             = ""Windows""
                    sku_name            = ""B1""
                }}

                resource ""azurerm_windows_web_app"" ""webapp_{request.ResourceName}"" {{
                    name                = ""{request.ResourceName}""
                    location            = ""{request.Location}""
                    resource_group_name = ""{request.ResourceGroup}""
                    service_plan_id     = azurerm_service_plan.plan_{request.ResourceName}.id

                    site_config {{
                        always_on = true
                    }}
                }}
            ";
        }
    }

    public string GenerateKeyVault(DeployRequest request)
    {
        return $@"
        data ""azurerm_client_config"" ""current_{request.ResourceName}"" {{}}

        resource ""azurerm_key_vault"" ""kv_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            tenant_id           = data.azurerm_client_config.current_{request.ResourceName}.tenant_id
            sku_name            = ""standard""
        }}
        ";
    }

    public string GenerateSqlDatabase(DeployRequest request)
    {
        return $@"
            resource ""azurerm_mssql_server"" ""sqlserver_{request.ResourceName}"" {{
            name                         = ""{request.ResourceName}-server""
            resource_group_name          = ""{request.ResourceGroup}""
            location                     = ""{request.Location}""
            version                      = ""12.0""
            administrator_login          = ""sqladmin""
            administrator_login_password = ""Password@123456""
            }}

            resource ""azurerm_mssql_database"" ""sqldb_{request.ResourceName}"" {{
            name      = ""{request.ResourceName}""
            server_id = azurerm_mssql_server.sqlserver_{request.ResourceName}.id
            }}
            ";
    }

    public string GenerateLogicApp(DeployRequest request)
    {
        return request.Sku?.ToLower() == "standard"
            ? GenerateLogicAppStandard(request)
            : GenerateLogicAppConsumption(request);
    }

    public string GenerateLogicAppConsumption(DeployRequest request)
    {
        return $@"
            resource ""azurerm_logic_app_workflow"" ""logicapp_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
            }}
            ";
    }

    private string GenerateLogicAppStandard(DeployRequest request)
    {
        var resourceId = Regex.Replace(request.ResourceName.ToLowerInvariant(), "[^a-z0-9]", "");
        if (request.UseExistingAppServicePlan == true)
        {
            return $@"
                data ""azurerm_storage_account"" ""sa_{resourceId}"" {{
                    name                     = ""{resourceId}sa""
                    resource_group_name      = ""{request.ResourceGroup}""
                    location                 = ""{request.Location}""
                    account_tier             = ""Standard""
                    account_replication_type = ""LRS""
                }}
                resource ""azurerm_service_plan"" ""existing_plan"" {{
                    name                = ""{request.AppServicePlanName}""
                    resource_group_name = ""{request.ResourceGroup}""
                }}
                resource ""azurerm_logic_app_standard"" ""logic_{request.ResourceName}"" {{
                    name                       = ""{request.ResourceName}""
                    location                   = ""{request.Location}""
                    resource_group_name        = ""{request.ResourceGroup}""
                    app_service_plan_id        = data.azurerm_service_plan.existing_plan.id
                    storage_account_name       = azurerm_storage_account.sa_{resourceId}.name
                    storage_account_access_key = azurerm_storage_account.sa_{resourceId}.primary_access_key
                    version = ""~4""
                }}
            ";
        }
        else
        {
            return $@"
                resource ""azurerm_storage_account"" ""sa_{resourceId}"" {{
                    name                     = ""{resourceId}sa""
                    resource_group_name      = ""{request.ResourceGroup}""
                    location                 = ""{request.Location}""
                    account_tier             = ""Standard""
                    account_replication_type = ""LRS""
                }}
                resource ""azurerm_service_plan"" ""plan_{request.ResourceName}"" {{
                    name                = ""{request.ResourceName}-plan""
                    location            = ""{request.Location}""
                    resource_group_name = ""{request.ResourceGroup}""
                    os_type  = ""Windows""
                    sku_name = ""WS1""
                }}
                resource ""azurerm_logic_app_standard"" ""logic_{request.ResourceName}"" {{
                    name                       = ""{request.ResourceName}""
                    location                   = ""{request.Location}""
                    resource_group_name        = ""{request.ResourceGroup}""
                    app_service_plan_id        = azurerm_service_plan.plan_{request.ResourceName}.id
                    storage_account_name       = azurerm_storage_account.sa_{resourceId}.name
                    storage_account_access_key = azurerm_storage_account.sa_{resourceId}.primary_access_key
                    version = ""~4""
                }}
            ";
        }
    }

    public string GenerateVirtualNetwork(DeployRequest request)
    {
        return $@"
            resource ""azurerm_virtual_network"" ""vnet_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                address_space       = [""10.0.0.0/16""]
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
            }}
            ";
    }

    public string GenerateSubnet(
        string subnetName,
        string vnetName,
        string rg)
    {
        return $@"
            resource ""azurerm_subnet"" ""subnet_{subnetName}"" {{
                name                 = ""{subnetName}""
                resource_group_name  = ""{rg}""
                virtual_network_name = ""{vnetName}""
                address_prefixes     = [""10.0.1.0/24""]
            }}
            ";
    }

    public string GenerateVirtualMachine(DeployRequest request)
    {
        return $@"
            resource ""azurerm_windows_virtual_machine"" ""vm_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                size                = ""Standard_B2s""

                admin_username = ""azureuser""
                admin_password = ""Password@123456""
            }}
            ";
    }

    public string GenerateAKS(DeployRequest request)
    {
        return $@"
            resource ""azurerm_kubernetes_cluster"" ""aks_{request.ResourceName}"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""

                default_node_pool {{
                    name       = ""default""
                    node_count = 1
                    vm_size    = ""Standard_DS2_v2""
                }}

                identity {{
                    type = ""SystemAssigned""
                }}
            }}
        ";
    }

    public string GenerateContainerInstance(DeployRequest request)
    {
        return $@"
            resource ""azurerm_container_group"" ""aci_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            ip_address_type     = ""Public""
            os_type             = ""Linux""

            container {{
                name   = ""nginx""
                image  = ""nginx:latest""
                cpu    = ""1""
                memory = ""1.5""

                ports {{
                port     = 80
                protocol = ""TCP""
                }}
            }}
            }}
            ";
    }

    public string GenerateServiceBusNamespace(DeployRequest request)
    {
        return $@"
            resource ""azurerm_servicebus_namespace"" ""sb_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            sku                 = ""Standard""
            }}
            ";
    }

    public string GenerateServiceBusQueue(DeployRequest request)
    {
        return $@"
            data ""azurerm_servicebus_namespace"" ""existing_{request.ServiceBusNamespace}"" {{
                name = ""{request.ServiceBusNamespace}""
                resource_group_name = ""{request.ResourceGroup}""
            }}
            resource ""azurerm_servicebus_queue"" ""queue_{request.QueueName}"" {{
                name         = ""{request.QueueName}""
                namespace_id = data.azurerm_servicebus_namespace.existing_{request.ServiceBusNamespace}.id
            }}
            ";
    }

    public string GenerateServiceBusTopic(DeployRequest request)
    {
        return $@"
            data ""azurerm_servicebus_namespace"" ""existing_{request.ServiceBusNamespace}"" {{
                name = ""{request.ServiceBusNamespace}""
                resource_group_name = ""{request.ResourceGroup}""
            }}
            
            resource ""azurerm_servicebus_topic"" ""topic_{request.TopicName}"" {{
                name         = ""{request.TopicName}""
                namespace_id = data.azurerm_servicebus_namespace.existing_{request.ServiceBusNamespace}.id
            }}
            ";
    }

    public string GenerateEventHub(DeployRequest request)
    {
        return $@"
            resource ""azurerm_eventhub"" ""hub_{request.ResourceName}"" {{
            name              = ""{request.ResourceName}""
            namespace_name    = azurerm_eventhub_namespace.ns.name
            resource_group_name = azurerm_eventhub_namespace.ns.resource_group_name
            partition_count   = 2
            message_retention = 1
            }}
            ";
    }

    public string GenerateLogAnalyticsWorkspace(DeployRequest request)
    {
        return $@"
            resource ""azurerm_log_analytics_workspace"" ""law_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            sku                 = ""PerGB2018""
            }}
            ";
    }

    public string GenerateAppInsight(DeployRequest request)
    {
        return $@"
            resource ""azurerm_application_insights"" ""appi_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            location            = ""{request.Location}""
            resource_group_name = ""{request.ResourceGroup}""
            application_type    = ""web""
            }}
            ";
    }

    public string GenerateAzureActionGroup(DeployRequest request)
    {
        return $@"
            resource ""azurerm_monitor_action_group"" ""ag_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            resource_group_name = ""{request.ResourceGroup}""
            short_name          = ""alerts""
            }}
            ";
    }

    public string GenerateAzureAlert(DeployRequest request)
    {
        return $@"
            resource ""azurerm_monitor_metric_alert"" ""alert_{request.ResourceName}"" {{
            name                = ""{request.ResourceName}""
            resource_group_name = ""{request.ResourceGroup}""
            scopes              = [azurerm_application_insights.appi_{request.ResourceName}.id]

            criteria {{
                metric_namespace = ""microsoft.insights/components""
                metric_name      = ""requests/count""
                aggregation      = ""Total""
                operator         = ""GreaterThan""
                threshold        = 100
            }}

            action {{
                action_group_id = azurerm_monitor_action_group.ag_{request.ResourceName}.id
            }}
            }}
            ";
    }

    public string GenerateApiManagement(DeployRequest request)
    {
        string apimSku = request.ApimSku?.ToLower() switch
        {
            "developer" => "Developer_1",
            "basic" => "Basic_1",
            "standard" => "Standard_1",
            "premium" => "Premium_1",
            "consumption" => "Consumption_0",
            _  => "Developer_1"
        };
        return $@"
            resource ""azurerm_api_management"" ""apim"" {{
                name                = ""{request.ResourceName}""
                location            = ""{request.Location}""
                resource_group_name = ""{request.ResourceGroup}""
                publisher_name      = ""{request.PublisherName}""
                publisher_email     = ""{request.PublisherEmail}""
                sku_name            = ""{apimSku}""
                identity {{
                    type = ""SystemAssigned""
                }}
            }}
        ";
    }
}