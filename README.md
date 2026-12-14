## ⛔Never push sensitive information such as client id's, secrets or keys into repositories including in the README file⛔

# Digital Engagement Email Integration

<img src="https://avatars.githubusercontent.com/u/9841374?s=200&v=4" align="right" alt="UK Government logo">

[![Build Status](https://dev.azure.com/sfa-gov-uk/Digital%20Apprenticeship%20Service/_apis/build/status%2Fdas-digital-engagement-email-integration?repoName=SkillsFundingAgency%2Fdas-digital-engagement-email-integration&branchName=main)](https://sfa-gov-uk.visualstudio.com/Digital%20Apprenticeship%20Service/_build?definitionId=4225)
[![Quality gate](https://sonarcloud.io/api/project_badges/quality_gate?project=SkillsFundingAgency_das-digital-engagement-email-integration)](https://sonarcloud.io/summary/new_code?id=SkillsFundingAgency_das-digital-engagement-email-integration)
[![Jira Project](https://img.shields.io/badge/Jira-Project-blue)](https://skillsfundingagency.atlassian.net/jira/software/c/projects/P2/boards/686/backlog)
[![Confluence Page](https://img.shields.io/badge/Confluence-Project-blue)](https://skillsfundingagency.atlassian.net/wiki/spaces/NDL/folder/4987027481)
[![License](https://img.shields.io/badge/license-MIT-lightgrey.svg?longCache=true&style=flat-square)](https://en.wikipedia.org/wiki/MIT_License)

This Azure Functions solution is part of the Digital Engagement project. It keeps the e-shot email marketing platform in sync with employer contact data held in the DataMart, and imports email campaign performance data from e-shot back into the Campaigns database for reporting.

## How It Works
The solution is an isolated-worker Azure Functions app containing two timer-triggered functions:

* **EmailIntegration** (schedule `EmailIntegrationSchedule`, default daily) - reads each configured DataMart view, maps columns to e-shot fields using the configured `FieldMapping`, splits the data into CSV chunks (`ChunkSizeKB`) and uploads them to e-shot using templated uploads. An import summary report is written to blob storage under `Data-Mart/Lead/`.
* **PerformanceDataImporter** (schedule `PerformanceDataImportSchedule`, default daily) - pages the e-shot OData API for sends completed at least `ImportWindowDays` ago, then bulk inserts the related campaigns, sends, send contacts and contacts into staging tables in the Campaigns database using `SqlBulkCopy`. Already imported sends are tracked so they are not imported again. A performance import report is written to blob storage under `Performance-Import/`.

Azure SQL connections authenticate using a chained token credential (Managed Identity, Azure CLI, Visual Studio Code, Visual Studio) scoped to the configured `TenantId`.

## 🚀 Installation

### Pre-Requisites
* A clone of this repository
* .NET 10 SDK
* An IDE that supports Azure Functions v4 (e.g. Visual Studio)
* Azurite (Azure Storage emulator) for Azure Table Storage configuration
* An Azure Active Directory account with access to the DataMart, signed in through Azure CLI (`az login`)
* An e-shot REST API key

### Config
You can find the latest config file in [das-employer-config repository](https://github.com/SkillsFundingAgency/das-employer-config/blob/master/das-digital-engagement-email-integration/DAS.DigitalEngagement.EmailIntegration.json)

Add it to Azure Table Storage (Azurite) in a table named `Configuration` with:
* PartitionKey: `LOCAL`
* RowKey: `DAS.DigitalEngagement.EmailIntegration_1.0`
* Data: the contents of the config file above, with your connection strings and e-shot API key

In the function project `DAS.DigitalEngagement.EmailIntegration`, if not exist already, add `local.settings.json` file with following content:
```json
{
  "IsEncrypted": false,
  "Values": {
    "ConfigurationStorageConnectionString": "UseDevelopmentStorage=true",
    "ConfigNames": "DAS.DigitalEngagement.EmailIntegration",
    "EnvironmentName": "LOCAL",
    "Version": "1.0",
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "TenantId": "",
    "EmailIntegrationSchedule": "0 0 22 * * *",
    "PerformanceDataImportSchedule": "0 0 1 * * *"
  }
}
```

* `TenantId` - the Azure AD tenant used to acquire tokens for Azure SQL
* `EmailIntegrationSchedule` / `PerformanceDataImportSchedule` - six-field CRON expressions; use a short interval (e.g. `0 */5 * * * *`) to trigger the functions while developing

### Running the tests
```
dotnet test src/DAS.DigitalEngagement.EmailIntegration.sln
```

## Technologies
* .NET 10
* Azure Functions v4 (isolated worker)
* Azure Table Storage
* Azure Blob Storage
* Azure SQL (Dapper, Entity Framework Core, SqlBulkCopy)
* Polly
* CsvHelper
* Application Insights / OpenTelemetry
* NUnit
* Moq
* FluentAssertions
