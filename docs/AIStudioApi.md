# AIStudioApi

## PureCloudPlatform.Client.V2.Api.AIStudioApi

All URIs are relative to *https://api.mypurecloud.com*

| Method | HTTP request | Description |
| ------------- | ------------- | ------------- |
| [**DeleteAgenticVirtualagentJobs**](#DeleteAgenticVirtualagentJobs) | **Delete** /api/v2/agentic/virtualagents/{virtualAgentId}/jobs | Start the deletion of a virtualAgent. |
| [**DeleteConversationsEmailsSummariesSetting**](#DeleteConversationsEmailsSummariesSetting) | **Delete** /api/v2/conversations/emails/summaries/settings/{summarySettingId} | Delete an email summary setting. |
| [**DeleteConversationsSummariesSetting**](#DeleteConversationsSummariesSetting) | **Delete** /api/v2/conversations/summaries/settings/{summarySettingId} | Delete a summary setting. |
| [**DeleteGuideJobs**](#DeleteGuideJobs) | **Delete** /api/v2/guides/{guideId}/jobs | Start the deletion of a guide. |
| [**GetAgenticVirtualagent**](#GetAgenticVirtualagent) | **Get** /api/v2/agentic/virtualagents/{virtualAgentId} | Get virtual agent. |
| [**GetAgenticVirtualagentJob**](#GetAgenticVirtualagentJob) | **Get** /api/v2/agentic/virtualagents/{virtualAgentId}/jobs/{jobId} | Get a virtualAgent job. |
| [**GetAgenticVirtualagentVersion**](#GetAgenticVirtualagentVersion) | **Get** /api/v2/agentic/virtualagents/{virtualAgentId}/versions/{versionId} | Get a virtual agent version. |
| [**GetAgenticVirtualagentVersionJob**](#GetAgenticVirtualagentVersionJob) | **Get** /api/v2/agentic/virtualagents/{virtualAgentId}/versions/{versionId}/jobs/{jobId} | Get the status of the publishing job for this virtual agent version. |
| [**GetAgenticVirtualagents**](#GetAgenticVirtualagents) | **Get** /api/v2/agentic/virtualagents | Get all virtual agents. |
| [**GetConversationsAllSummariesSettings**](#GetConversationsAllSummariesSettings) | **Get** /api/v2/conversations/all/summaries/settings | Get all email and live summary settings. |
| [**GetConversationsEmailsSummariesSetting**](#GetConversationsEmailsSummariesSetting) | **Get** /api/v2/conversations/emails/summaries/settings/{summarySettingId} | Retrieve an email summary setting. |
| [**GetConversationsEmailsSummariesSettings**](#GetConversationsEmailsSummariesSettings) | **Get** /api/v2/conversations/emails/summaries/settings | Get all email summary settings. |
| [**GetConversationsSummariesSetting**](#GetConversationsSummariesSetting) | **Get** /api/v2/conversations/summaries/settings/{summarySettingId} | Receive a summary setting. |
| [**GetConversationsSummariesSettings**](#GetConversationsSummariesSettings) | **Get** /api/v2/conversations/summaries/settings | Get all summary settings. |
| [**GetGuide**](#GetGuide) | **Get** /api/v2/guides/{guideId} | Get guide. |
| [**GetGuideJob**](#GetGuideJob) | **Get** /api/v2/guides/{guideId}/jobs/{jobId} | Get the specified guide deletion job. |
| [**GetGuideVersion**](#GetGuideVersion) | **Get** /api/v2/guides/{guideId}/versions/{versionId} | Get a guide version. |
| [**GetGuideVersionJob**](#GetGuideVersionJob) | **Get** /api/v2/guides/{guideId}/versions/{versionId}/jobs/{jobId} | Get the status of the publishing job for this guide version. |
| [**GetGuides**](#GetGuides) | **Get** /api/v2/guides | Get all guides. |
| [**GetGuidesJob**](#GetGuidesJob) | **Get** /api/v2/guides/jobs/{jobId} | Get the status of the guide content generation job. |
| [**GetGuidesTranscriptsDiscoverySnapshotId**](#GetGuidesTranscriptsDiscoverySnapshotId) | **Get** /api/v2/guides/transcripts/discovery/{snapshotId} | Get the status of a discovery snapshot. |
| [**GetGuidesTranscriptsSnapshotGenerate**](#GetGuidesTranscriptsSnapshotGenerate) | **Get** /api/v2/guides/transcripts/snapshots/{snapshotId}/generate | Get the status of a guide generation job. |
| [**PatchAgenticVirtualagent**](#PatchAgenticVirtualagent) | **Patch** /api/v2/agentic/virtualagents/{virtualAgentId} | Update a virtual agent. |
| [**PatchAgenticVirtualagentVersion**](#PatchAgenticVirtualagentVersion) | **Patch** /api/v2/agentic/virtualagents/{virtualAgentId}/versions/{versionId} | Update a virtual agent version. |
| [**PatchGuide**](#PatchGuide) | **Patch** /api/v2/guides/{guideId} | Update a guide. |
| [**PatchGuideVersion**](#PatchGuideVersion) | **Patch** /api/v2/guides/{guideId}/versions/{versionId} | Update a guide version. |
| [**PostAgenticVirtualagentVersionJobs**](#PostAgenticVirtualagentVersionJobs) | **Post** /api/v2/agentic/virtualagents/{virtualAgentId}/versions/{versionId}/jobs | Start the publishing of a virtual agent version. |
| [**PostAgenticVirtualagentVersions**](#PostAgenticVirtualagentVersions) | **Post** /api/v2/agentic/virtualagents/{virtualAgentId}/versions | Create a virtual agent version. |
| [**PostAgenticVirtualagents**](#PostAgenticVirtualagents) | **Post** /api/v2/agentic/virtualagents | Create a virtual agent. |
| [**PostConversationsEmailsSummariesPreview**](#PostConversationsEmailsSummariesPreview) | **Post** /api/v2/conversations/emails/summaries/preview | Trigger summary preview event generation. |
| [**PostConversationsEmailsSummariesSettings**](#PostConversationsEmailsSummariesSettings) | **Post** /api/v2/conversations/emails/summaries/settings | Create an email summary setting. |
| [**PostConversationsSummariesPreview**](#PostConversationsSummariesPreview) | **Post** /api/v2/conversations/summaries/preview | Trigger summary preview event generation. |
| [**PostConversationsSummariesSettings**](#PostConversationsSummariesSettings) | **Post** /api/v2/conversations/summaries/settings | Create a summary setting. |
| [**PostGuideSessionTurns**](#PostGuideSessionTurns) | **Post** /api/v2/guides/{guideId}/sessions/{guideSessionId}/turns | Add a turn to a guide session. |
| [**PostGuideVersionJobs**](#PostGuideVersionJobs) | **Post** /api/v2/guides/{guideId}/versions/{versionId}/jobs | Start the publishing of a guide version. |
| [**PostGuideVersions**](#PostGuideVersions) | **Post** /api/v2/guides/{guideId}/versions | Create a guide version. |
| [**PostGuides**](#PostGuides) | **Post** /api/v2/guides | Create a guide. |
| [**PostGuidesJobs**](#PostGuidesJobs) | **Post** /api/v2/guides/jobs | Start a guide content generation job. |
| [**PostGuidesTranscriptsDiscovery**](#PostGuidesTranscriptsDiscovery) | **Post** /api/v2/guides/transcripts/discovery | Create a discovery job. |
| [**PostGuidesTranscriptsSnapshotGenerate**](#PostGuidesTranscriptsSnapshotGenerate) | **Post** /api/v2/guides/transcripts/snapshots/{snapshotId}/generate | Create a guide generation job. |
| [**PostGuidesUploads**](#PostGuidesUploads) | **Post** /api/v2/guides/uploads | Generate presigned URL for uploading a file content to generate guide |
| [**PutConversationsEmailsSummariesSetting**](#PutConversationsEmailsSummariesSetting) | **Put** /api/v2/conversations/emails/summaries/settings/{summarySettingId} | Update an email summary setting. |
| [**PutConversationsSummariesSetting**](#PutConversationsSummariesSetting) | **Put** /api/v2/conversations/summaries/settings/{summarySettingId} | Update a summary setting. |



## DeleteAgenticVirtualagentJobs

> [**AgenticVirtualAgentJob**](AgenticVirtualAgentJob) DeleteAgenticVirtualagentJobs (string virtualAgentId)


Start the deletion of a virtualAgent.

Requires ALL permissions: 

* agentic:virtualAgentJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteAgenticVirtualagentJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID

            try
            { 
                // Start the deletion of a virtualAgent.
                AgenticVirtualAgentJob result = apiInstance.DeleteAgenticVirtualagentJobs(virtualAgentId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.DeleteAgenticVirtualagentJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |

### Return type

[**AgenticVirtualAgentJob**](AgenticVirtualAgentJob)


## DeleteConversationsEmailsSummariesSetting

> void DeleteConversationsEmailsSummariesSetting (string summarySettingId)


Delete an email summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteConversationsEmailsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id

            try
            { 
                // Delete an email summary setting.
                apiInstance.DeleteConversationsEmailsSummariesSetting(summarySettingId);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.DeleteConversationsEmailsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |

### Return type

void (empty response body)


## DeleteConversationsSummariesSetting

> void DeleteConversationsSummariesSetting (string summarySettingId)


Delete a summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteConversationsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id

            try
            { 
                // Delete a summary setting.
                apiInstance.DeleteConversationsSummariesSetting(summarySettingId);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.DeleteConversationsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |

### Return type

void (empty response body)


## DeleteGuideJobs

> [**GuideJob**](GuideJob) DeleteGuideJobs (string guideId)


Start the deletion of a guide.

Requires ALL permissions: 

* aiStudio:guideJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteGuideJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID

            try
            { 
                // Start the deletion of a guide.
                GuideJob result = apiInstance.DeleteGuideJobs(guideId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.DeleteGuideJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |

### Return type

[**GuideJob**](GuideJob)


## GetAgenticVirtualagent

> [**AgenticVirtualAgent**](AgenticVirtualAgent) GetAgenticVirtualagent (string virtualAgentId)


Get virtual agent.

Requires ALL permissions: 

* agentic:virtualAgent:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetAgenticVirtualagentExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID

            try
            { 
                // Get virtual agent.
                AgenticVirtualAgent result = apiInstance.GetAgenticVirtualagent(virtualAgentId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetAgenticVirtualagent: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |

### Return type

[**AgenticVirtualAgent**](AgenticVirtualAgent)


## GetAgenticVirtualagentJob

> [**AgenticVirtualAgentJob**](AgenticVirtualAgentJob) GetAgenticVirtualagentJob (string virtualAgentId, string jobId)


Get a virtualAgent job.

Requires ALL permissions: 

* agentic:virtualAgentJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetAgenticVirtualagentJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var jobId = jobId_example;  // string | jobId

            try
            { 
                // Get a virtualAgent job.
                AgenticVirtualAgentJob result = apiInstance.GetAgenticVirtualagentJob(virtualAgentId, jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetAgenticVirtualagentJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **jobId** | **string**| jobId |  |

### Return type

[**AgenticVirtualAgentJob**](AgenticVirtualAgentJob)


## GetAgenticVirtualagentVersion

> [**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion) GetAgenticVirtualagentVersion (string virtualAgentId, string versionId)


Get a virtual agent version.

Requires ALL permissions: 

* agentic:virtualAgentVersion:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetAgenticVirtualagentVersionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var versionId = versionId_example;  // string | Version ID

            try
            { 
                // Get a virtual agent version.
                AgenticVirtualAgentVersion result = apiInstance.GetAgenticVirtualagentVersion(virtualAgentId, versionId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetAgenticVirtualagentVersion: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **versionId** | **string**| Version ID |  |

### Return type

[**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion)


## GetAgenticVirtualagentVersionJob

> [**AgenticVirtualAgentVersionJob**](AgenticVirtualAgentVersionJob) GetAgenticVirtualagentVersionJob (string virtualAgentId, string versionId, string jobId)


Get the status of the publishing job for this virtual agent version.

Requires ALL permissions: 

* agentic:virtualAgentVersionJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetAgenticVirtualagentVersionJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var versionId = versionId_example;  // string | Version ID
            var jobId = jobId_example;  // string | jobId

            try
            { 
                // Get the status of the publishing job for this virtual agent version.
                AgenticVirtualAgentVersionJob result = apiInstance.GetAgenticVirtualagentVersionJob(virtualAgentId, versionId, jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetAgenticVirtualagentVersionJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **versionId** | **string**| Version ID |  |
| **jobId** | **string**| jobId |  |

### Return type

[**AgenticVirtualAgentVersionJob**](AgenticVirtualAgentVersionJob)


## GetAgenticVirtualagents

> [**AgenticVirtualAgentEntityListing**](AgenticVirtualAgentEntityListing) GetAgenticVirtualagents (string name = null, string nameContains = null, string status = null, string sortBy = null, string sortOrder = null, int? pageNumber = null, int? pageSize = null)


Get all virtual agents.

Requires ALL permissions: 

* agentic:virtualAgent:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetAgenticVirtualagentsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var name = name_example;  // string | Filter by matching name - case insensitive. (optional) 
            var nameContains = nameContains_example;  // string | Filter by name contains - case insensitive. (optional) 
            var status = status_example;  // string | Filter by status. (optional) 
            var sortBy = sortBy_example;  // string | Sort by. Default value dateModified. (optional)  (default to dateModified)
            var sortOrder = sortOrder_example;  // string | Sort Order. Default value desc. (optional)  (default to desc)
            var pageNumber = 56;  // int? | Page number. (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. The maximum page size is 100. (optional)  (default to 25)

            try
            { 
                // Get all virtual agents.
                AgenticVirtualAgentEntityListing result = apiInstance.GetAgenticVirtualagents(name, nameContains, status, sortBy, sortOrder, pageNumber, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetAgenticVirtualagents: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **name** | **string**| Filter by matching name - case insensitive. | [optional]  |
| **nameContains** | **string**| Filter by name contains - case insensitive. | [optional]  |
| **status** | **string**| Filter by status. | [optional] <br />**Values**: Draft, Published |
| **sortBy** | **string**| Sort by. Default value dateModified. | [optional] [default to dateModified]<br />**Values**: dateModified, name, status |
| **sortOrder** | **string**| Sort Order. Default value desc. | [optional] [default to desc]<br />**Values**: asc, desc |
| **pageNumber** | **int?**| Page number. | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. The maximum page size is 100. | [optional] [default to 25] |

### Return type

[**AgenticVirtualAgentEntityListing**](AgenticVirtualAgentEntityListing)


## GetConversationsAllSummariesSettings

> [**SummarySettingsList**](SummarySettingsList) GetConversationsAllSummariesSettings (int? pageNumber = null, int? pageSize = null, string name = null, string sortOrder = null, string sortBy = null)


Get all email and live summary settings.

Requires ALL permissions: 

* aiStudio:summaryConfig:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetConversationsAllSummariesSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var pageNumber = 56;  // int? | Page number. (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. The maximum page size is 100. (optional)  (default to 25)
            var name = name_example;  // string | Filter by partially matching name - case insensitive. (optional) 
            var sortOrder = sortOrder_example;  // string | Sort Order. Default value desc. (optional)  (default to desc)
            var sortBy = sortBy_example;  // string | Sort by. Default value dateModified. (optional)  (default to dateModified)

            try
            { 
                // Get all email and live summary settings.
                SummarySettingsList result = apiInstance.GetConversationsAllSummariesSettings(pageNumber, pageSize, name, sortOrder, sortBy);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetConversationsAllSummariesSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **pageNumber** | **int?**| Page number. | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. The maximum page size is 100. | [optional] [default to 25] |
| **name** | **string**| Filter by partially matching name - case insensitive. | [optional]  |
| **sortOrder** | **string**| Sort Order. Default value desc. | [optional] [default to desc]<br />**Values**: asc, desc |
| **sortBy** | **string**| Sort by. Default value dateModified. | [optional] [default to dateModified]<br />**Values**: dateModified, name, interactionType |

### Return type

[**SummarySettingsList**](SummarySettingsList)


## GetConversationsEmailsSummariesSetting

> [**EmailSummarySetting**](EmailSummarySetting) GetConversationsEmailsSummariesSetting (string summarySettingId)


Retrieve an email summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetConversationsEmailsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id

            try
            { 
                // Retrieve an email summary setting.
                EmailSummarySetting result = apiInstance.GetConversationsEmailsSummariesSetting(summarySettingId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetConversationsEmailsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |

### Return type

[**EmailSummarySetting**](EmailSummarySetting)


## GetConversationsEmailsSummariesSettings

> [**EmailSummarySettingEntityListing**](EmailSummarySettingEntityListing) GetConversationsEmailsSummariesSettings (int? pageNumber = null, int? pageSize = null, string name = null, string sortOrder = null, string language = null, string sortBy = null)


Get all email summary settings.

Requires ALL permissions: 

* aiStudio:summaryConfig:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetConversationsEmailsSummariesSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var pageNumber = 56;  // int? | Page number. (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. The maximum page size is 100. (optional)  (default to 25)
            var name = name_example;  // string | Filter by partially matching name - case insensitive. (optional) 
            var sortOrder = sortOrder_example;  // string | Sort Order. Default value desc. (optional)  (default to desc)
            var language = language_example;  // string | Filter by matching language - case insensitive. (optional) 
            var sortBy = sortBy_example;  // string | Sort by. Default value dateModified. (optional)  (default to dateModified)

            try
            { 
                // Get all email summary settings.
                EmailSummarySettingEntityListing result = apiInstance.GetConversationsEmailsSummariesSettings(pageNumber, pageSize, name, sortOrder, language, sortBy);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetConversationsEmailsSummariesSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **pageNumber** | **int?**| Page number. | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. The maximum page size is 100. | [optional] [default to 25] |
| **name** | **string**| Filter by partially matching name - case insensitive. | [optional]  |
| **sortOrder** | **string**| Sort Order. Default value desc. | [optional] [default to desc]<br />**Values**: asc, desc |
| **language** | **string**| Filter by matching language - case insensitive. | [optional]  |
| **sortBy** | **string**| Sort by. Default value dateModified. | [optional] [default to dateModified]<br />**Values**: dateModified, name |

### Return type

[**EmailSummarySettingEntityListing**](EmailSummarySettingEntityListing)


## GetConversationsSummariesSetting

> [**SummarySetting**](SummarySetting) GetConversationsSummariesSetting (string summarySettingId)


Receive a summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetConversationsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id

            try
            { 
                // Receive a summary setting.
                SummarySetting result = apiInstance.GetConversationsSummariesSetting(summarySettingId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetConversationsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |

### Return type

[**SummarySetting**](SummarySetting)


## GetConversationsSummariesSettings

> [**SummarySettingEntityListing**](SummarySettingEntityListing) GetConversationsSummariesSettings (int? pageNumber = null, int? pageSize = null, string name = null, string sortOrder = null, string language = null, string sortBy = null)


Get all summary settings.

Requires ALL permissions: 

* aiStudio:summaryConfig:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetConversationsSummariesSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var pageNumber = 56;  // int? | Page number. (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. The maximum page size is 100. (optional)  (default to 25)
            var name = name_example;  // string | Filter by partially matching name - case insensitive. (optional) 
            var sortOrder = sortOrder_example;  // string | Sort Order. Default value desc. (optional)  (default to desc)
            var language = language_example;  // string | Filter by matching language - case insensitive. (optional) 
            var sortBy = sortBy_example;  // string | Sort by. Default value dateModified. (optional)  (default to dateModified)

            try
            { 
                // Get all summary settings.
                SummarySettingEntityListing result = apiInstance.GetConversationsSummariesSettings(pageNumber, pageSize, name, sortOrder, language, sortBy);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetConversationsSummariesSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **pageNumber** | **int?**| Page number. | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. The maximum page size is 100. | [optional] [default to 25] |
| **name** | **string**| Filter by partially matching name - case insensitive. | [optional]  |
| **sortOrder** | **string**| Sort Order. Default value desc. | [optional] [default to desc]<br />**Values**: asc, desc |
| **language** | **string**| Filter by matching language - case insensitive. | [optional]  |
| **sortBy** | **string**| Sort by. Default value dateModified. | [optional] [default to dateModified]<br />**Values**: dateModified, name |

### Return type

[**SummarySettingEntityListing**](SummarySettingEntityListing)


## GetGuide

> [**Guide**](Guide) GetGuide (string guideId)


Get guide.

Requires ALL permissions: 

* aiStudio:guide:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuideExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID

            try
            { 
                // Get guide.
                Guide result = apiInstance.GetGuide(guideId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuide: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |

### Return type

[**Guide**](Guide)


## GetGuideJob

> [**GuideJob**](GuideJob) GetGuideJob (string guideId, string jobId)


Get the specified guide deletion job.

Requires ALL permissions: 

* aiStudio:guideJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuideJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var jobId = jobId_example;  // string | jobId

            try
            { 
                // Get the specified guide deletion job.
                GuideJob result = apiInstance.GetGuideJob(guideId, jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuideJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **jobId** | **string**| jobId |  |

### Return type

[**GuideJob**](GuideJob)


## GetGuideVersion

> [**GuideVersion**](GuideVersion) GetGuideVersion (string guideId, string versionId)


Get a guide version.

Requires ALL permissions: 

* aiStudio:guideVersion:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuideVersionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var versionId = versionId_example;  // string | Version ID

            try
            { 
                // Get a guide version.
                GuideVersion result = apiInstance.GetGuideVersion(guideId, versionId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuideVersion: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **versionId** | **string**| Version ID |  |

### Return type

[**GuideVersion**](GuideVersion)


## GetGuideVersionJob

> [**GuideVersionPublishJob**](GuideVersionPublishJob) GetGuideVersionJob (string guideId, string versionId, string jobId)


Get the status of the publishing job for this guide version.

Requires ALL permissions: 

* aiStudio:guideVersionJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuideVersionJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var versionId = versionId_example;  // string | Version ID
            var jobId = jobId_example;  // string | jobId

            try
            { 
                // Get the status of the publishing job for this guide version.
                GuideVersionPublishJob result = apiInstance.GetGuideVersionJob(guideId, versionId, jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuideVersionJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **versionId** | **string**| Version ID |  |
| **jobId** | **string**| jobId |  |

### Return type

[**GuideVersionPublishJob**](GuideVersionPublishJob)


## GetGuides

> [**GuideEntityListing**](GuideEntityListing) GetGuides (string name = null, string nameContains = null, string status = null, string sortBy = null, string sortOrder = null, int? pageNumber = null, int? pageSize = null)


Get all guides.

Requires ALL permissions: 

* aiStudio:guide:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuidesExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var name = name_example;  // string | Filter by matching name - case insensitive. (optional) 
            var nameContains = nameContains_example;  // string | Filter by name contains - case insensitive. (optional) 
            var status = status_example;  // string | Filter by status. (optional) 
            var sortBy = sortBy_example;  // string | Sort by. Default value dateModified. (optional)  (default to dateModified)
            var sortOrder = sortOrder_example;  // string | Sort Order. Default value desc. (optional)  (default to desc)
            var pageNumber = 56;  // int? | Page number. (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. The maximum page size is 100. (optional)  (default to 25)

            try
            { 
                // Get all guides.
                GuideEntityListing result = apiInstance.GetGuides(name, nameContains, status, sortBy, sortOrder, pageNumber, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuides: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **name** | **string**| Filter by matching name - case insensitive. | [optional]  |
| **nameContains** | **string**| Filter by name contains - case insensitive. | [optional]  |
| **status** | **string**| Filter by status. | [optional] <br />**Values**: Published, Draft |
| **sortBy** | **string**| Sort by. Default value dateModified. | [optional] [default to dateModified]<br />**Values**: dateModified, name, status |
| **sortOrder** | **string**| Sort Order. Default value desc. | [optional] [default to desc]<br />**Values**: asc, desc |
| **pageNumber** | **int?**| Page number. | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. The maximum page size is 100. | [optional] [default to 25] |

### Return type

[**GuideEntityListing**](GuideEntityListing)


## GetGuidesJob

> [**GuideContentGenerationJob**](GuideContentGenerationJob) GetGuidesJob (string jobId)


Get the status of the guide content generation job.

Requires ALL permissions: 

* aiStudio:guideJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuidesJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var jobId = jobId_example;  // string | jobId

            try
            { 
                // Get the status of the guide content generation job.
                GuideContentGenerationJob result = apiInstance.GetGuidesJob(jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuidesJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **jobId** | **string**| jobId |  |

### Return type

[**GuideContentGenerationJob**](GuideContentGenerationJob)


## GetGuidesTranscriptsDiscoverySnapshotId

> [**GetDiscoveryResponse**](GetDiscoveryResponse) GetGuidesTranscriptsDiscoverySnapshotId (string snapshotId)


Get the status of a discovery snapshot.

Requires ALL permissions: 

* aiStudio:guideJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuidesTranscriptsDiscoverySnapshotIdExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var snapshotId = snapshotId_example;  // string | Snapshot ID

            try
            { 
                // Get the status of a discovery snapshot.
                GetDiscoveryResponse result = apiInstance.GetGuidesTranscriptsDiscoverySnapshotId(snapshotId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuidesTranscriptsDiscoverySnapshotId: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **snapshotId** | **string**| Snapshot ID |  |

### Return type

[**GetDiscoveryResponse**](GetDiscoveryResponse)


## GetGuidesTranscriptsSnapshotGenerate

> [**GetGenerationResponse**](GetGenerationResponse) GetGuidesTranscriptsSnapshotGenerate (string snapshotId, string rfcName)


Get the status of a guide generation job.

Requires ALL permissions: 

* aiStudio:guideJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetGuidesTranscriptsSnapshotGenerateExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var snapshotId = snapshotId_example;  // string | Snapshot ID
            var rfcName = rfcName_example;  // string | RFC name

            try
            { 
                // Get the status of a guide generation job.
                GetGenerationResponse result = apiInstance.GetGuidesTranscriptsSnapshotGenerate(snapshotId, rfcName);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.GetGuidesTranscriptsSnapshotGenerate: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **snapshotId** | **string**| Snapshot ID |  |
| **rfcName** | **string**| RFC name |  |

### Return type

[**GetGenerationResponse**](GetGenerationResponse)


## PatchAgenticVirtualagent

> [**AgenticVirtualAgent**](AgenticVirtualAgent) PatchAgenticVirtualagent (string virtualAgentId, UpdateAgenticVirtualAgent body)


Update a virtual agent.

Requires ALL permissions: 

* agentic:virtualAgent:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchAgenticVirtualagentExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var body = new UpdateAgenticVirtualAgent(); // UpdateAgenticVirtualAgent | 

            try
            { 
                // Update a virtual agent.
                AgenticVirtualAgent result = apiInstance.PatchAgenticVirtualagent(virtualAgentId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PatchAgenticVirtualagent: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **body** | [**UpdateAgenticVirtualAgent**](UpdateAgenticVirtualAgent)|  |  |

### Return type

[**AgenticVirtualAgent**](AgenticVirtualAgent)


## PatchAgenticVirtualagentVersion

> [**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion) PatchAgenticVirtualagentVersion (string virtualAgentId, string versionId, UpdateAgenticVirtualAgentVersion body, bool? validateOnly = null)


Update a virtual agent version.

When validateOnly is true, the update is validated without saving the version.

Requires ALL permissions: 

* agentic:virtualAgentVersion:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchAgenticVirtualagentVersionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var versionId = versionId_example;  // string | Version ID
            var body = new UpdateAgenticVirtualAgentVersion(); // UpdateAgenticVirtualAgentVersion | 
            var validateOnly = true;  // bool? | Validate the update without saving the version. (optional)  (default to false)

            try
            { 
                // Update a virtual agent version.
                AgenticVirtualAgentVersion result = apiInstance.PatchAgenticVirtualagentVersion(virtualAgentId, versionId, body, validateOnly);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PatchAgenticVirtualagentVersion: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **versionId** | **string**| Version ID |  |
| **body** | [**UpdateAgenticVirtualAgentVersion**](UpdateAgenticVirtualAgentVersion)|  |  |
| **validateOnly** | **bool?**| Validate the update without saving the version. | [optional] [default to false] |

### Return type

[**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion)


## PatchGuide

> [**Guide**](Guide) PatchGuide (string guideId, UpdateGuide body)


Update a guide.

Requires ALL permissions: 

* aiStudio:guide:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchGuideExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var body = new UpdateGuide(); // UpdateGuide | 

            try
            { 
                // Update a guide.
                Guide result = apiInstance.PatchGuide(guideId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PatchGuide: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **body** | [**UpdateGuide**](UpdateGuide)|  |  |

### Return type

[**Guide**](Guide)


## PatchGuideVersion

> [**GuideVersion**](GuideVersion) PatchGuideVersion (string guideId, string versionId, UpdateGuideVersion body)


Update a guide version.

Requires ALL permissions: 

* aiStudio:guideVersion:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchGuideVersionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var versionId = versionId_example;  // string | Version ID
            var body = new UpdateGuideVersion(); // UpdateGuideVersion | 

            try
            { 
                // Update a guide version.
                GuideVersion result = apiInstance.PatchGuideVersion(guideId, versionId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PatchGuideVersion: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **versionId** | **string**| Version ID |  |
| **body** | [**UpdateGuideVersion**](UpdateGuideVersion)|  |  |

### Return type

[**GuideVersion**](GuideVersion)


## PostAgenticVirtualagentVersionJobs

> [**AgenticVirtualAgentVersionPublishJob**](AgenticVirtualAgentVersionPublishJob) PostAgenticVirtualagentVersionJobs (string virtualAgentId, string versionId, AgenticVirtualAgentVersionPublishJobRequest body)


Start the publishing of a virtual agent version.

Requires ALL permissions: 

* agentic:virtualAgentVersionJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostAgenticVirtualagentVersionJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var versionId = versionId_example;  // string | Version ID
            var body = new AgenticVirtualAgentVersionPublishJobRequest(); // AgenticVirtualAgentVersionPublishJobRequest | 

            try
            { 
                // Start the publishing of a virtual agent version.
                AgenticVirtualAgentVersionPublishJob result = apiInstance.PostAgenticVirtualagentVersionJobs(virtualAgentId, versionId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostAgenticVirtualagentVersionJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **versionId** | **string**| Version ID |  |
| **body** | [**AgenticVirtualAgentVersionPublishJobRequest**](AgenticVirtualAgentVersionPublishJobRequest)|  |  |

### Return type

[**AgenticVirtualAgentVersionPublishJob**](AgenticVirtualAgentVersionPublishJob)


## PostAgenticVirtualagentVersions

> [**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion) PostAgenticVirtualagentVersions (string virtualAgentId, CreateAgenticVirtualAgentVersion body, bool? validateOnly = null)


Create a virtual agent version.

When validateOnly is true, the request is validated without creating a version.

Requires ALL permissions: 

* agentic:virtualAgentVersion:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostAgenticVirtualagentVersionsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var virtualAgentId = virtualAgentId_example;  // string | Virtual Agent ID
            var body = new CreateAgenticVirtualAgentVersion(); // CreateAgenticVirtualAgentVersion | 
            var validateOnly = true;  // bool? | Validate the request without creating the version. (optional)  (default to false)

            try
            { 
                // Create a virtual agent version.
                AgenticVirtualAgentVersion result = apiInstance.PostAgenticVirtualagentVersions(virtualAgentId, body, validateOnly);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostAgenticVirtualagentVersions: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **virtualAgentId** | **string**| Virtual Agent ID |  |
| **body** | [**CreateAgenticVirtualAgentVersion**](CreateAgenticVirtualAgentVersion)|  |  |
| **validateOnly** | **bool?**| Validate the request without creating the version. | [optional] [default to false] |

### Return type

[**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion)


## PostAgenticVirtualagents

> [**AgenticVirtualAgent**](AgenticVirtualAgent) PostAgenticVirtualagents (CreateAgenticVirtualAgent body)


Create a virtual agent.

Requires ALL permissions: 

* agentic:virtualAgent:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostAgenticVirtualagentsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new CreateAgenticVirtualAgent(); // CreateAgenticVirtualAgent | 

            try
            { 
                // Create a virtual agent.
                AgenticVirtualAgent result = apiInstance.PostAgenticVirtualagents(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostAgenticVirtualagents: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CreateAgenticVirtualAgent**](CreateAgenticVirtualAgent)|  |  |

### Return type

[**AgenticVirtualAgent**](AgenticVirtualAgent)


## PostConversationsEmailsSummariesPreview

> void PostConversationsEmailsSummariesPreview (EmailSummarySettingWithTranscript body)


Trigger summary preview event generation.

Requires ALL permissions: 

* aiStudio:summaryPreview:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostConversationsEmailsSummariesPreviewExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new EmailSummarySettingWithTranscript(); // EmailSummarySettingWithTranscript | 

            try
            { 
                // Trigger summary preview event generation.
                apiInstance.PostConversationsEmailsSummariesPreview(body);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostConversationsEmailsSummariesPreview: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**EmailSummarySettingWithTranscript**](EmailSummarySettingWithTranscript)|  |  |

### Return type

void (empty response body)


## PostConversationsEmailsSummariesSettings

> [**EmailSummarySetting**](EmailSummarySetting) PostConversationsEmailsSummariesSettings (EmailSummarySetting body)


Create an email summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostConversationsEmailsSummariesSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new EmailSummarySetting(); // EmailSummarySetting | 

            try
            { 
                // Create an email summary setting.
                EmailSummarySetting result = apiInstance.PostConversationsEmailsSummariesSettings(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostConversationsEmailsSummariesSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**EmailSummarySetting**](EmailSummarySetting)|  |  |

### Return type

[**EmailSummarySetting**](EmailSummarySetting)


## PostConversationsSummariesPreview

> void PostConversationsSummariesPreview (SummarySettingWithTranscript body)


Trigger summary preview event generation.

Requires ALL permissions: 

* aiStudio:summaryPreview:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostConversationsSummariesPreviewExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new SummarySettingWithTranscript(); // SummarySettingWithTranscript | 

            try
            { 
                // Trigger summary preview event generation.
                apiInstance.PostConversationsSummariesPreview(body);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostConversationsSummariesPreview: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**SummarySettingWithTranscript**](SummarySettingWithTranscript)|  |  |

### Return type

void (empty response body)


## PostConversationsSummariesSettings

> [**SummarySetting**](SummarySetting) PostConversationsSummariesSettings (SummarySetting body)


Create a summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostConversationsSummariesSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new SummarySetting(); // SummarySetting | 

            try
            { 
                // Create a summary setting.
                SummarySetting result = apiInstance.PostConversationsSummariesSettings(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostConversationsSummariesSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**SummarySetting**](SummarySetting)|  |  |

### Return type

[**SummarySetting**](SummarySetting)


## PostGuideSessionTurns

> [**GuideSessionTurnResponse**](GuideSessionTurnResponse) PostGuideSessionTurns (string guideId, string guideSessionId, GuideSessionTurnRequest body)


Add a turn to a guide session.

Creates a new turn in the specified guide session with the provided request data. If the session ID doesn't exist, a new session will be created automatically.

Requires ALL permissions: 

* aiStudio:guideSessionTurn:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuideSessionTurnsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var guideSessionId = guideSessionId_example;  // string | Guide Session ID
            var body = new GuideSessionTurnRequest(); // GuideSessionTurnRequest | 

            try
            { 
                // Add a turn to a guide session.
                GuideSessionTurnResponse result = apiInstance.PostGuideSessionTurns(guideId, guideSessionId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuideSessionTurns: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **guideSessionId** | **string**| Guide Session ID |  |
| **body** | [**GuideSessionTurnRequest**](GuideSessionTurnRequest)|  |  |

### Return type

[**GuideSessionTurnResponse**](GuideSessionTurnResponse)


## PostGuideVersionJobs

> [**GuideVersionPublishJob**](GuideVersionPublishJob) PostGuideVersionJobs (string guideId, string versionId, GuideVersionPublishJobRequest body)


Start the publishing of a guide version.

Requires ALL permissions: 

* aiStudio:guideVersionJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuideVersionJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var versionId = versionId_example;  // string | Version ID
            var body = new GuideVersionPublishJobRequest(); // GuideVersionPublishJobRequest | 

            try
            { 
                // Start the publishing of a guide version.
                GuideVersionPublishJob result = apiInstance.PostGuideVersionJobs(guideId, versionId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuideVersionJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **versionId** | **string**| Version ID |  |
| **body** | [**GuideVersionPublishJobRequest**](GuideVersionPublishJobRequest)|  |  |

### Return type

[**GuideVersionPublishJob**](GuideVersionPublishJob)


## PostGuideVersions

> [**GuideVersion**](GuideVersion) PostGuideVersions (string guideId, CreateGuideVersion body = null)


Create a guide version.

Requires ALL permissions: 

* aiStudio:guideVersion:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuideVersionsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var guideId = guideId_example;  // string | Guide ID
            var body = new CreateGuideVersion(); // CreateGuideVersion |  (optional) 

            try
            { 
                // Create a guide version.
                GuideVersion result = apiInstance.PostGuideVersions(guideId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuideVersions: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **guideId** | **string**| Guide ID |  |
| **body** | [**CreateGuideVersion**](CreateGuideVersion)|  | [optional]  |

### Return type

[**GuideVersion**](GuideVersion)


## PostGuides

> [**Guide**](Guide) PostGuides (CreateGuide body)


Create a guide.

Requires ALL permissions: 

* aiStudio:guide:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuidesExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new CreateGuide(); // CreateGuide | 

            try
            { 
                // Create a guide.
                Guide result = apiInstance.PostGuides(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuides: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CreateGuide**](CreateGuide)|  |  |

### Return type

[**Guide**](Guide)


## PostGuidesJobs

> [**GuideContentGenerationJob**](GuideContentGenerationJob) PostGuidesJobs (GenerateGuideContentRequest body)


Start a guide content generation job.

Requires ALL permissions: 

* aiStudio:guideJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuidesJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new GenerateGuideContentRequest(); // GenerateGuideContentRequest | 

            try
            { 
                // Start a guide content generation job.
                GuideContentGenerationJob result = apiInstance.PostGuidesJobs(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuidesJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**GenerateGuideContentRequest**](GenerateGuideContentRequest)|  |  |

### Return type

[**GuideContentGenerationJob**](GuideContentGenerationJob)


## PostGuidesTranscriptsDiscovery

> [**DiscoveryResponse**](DiscoveryResponse) PostGuidesTranscriptsDiscovery (DiscoveryRequest body)


Create a discovery job.

Requires ALL permissions: 

* aiStudio:guideJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuidesTranscriptsDiscoveryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new DiscoveryRequest(); // DiscoveryRequest | 

            try
            { 
                // Create a discovery job.
                DiscoveryResponse result = apiInstance.PostGuidesTranscriptsDiscovery(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuidesTranscriptsDiscovery: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**DiscoveryRequest**](DiscoveryRequest)|  |  |

### Return type

[**DiscoveryResponse**](DiscoveryResponse)


## PostGuidesTranscriptsSnapshotGenerate

> [**GenerateEntryResponse**](GenerateEntryResponse) PostGuidesTranscriptsSnapshotGenerate (string snapshotId, GenerateEntryRequest body)


Create a guide generation job.

Requires ALL permissions: 

* aiStudio:guideJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuidesTranscriptsSnapshotGenerateExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var snapshotId = snapshotId_example;  // string | Snapshot ID
            var body = new GenerateEntryRequest(); // GenerateEntryRequest | 

            try
            { 
                // Create a guide generation job.
                GenerateEntryResponse result = apiInstance.PostGuidesTranscriptsSnapshotGenerate(snapshotId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuidesTranscriptsSnapshotGenerate: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **snapshotId** | **string**| Snapshot ID |  |
| **body** | [**GenerateEntryRequest**](GenerateEntryRequest)|  |  |

### Return type

[**GenerateEntryResponse**](GenerateEntryResponse)


## PostGuidesUploads

> [**UploadUrlResponse**](UploadUrlResponse) PostGuidesUploads (UploadUrlRequest body)


Generate presigned URL for uploading a file content to generate guide

Requires ALL permissions: 

* aiStudio:guide:upload

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostGuidesUploadsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var body = new UploadUrlRequest(); // UploadUrlRequest | query

            try
            { 
                // Generate presigned URL for uploading a file content to generate guide
                UploadUrlResponse result = apiInstance.PostGuidesUploads(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PostGuidesUploads: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**UploadUrlRequest**](UploadUrlRequest)| query |  |

### Return type

[**UploadUrlResponse**](UploadUrlResponse)


## PutConversationsEmailsSummariesSetting

> [**EmailSummarySetting**](EmailSummarySetting) PutConversationsEmailsSummariesSetting (string summarySettingId, EmailSummarySetting body)


Update an email summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PutConversationsEmailsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id
            var body = new EmailSummarySetting(); // EmailSummarySetting | 

            try
            { 
                // Update an email summary setting.
                EmailSummarySetting result = apiInstance.PutConversationsEmailsSummariesSetting(summarySettingId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PutConversationsEmailsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |
| **body** | [**EmailSummarySetting**](EmailSummarySetting)|  |  |

### Return type

[**EmailSummarySetting**](EmailSummarySetting)


## PutConversationsSummariesSetting

> [**SummarySetting**](SummarySetting) PutConversationsSummariesSetting (string summarySettingId, SummarySetting body)


Update a summary setting.

Requires ALL permissions: 

* aiStudio:summaryConfig:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PutConversationsSummariesSettingExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AIStudioApi();
            var summarySettingId = summarySettingId_example;  // string | Summary setting id
            var body = new SummarySetting(); // SummarySetting | 

            try
            { 
                // Update a summary setting.
                SummarySetting result = apiInstance.PutConversationsSummariesSetting(summarySettingId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AIStudioApi.PutConversationsSummariesSetting: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **summarySettingId** | **string**| Summary setting id |  |
| **body** | [**SummarySetting**](SummarySetting)|  |  |

### Return type

[**SummarySetting**](SummarySetting)


_PureCloudPlatform.Client.V2 278.1.0_
