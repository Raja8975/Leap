# LEAP412: WindowsAzure.Storage is deprecated and no longer gets fixes

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- WindowsAzure.Storage is deprecated and no longer gets fixes. Replace it with Azure.Storage.Blobs / Azure.Storage.Queues / Azure.Data.Tables. (package: WindowsAzure.Storage, nuget)
- Microsoft.Azure.Storage.Blob is deprecated and no longer gets fixes. Replace it with Azure.Storage.Blobs. (package: Microsoft.Azure.Storage.Blob, nuget)
- Microsoft.Azure.ServiceBus is deprecated and no longer gets fixes. Replace it with Azure.Messaging.ServiceBus. (package: Microsoft.Azure.ServiceBus, nuget)
- Microsoft.Azure.DocumentDB.Core is deprecated and no longer gets fixes. Replace it with Microsoft.Azure.Cosmos. (package: Microsoft.Azure.DocumentDB.Core, nuget)

## Do this instead

- `use Azure.Storage.Blobs / Azure.Storage.Queues / Azure.Data.Tables`
- `use Azure.Storage.Blobs`
- `use Azure.Messaging.ServiceBus`
- `use Microsoft.Azure.Cosmos`

## Where Leap looks

- NuGet references (.csproj, Directory.Packages.props, packages.config)

## Official guide

- <https://learn.microsoft.com/azure/storage/blobs/storage-quickstart-blobs-dotnet>
- <https://learn.microsoft.com/azure/service-bus-messaging/service-bus-migration-guide>
- <https://learn.microsoft.com/azure/cosmos-db/nosql/migrate-dotnet-v3>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP412": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP412.severity = none`.
