using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Microsoft.Azure.Management.Storage;
using Microsoft.Azure.Management.Storage.Models;

class Program
{
    static async Task Main(string[] args)
    {
        string subscriptionId = "311b8d37-9f47-416f-bdb7-02de41daa639";
        string resourceGroupName = "my-sdk-rg";
        string storageAccountName = "helloworldstorage75483ab"; // must be globally unique
        string location = "westus"; // e.g., "westus"

        // Authenticate with Azure
        var credential = new DefaultAzureCredential();

        // Initialize Azure ARM client
        var armClient = new ArmClient(credential);

        // Create or get access to the resource group
        var subscription = await armClient.GetDefaultSubscriptionAsync();

        var resourceGroup = await subscription.GetResourceGroups()
            .CreateOrUpdateAsync(
                Azure.WaitUntil.Completed,
                resourceGroupName,
                new ResourceGroupData(location)
            );

        // Initialize the storage management client
        var storageManagementClient = new StorageManagementClient(subscriptionId, credential);

        // Create a storage account
        var storageAccountData = new StorageAccountCreateParameters
        {
            Location = location,
            Sku = new Sku
            {
                Name = SkuName.StandardLRS
            },
            Kind = Kind.StorageV2 // supports Blob storage
        };

        // Start creating storage account
        var storageAccount = await storageManagementClient.StorageAccounts
            .StartCreateAsync(resourceGroupName, storageAccountName, storageAccountData);

        Console.WriteLine("Storage account created successfully.");
    }
}