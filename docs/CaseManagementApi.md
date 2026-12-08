# CaseManagementApi

## PureCloudPlatform.Client.V2.Api.CaseManagementApi

All URIs are relative to *https://api.mypurecloud.com*

| Method | HTTP request | Description |
| ------------- | ------------- | ------------- |
| [**DeleteCasemanagementCase**](#DeleteCasemanagementCase) | **Delete** /api/v2/casemanagement/cases/{caseId} | Delete a Case. |
| [**DeleteCasemanagementCaseCommentsMeCommentId**](#DeleteCasemanagementCaseCommentsMeCommentId) | **Delete** /api/v2/casemanagement/cases/{caseId}/comments/me/{commentId} | Delete my Comment. |
| [**DeleteCasemanagementCaseplan**](#DeleteCasemanagementCaseplan) | **Delete** /api/v2/casemanagement/caseplans/{caseplanId} | Delete a Caseplan. |
| [**DeleteCasemanagementCaseplanDataschema**](#DeleteCasemanagementCaseplanDataschema) | **Delete** /api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName} | Remove a data schema from a draft Caseplan. |
| [**DeleteCasemanagementCaseplanStageplan**](#DeleteCasemanagementCaseplanStageplan) | **Delete** /api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId} | Delete a Stageplan from a draft Caseplan. |
| [**GetCasemanagementCase**](#GetCasemanagementCase) | **Get** /api/v2/casemanagement/cases/{caseId} | Get a Case. |
| [**GetCasemanagementCaseAssociation**](#GetCasemanagementCaseAssociation) | **Get** /api/v2/casemanagement/cases/{caseId}/associations/{associationId} | Get a Case Association. |
| [**GetCasemanagementCaseAssociations**](#GetCasemanagementCaseAssociations) | **Get** /api/v2/casemanagement/cases/{caseId}/associations | Get a list of Case associations for the Case. |
| [**GetCasemanagementCaseComment**](#GetCasemanagementCaseComment) | **Get** /api/v2/casemanagement/cases/{caseId}/comments/{commentId} | Get a Comment. |
| [**GetCasemanagementCaseComments**](#GetCasemanagementCaseComments) | **Get** /api/v2/casemanagement/cases/{caseId}/comments | Get comments for a Case. |
| [**GetCasemanagementCaseStage**](#GetCasemanagementCaseStage) | **Get** /api/v2/casemanagement/cases/{caseId}/stages/{stageId} | Get a Stage. |
| [**GetCasemanagementCaseStageStep**](#GetCasemanagementCaseStageStep) | **Get** /api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps/{stepId} | Get a Step. |
| [**GetCasemanagementCaseStageSteps**](#GetCasemanagementCaseStageSteps) | **Get** /api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps | Get a list of Steps. |
| [**GetCasemanagementCaseStages**](#GetCasemanagementCaseStages) | **Get** /api/v2/casemanagement/cases/{caseId}/stages | Get a list of Stages. |
| [**GetCasemanagementCaseTerminateJob**](#GetCasemanagementCaseTerminateJob) | **Get** /api/v2/casemanagement/cases/{caseId}/terminate/jobs/{jobId} | Get a Terminate Job for a Case. |
| [**GetCasemanagementCaseplan**](#GetCasemanagementCaseplan) | **Get** /api/v2/casemanagement/caseplans/{caseplanId} | Get a Caseplan. |
| [**GetCasemanagementCaseplanVersion**](#GetCasemanagementCaseplanVersion) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId} | Get a Caseplan version. |
| [**GetCasemanagementCaseplanVersionDataschemas**](#GetCasemanagementCaseplanVersionDataschemas) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/dataschemas | Get the data schemas for a Caseplan version. |
| [**GetCasemanagementCaseplanVersionIntakesettings**](#GetCasemanagementCaseplanVersionIntakesettings) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/intakesettings | Get the intake settings for a Caseplan version. |
| [**GetCasemanagementCaseplanVersionStageplan**](#GetCasemanagementCaseplanVersionStageplan) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId} | Get a Stageplan. |
| [**GetCasemanagementCaseplanVersionStageplanStepplan**](#GetCasemanagementCaseplanVersionStageplanStepplan) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans/{stepplanId} | Get a Stepplan. |
| [**GetCasemanagementCaseplanVersionStageplanStepplans**](#GetCasemanagementCaseplanVersionStageplanStepplans) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans | Get a list of Stepplans. |
| [**GetCasemanagementCaseplanVersionStageplans**](#GetCasemanagementCaseplanVersionStageplans) | **Get** /api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans | Get a list of Stageplans. |
| [**GetCasemanagementCaseplans**](#GetCasemanagementCaseplans) | **Get** /api/v2/casemanagement/caseplans | Get a list of Caseplans. |
| [**GetCasemanagementCasesExternalcontact**](#GetCasemanagementCasesExternalcontact) | **Get** /api/v2/casemanagement/cases/externalcontacts/{externalContactId} | Get a list of Cases for an External Contact. |
| [**GetCasemanagementCasesQueryJob**](#GetCasemanagementCasesQueryJob) | **Get** /api/v2/casemanagement/cases/query/jobs/{jobId} | Get a case query job by id |
| [**GetCasemanagementCasesQueryJobResults**](#GetCasemanagementCasesQueryJobResults) | **Get** /api/v2/casemanagement/cases/query/jobs/{jobId}/results | Get results for a case query job |
| [**GetCasemanagementCasesReference**](#GetCasemanagementCasesReference) | **Get** /api/v2/casemanagement/cases/references/{referenceId} | Get a Case by reference. |
| [**PatchCasemanagementCaseDatedue**](#PatchCasemanagementCaseDatedue) | **Patch** /api/v2/casemanagement/cases/{caseId}/datedue | Update the due date of a Case. |
| [**PatchCasemanagementCaseDescription**](#PatchCasemanagementCaseDescription) | **Patch** /api/v2/casemanagement/cases/{caseId}/description | Update the description of a Case. |
| [**PatchCasemanagementCaseExternalid**](#PatchCasemanagementCaseExternalid) | **Patch** /api/v2/casemanagement/cases/{caseId}/externalid | Update the external identifier of a Case. |
| [**PatchCasemanagementCaseOwner**](#PatchCasemanagementCaseOwner) | **Patch** /api/v2/casemanagement/cases/{caseId}/owner | Update the ownerId of a Case |
| [**PatchCasemanagementCasePriority**](#PatchCasemanagementCasePriority) | **Patch** /api/v2/casemanagement/cases/{caseId}/priority | Update priority of a Case. |
| [**PatchCasemanagementCaseStage**](#PatchCasemanagementCaseStage) | **Patch** /api/v2/casemanagement/cases/{caseId}/stages/{stageId} | Update the attributes of a Stage. |
| [**PatchCasemanagementCaseSummary**](#PatchCasemanagementCaseSummary) | **Patch** /api/v2/casemanagement/cases/{caseId}/summary | Update summary of a Case. |
| [**PatchCasemanagementCaseplan**](#PatchCasemanagementCaseplan) | **Patch** /api/v2/casemanagement/caseplans/{caseplanId} | Update the attributes of a Caseplan. |
| [**PatchCasemanagementCaseplanStageplan**](#PatchCasemanagementCaseplanStageplan) | **Patch** /api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId} | Update the attributes of a Stageplan. |
| [**PatchCasemanagementCaseplanStageplanStepplan**](#PatchCasemanagementCaseplanStageplanStepplan) | **Patch** /api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/stepplans/{stepplanId} | Update the attributes of a Stepplan. |
| [**PostCasemanagementCaseAssociations**](#PostCasemanagementCaseAssociations) | **Post** /api/v2/casemanagement/cases/{caseId}/associations | Create a Case association. |
| [**PostCasemanagementCaseComments**](#PostCasemanagementCaseComments) | **Post** /api/v2/casemanagement/cases/{caseId}/comments | Add a comment to a Case. |
| [**PostCasemanagementCaseTerminateJobs**](#PostCasemanagementCaseTerminateJobs) | **Post** /api/v2/casemanagement/cases/{caseId}/terminate/jobs | Create a Terminate Job for a Case. |
| [**PostCasemanagementCaseplanDataschemas**](#PostCasemanagementCaseplanDataschemas) | **Post** /api/v2/casemanagement/caseplans/{caseplanId}/dataschemas | Add a data schema to a draft Caseplan. |
| [**PostCasemanagementCaseplanPublish**](#PostCasemanagementCaseplanPublish) | **Post** /api/v2/casemanagement/caseplans/{caseplanId}/publish | Publish Caseplan. |
| [**PostCasemanagementCaseplanStageplanReposition**](#PostCasemanagementCaseplanStageplanReposition) | **Post** /api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/reposition | Reposition a Stageplan within a draft Caseplan. |
| [**PostCasemanagementCaseplanStageplans**](#PostCasemanagementCaseplanStageplans) | **Post** /api/v2/casemanagement/caseplans/{caseplanId}/stageplans | Create a Stageplan on a draft Caseplan. |
| [**PostCasemanagementCaseplanVersions**](#PostCasemanagementCaseplanVersions) | **Post** /api/v2/casemanagement/caseplans/{caseplanId}/versions | Create Caseplan version. |
| [**PostCasemanagementCaseplans**](#PostCasemanagementCaseplans) | **Post** /api/v2/casemanagement/caseplans | Create a Caseplan. |
| [**PostCasemanagementCaseplansQuery**](#PostCasemanagementCaseplansQuery) | **Post** /api/v2/casemanagement/caseplans/query | Query for Caseplans. |
| [**PostCasemanagementCases**](#PostCasemanagementCases) | **Post** /api/v2/casemanagement/cases | Create a Case. |
| [**PostCasemanagementCasesAssociationsQuery**](#PostCasemanagementCasesAssociationsQuery) | **Post** /api/v2/casemanagement/cases/associations/query | Query for Case associations by interaction. |
| [**PostCasemanagementCasesQueryJobs**](#PostCasemanagementCasesQueryJobs) | **Post** /api/v2/casemanagement/cases/query/jobs | Create a Case query job. |
| [**PutCasemanagementCaseplanDataschema**](#PutCasemanagementCaseplanDataschema) | **Put** /api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName} | Update a data schema on a draft Caseplan. |
| [**PutCasemanagementCaseplanIntakesettings**](#PutCasemanagementCaseplanIntakesettings) | **Put** /api/v2/casemanagement/caseplans/{caseplanId}/intakesettings | Update the intake settings for a Caseplan. |



## DeleteCasemanagementCase

> **Object** DeleteCasemanagementCase (string caseId)


Delete a Case.

Requires ALL permissions: 

* caseManagement:case:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteCasemanagementCaseExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.

            try
            { 
                // Delete a Case.
                Object result = apiInstance.DeleteCasemanagementCase(caseId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.DeleteCasemanagementCase: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |

### Return type

**Object**


## DeleteCasemanagementCaseCommentsMeCommentId

> **Object** DeleteCasemanagementCaseCommentsMeCommentId (string caseId, string commentId)


Delete my Comment.

Requires ANY permissions: 

* caseManagement:commentSelf:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteCasemanagementCaseCommentsMeCommentIdExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var commentId = commentId_example;  // string | Comment identifier.

            try
            { 
                // Delete my Comment.
                Object result = apiInstance.DeleteCasemanagementCaseCommentsMeCommentId(caseId, commentId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.DeleteCasemanagementCaseCommentsMeCommentId: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **commentId** | **string**| Comment identifier. |  |

### Return type

**Object**


## DeleteCasemanagementCaseplan

> **Object** DeleteCasemanagementCaseplan (string caseplanId)


Delete a Caseplan.

Requires ALL permissions: 

* caseManagement:caseplan:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteCasemanagementCaseplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.

            try
            { 
                // Delete a Caseplan.
                Object result = apiInstance.DeleteCasemanagementCaseplan(caseplanId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.DeleteCasemanagementCaseplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |

### Return type

**Object**


## DeleteCasemanagementCaseplanDataschema

> **Object** DeleteCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName)


Remove a data schema from a draft Caseplan.

Requires ALL permissions: 

* caseManagement:caseplanDataSchemas:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteCasemanagementCaseplanDataschemaExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var schemaKeyName = schemaKeyName_example;  // string | Schema key (for example \"default\").

            try
            { 
                // Remove a data schema from a draft Caseplan.
                Object result = apiInstance.DeleteCasemanagementCaseplanDataschema(caseplanId, schemaKeyName);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.DeleteCasemanagementCaseplanDataschema: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **schemaKeyName** | **string**| Schema key (for example \&quot;default\&quot;). |  |

### Return type

**Object**


## DeleteCasemanagementCaseplanStageplan

> **Object** DeleteCasemanagementCaseplanStageplan (string caseplanId, string stageplanId)


Delete a Stageplan from a draft Caseplan.

Requires ANY permissions: 

* caseManagement:stageplan:delete

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class DeleteCasemanagementCaseplanStageplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.

            try
            { 
                // Delete a Stageplan from a draft Caseplan.
                Object result = apiInstance.DeleteCasemanagementCaseplanStageplan(caseplanId, stageplanId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.DeleteCasemanagementCaseplanStageplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |

### Return type

**Object**


## GetCasemanagementCase

> [**Case**](Case) GetCasemanagementCase (string caseId, List<string> expands = null)


Get a Case.

Requires ANY permissions: 

* caseManagement:case:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var expands = new List<string>(); // List<string> | Attributes to expand. Comma-separated if more than one. (optional) 

            try
            { 
                // Get a Case.
                Case result = apiInstance.GetCasemanagementCase(caseId, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCase: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **expands** | [**List<string>**](string)| Attributes to expand. Comma-separated if more than one. | [optional] <br />**Values**: caseplan, owner, modifiedBy, externalContact, customerIntent |

### Return type

[**Case**](Case)


## GetCasemanagementCaseAssociation

> [**CaseAssociation**](CaseAssociation) GetCasemanagementCaseAssociation (string caseId, string associationId)


Get a Case Association.

Requires ANY permissions: 

* caseManagement:caseAssociation:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseAssociationExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var associationId = associationId_example;  // string | Case association identifier.

            try
            { 
                // Get a Case Association.
                CaseAssociation result = apiInstance.GetCasemanagementCaseAssociation(caseId, associationId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseAssociation: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **associationId** | **string**| Case association identifier. |  |

### Return type

[**CaseAssociation**](CaseAssociation)


## GetCasemanagementCaseAssociations

> [**CaseAssociationListing**](CaseAssociationListing) GetCasemanagementCaseAssociations (string caseId, string after = null, int? pageSize = null)


Get a list of Case associations for the Case.

Requires ANY permissions: 

* caseManagement:caseAssociation:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseAssociationsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var after = after_example;  // string | Cursor that points to the end of the previously returned page. (optional) 
            var pageSize = 56;  // int? | Number of entities to return. Maximum is 200. (optional) 

            try
            { 
                // Get a list of Case associations for the Case.
                CaseAssociationListing result = apiInstance.GetCasemanagementCaseAssociations(caseId, after, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseAssociations: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **after** | **string**| Cursor that points to the end of the previously returned page. | [optional]  |
| **pageSize** | **int?**| Number of entities to return. Maximum is 200. | [optional]  |

### Return type

[**CaseAssociationListing**](CaseAssociationListing)


## GetCasemanagementCaseComment

> [**Comment**](Comment) GetCasemanagementCaseComment (string caseId, string commentId)


Get a Comment.

Requires ANY permissions: 

* caseManagement:comment:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseCommentExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var commentId = commentId_example;  // string | Comment identifier.

            try
            { 
                // Get a Comment.
                Comment result = apiInstance.GetCasemanagementCaseComment(caseId, commentId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseComment: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **commentId** | **string**| Comment identifier. |  |

### Return type

[**Comment**](Comment)


## GetCasemanagementCaseComments

> [**CommentListing**](CommentListing) GetCasemanagementCaseComments (string caseId, string after = null, int? pageSize = null, string sortOrder = null)


Get comments for a Case.

Requires ANY permissions: 

* caseManagement:comment:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseCommentsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var after = after_example;  // string | Cursor pointing to the end of the previously returned page of comments. (optional) 
            var pageSize = 56;  // int? | Number of comments to return. Maximum is 100. (optional) 
            var sortOrder = sortOrder_example;  // string | Ascending or descending sort order. (optional)  (default to desc)

            try
            { 
                // Get comments for a Case.
                CommentListing result = apiInstance.GetCasemanagementCaseComments(caseId, after, pageSize, sortOrder);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseComments: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **after** | **string**| Cursor pointing to the end of the previously returned page of comments. | [optional]  |
| **pageSize** | **int?**| Number of comments to return. Maximum is 100. | [optional]  |
| **sortOrder** | **string**| Ascending or descending sort order. | [optional] [default to desc]<br />**Values**: asc, desc |

### Return type

[**CommentListing**](CommentListing)


## GetCasemanagementCaseStage

> [**Stage**](Stage) GetCasemanagementCaseStage (string caseId, string stageId)


Get a Stage.

Requires ANY permissions: 

* caseManagement:stage:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseStageExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var stageId = stageId_example;  // string | Stage identifier.

            try
            { 
                // Get a Stage.
                Stage result = apiInstance.GetCasemanagementCaseStage(caseId, stageId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseStage: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **stageId** | **string**| Stage identifier. |  |

### Return type

[**Stage**](Stage)


## GetCasemanagementCaseStageStep

> [**Step**](Step) GetCasemanagementCaseStageStep (string caseId, string stageId, string stepId)


Get a Step.

Requires ANY permissions: 

* caseManagement:step:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseStageStepExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var stageId = stageId_example;  // string | Stage identifier.
            var stepId = stepId_example;  // string | Step identifier.

            try
            { 
                // Get a Step.
                Step result = apiInstance.GetCasemanagementCaseStageStep(caseId, stageId, stepId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseStageStep: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **stageId** | **string**| Stage identifier. |  |
| **stepId** | **string**| Step identifier. |  |

### Return type

[**Step**](Step)


## GetCasemanagementCaseStageSteps

> [**StepListing**](StepListing) GetCasemanagementCaseStageSteps (string caseId, string stageId, string after = null, int? pageSize = null)


Get a list of Steps.

Requires ANY permissions: 

* caseManagement:step:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseStageStepsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var stageId = stageId_example;  // string | Stage identifier.
            var after = after_example;  // string | Cursor that points to the end of the previously returned page. (optional) 
            var pageSize = 56;  // int? | Number of entities to return. Maximum is 200. (optional) 

            try
            { 
                // Get a list of Steps.
                StepListing result = apiInstance.GetCasemanagementCaseStageSteps(caseId, stageId, after, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseStageSteps: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **stageId** | **string**| Stage identifier. |  |
| **after** | **string**| Cursor that points to the end of the previously returned page. | [optional]  |
| **pageSize** | **int?**| Number of entities to return. Maximum is 200. | [optional]  |

### Return type

[**StepListing**](StepListing)


## GetCasemanagementCaseStages

> [**StageListing**](StageListing) GetCasemanagementCaseStages (string caseId, string after = null, int? pageSize = null)


Get a list of Stages.

Requires ANY permissions: 

* caseManagement:stage:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseStagesExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var after = after_example;  // string | Cursor that points to the end of the previously returned page. (optional) 
            var pageSize = 56;  // int? | Number of entities to return. Maximum is 200. (optional) 

            try
            { 
                // Get a list of Stages.
                StageListing result = apiInstance.GetCasemanagementCaseStages(caseId, after, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseStages: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **after** | **string**| Cursor that points to the end of the previously returned page. | [optional]  |
| **pageSize** | **int?**| Number of entities to return. Maximum is 200. | [optional]  |

### Return type

[**StageListing**](StageListing)


## GetCasemanagementCaseTerminateJob

> [**TerminateJob**](TerminateJob) GetCasemanagementCaseTerminateJob (string caseId, string jobId)


Get a Terminate Job for a Case.

Requires ANY permissions: 

* caseManagement:terminateJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseTerminateJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var jobId = jobId_example;  // string | Terminate Job identifier.

            try
            { 
                // Get a Terminate Job for a Case.
                TerminateJob result = apiInstance.GetCasemanagementCaseTerminateJob(caseId, jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseTerminateJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **jobId** | **string**| Terminate Job identifier. |  |

### Return type

[**TerminateJob**](TerminateJob)


## GetCasemanagementCaseplan

> [**Caseplan**](Caseplan) GetCasemanagementCaseplan (string caseplanId)


Get a Caseplan.

Requires ANY permissions: 

* caseManagement:caseplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.

            try
            { 
                // Get a Caseplan.
                Caseplan result = apiInstance.GetCasemanagementCaseplan(caseplanId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |

### Return type

[**Caseplan**](Caseplan)


## GetCasemanagementCaseplanVersion

> [**Caseplan**](Caseplan) GetCasemanagementCaseplanVersion (string caseplanId, string versionId)


Get a Caseplan version.

Requires ANY permissions: 

* caseManagement:caseplan:version

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.

            try
            { 
                // Get a Caseplan version.
                Caseplan result = apiInstance.GetCasemanagementCaseplanVersion(caseplanId, versionId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersion: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |

### Return type

[**Caseplan**](Caseplan)


## GetCasemanagementCaseplanVersionDataschemas

> [**CaseplanDataSchemaListing**](CaseplanDataSchemaListing) GetCasemanagementCaseplanVersionDataschemas (string caseplanId, string versionId)


Get the data schemas for a Caseplan version.

Requires ANY permissions: 

* caseManagement:caseplanDataSchemas:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionDataschemasExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.

            try
            { 
                // Get the data schemas for a Caseplan version.
                CaseplanDataSchemaListing result = apiInstance.GetCasemanagementCaseplanVersionDataschemas(caseplanId, versionId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionDataschemas: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |

### Return type

[**CaseplanDataSchemaListing**](CaseplanDataSchemaListing)


## GetCasemanagementCaseplanVersionIntakesettings

> [**IntakeSettingsListing**](IntakeSettingsListing) GetCasemanagementCaseplanVersionIntakesettings (string caseplanId, string versionId)


Get the intake settings for a Caseplan version.

Requires ANY permissions: 

* caseManagement:caseplanIntakeSettings:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionIntakesettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.

            try
            { 
                // Get the intake settings for a Caseplan version.
                IntakeSettingsListing result = apiInstance.GetCasemanagementCaseplanVersionIntakesettings(caseplanId, versionId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionIntakesettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |

### Return type

[**IntakeSettingsListing**](IntakeSettingsListing)


## GetCasemanagementCaseplanVersionStageplan

> [**Stageplan**](Stageplan) GetCasemanagementCaseplanVersionStageplan (string caseplanId, string versionId, string stageplanId, List<string> expands = null)


Get a Stageplan.

Requires ANY permissions: 

* caseManagement:stageplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionStageplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var expands = new List<string>(); // List<string> | Fields to expand. (optional) 

            try
            { 
                // Get a Stageplan.
                Stageplan result = apiInstance.GetCasemanagementCaseplanVersionStageplan(caseplanId, versionId, stageplanId, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionStageplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **expands** | [**List<string>**](string)| Fields to expand. | [optional] <br />**Values**: caseplan |

### Return type

[**Stageplan**](Stageplan)


## GetCasemanagementCaseplanVersionStageplanStepplan

> [**Stepplan**](Stepplan) GetCasemanagementCaseplanVersionStageplanStepplan (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null)


Get a Stepplan.

Requires ANY permissions: 

* caseManagement:stepplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionStageplanStepplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var stepplanId = stepplanId_example;  // string | Stepplan identifier.
            var expands = new List<string>(); // List<string> | Fields to expand. (optional) 

            try
            { 
                // Get a Stepplan.
                Stepplan result = apiInstance.GetCasemanagementCaseplanVersionStageplanStepplan(caseplanId, versionId, stageplanId, stepplanId, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionStageplanStepplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **stepplanId** | **string**| Stepplan identifier. |  |
| **expands** | [**List<string>**](string)| Fields to expand. | [optional] <br />**Values**: stageplan, caseplan, worktype |

### Return type

[**Stepplan**](Stepplan)


## GetCasemanagementCaseplanVersionStageplanStepplans

> [**StepplanListing**](StepplanListing) GetCasemanagementCaseplanVersionStageplanStepplans (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null)


Get a list of Stepplans.

Requires ANY permissions: 

* caseManagement:stepplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionStageplanStepplansExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var after = after_example;  // string | Cursor that points to the end of the previously returned page. (optional) 
            var pageSize = 56;  // int? | Number of entities to return. Maximum is 200. (optional) 
            var expands = new List<string>(); // List<string> | Fields to expand. (optional) 

            try
            { 
                // Get a list of Stepplans.
                StepplanListing result = apiInstance.GetCasemanagementCaseplanVersionStageplanStepplans(caseplanId, versionId, stageplanId, after, pageSize, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionStageplanStepplans: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **after** | **string**| Cursor that points to the end of the previously returned page. | [optional]  |
| **pageSize** | **int?**| Number of entities to return. Maximum is 200. | [optional]  |
| **expands** | [**List<string>**](string)| Fields to expand. | [optional] <br />**Values**: caseplan, stageplan, worktype |

### Return type

[**StepplanListing**](StepplanListing)


## GetCasemanagementCaseplanVersionStageplans

> [**StageplanListing**](StageplanListing) GetCasemanagementCaseplanVersionStageplans (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null)


Get a list of Stageplans.

Requires ANY permissions: 

* caseManagement:stageplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplanVersionStageplansExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var versionId = versionId_example;  // string | Caseplan version identifier.
            var after = after_example;  // string | Cursor that points to the end of the previously returned page. (optional) 
            var pageSize = 56;  // int? | Number of entities to return. Maximum is 200. (optional) 
            var expands = new List<string>(); // List<string> | Fields to expand. (optional) 

            try
            { 
                // Get a list of Stageplans.
                StageplanListing result = apiInstance.GetCasemanagementCaseplanVersionStageplans(caseplanId, versionId, after, pageSize, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplanVersionStageplans: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **versionId** | **string**| Caseplan version identifier. |  |
| **after** | **string**| Cursor that points to the end of the previously returned page. | [optional]  |
| **pageSize** | **int?**| Number of entities to return. Maximum is 200. | [optional]  |
| **expands** | [**List<string>**](string)| Fields to expand. | [optional] <br />**Values**: caseplan |

### Return type

[**StageplanListing**](StageplanListing)


## GetCasemanagementCaseplans

> [**CaseplanListing**](CaseplanListing) GetCasemanagementCaseplans (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null)


Get a list of Caseplans.

Requires ANY permissions: 

* caseManagement:caseplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCaseplansExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var after = after_example;  // string | Cursor that points to the end of the previously returned set of Caseplans. (optional) 
            var pageSize = 56;  // int? | Number of Caseplans to return. Maximum is 200. (optional) 
            var customerIntentId = customerIntentId_example;  // string | Filter by customer intent. (optional) 
            var divisionIds = divisionIds_example;  // string | Filter by divisions. (optional) 

            try
            { 
                // Get a list of Caseplans.
                CaseplanListing result = apiInstance.GetCasemanagementCaseplans(after, pageSize, customerIntentId, divisionIds);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCaseplans: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **after** | **string**| Cursor that points to the end of the previously returned set of Caseplans. | [optional]  |
| **pageSize** | **int?**| Number of Caseplans to return. Maximum is 200. | [optional]  |
| **customerIntentId** | **string**| Filter by customer intent. | [optional]  |
| **divisionIds** | **string**| Filter by divisions. | [optional]  |

### Return type

[**CaseplanListing**](CaseplanListing)


## GetCasemanagementCasesExternalcontact

> [**CaseListing**](CaseListing) GetCasemanagementCasesExternalcontact (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null)


Get a list of Cases for an External Contact.

Requires ANY permissions: 

* caseManagement:caseExternalContact:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCasesExternalcontactExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var externalContactId = externalContactId_example;  // string | External contact identifier.
            var after = after_example;  // string | Cursor pointing to the end of the previously returned page of Cases. (optional) 
            var pageSize = 56;  // int? | Number of Cases to return (maximum 200). (optional) 
            var divisionIds = divisionIds_example;  // string | Filter by divisions. (optional) 
            var expands = new List<string>(); // List<string> | Fields to expand. (optional) 

            try
            { 
                // Get a list of Cases for an External Contact.
                CaseListing result = apiInstance.GetCasemanagementCasesExternalcontact(externalContactId, after, pageSize, divisionIds, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCasesExternalcontact: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **externalContactId** | **string**| External contact identifier. |  |
| **after** | **string**| Cursor pointing to the end of the previously returned page of Cases. | [optional]  |
| **pageSize** | **int?**| Number of Cases to return (maximum 200). | [optional]  |
| **divisionIds** | **string**| Filter by divisions. | [optional]  |
| **expands** | [**List<string>**](string)| Fields to expand. | [optional] <br />**Values**: caseplan |

### Return type

[**CaseListing**](CaseListing)


## GetCasemanagementCasesQueryJob

> [**CaseQueryJobResponse**](CaseQueryJobResponse) GetCasemanagementCasesQueryJob (string jobId)


Get a case query job by id

Requires ALL permissions: 

* caseManagement:queryJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCasesQueryJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var jobId = jobId_example;  // string | Job ID

            try
            { 
                // Get a case query job by id
                CaseQueryJobResponse result = apiInstance.GetCasemanagementCasesQueryJob(jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCasesQueryJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **jobId** | **string**| Job ID |  |

### Return type

[**CaseQueryJobResponse**](CaseQueryJobResponse)


## GetCasemanagementCasesQueryJobResults

> [**CaseQueryJobResultsResponse**](CaseQueryJobResultsResponse) GetCasemanagementCasesQueryJobResults (string jobId)


Get results for a case query job

Requires ALL permissions: 

* caseManagement:queryJobResults:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCasesQueryJobResultsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var jobId = jobId_example;  // string | Job ID

            try
            { 
                // Get results for a case query job
                CaseQueryJobResultsResponse result = apiInstance.GetCasemanagementCasesQueryJobResults(jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCasesQueryJobResults: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **jobId** | **string**| Job ID |  |

### Return type

[**CaseQueryJobResultsResponse**](CaseQueryJobResultsResponse)


## GetCasemanagementCasesReference

> [**Case**](Case) GetCasemanagementCasesReference (string referenceId, List<string> expands = null)


Get a Case by reference.

Requires ANY permissions: 

* caseManagement:caseReference:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetCasemanagementCasesReferenceExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var referenceId = referenceId_example;  // string | Case reference.
            var expands = new List<string>(); // List<string> | Attributes to expand. Comma-separated if more than one. (optional) 

            try
            { 
                // Get a Case by reference.
                Case result = apiInstance.GetCasemanagementCasesReference(referenceId, expands);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.GetCasemanagementCasesReference: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **referenceId** | **string**| Case reference. |  |
| **expands** | [**List<string>**](string)| Attributes to expand. Comma-separated if more than one. | [optional] <br />**Values**: caseplan, owner, modifiedBy, externalContact, customerIntent |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseDatedue

> [**Case**](Case) PatchCasemanagementCaseDatedue (string caseId, CaseDateDueUpdate body)


Update the due date of a Case.

Requires ANY permissions: 

* caseManagement:caseDateDue:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseDatedueExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseDateDueUpdate(); // CaseDateDueUpdate | Due date update.

            try
            { 
                // Update the due date of a Case.
                Case result = apiInstance.PatchCasemanagementCaseDatedue(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseDatedue: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseDateDueUpdate**](CaseDateDueUpdate)| Due date update. |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseDescription

> [**Case**](Case) PatchCasemanagementCaseDescription (string caseId, CaseDescriptionUpdate body)


Update the description of a Case.

PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice

Requires ANY permissions: 

* caseManagement:caseDescription:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseDescriptionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseDescriptionUpdate(); // CaseDescriptionUpdate | Description update.

            try
            { 
                // Update the description of a Case.
                Case result = apiInstance.PatchCasemanagementCaseDescription(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseDescription: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseDescriptionUpdate**](CaseDescriptionUpdate)| Description update. |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseExternalid

> [**Case**](Case) PatchCasemanagementCaseExternalid (string caseId, CaseExternalIdUpdate body)


Update the external identifier of a Case.

PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice

Requires ANY permissions: 

* caseManagement:caseExternalId:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseExternalidExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseExternalIdUpdate(); // CaseExternalIdUpdate | External identifier update.

            try
            { 
                // Update the external identifier of a Case.
                Case result = apiInstance.PatchCasemanagementCaseExternalid(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseExternalid: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseExternalIdUpdate**](CaseExternalIdUpdate)| External identifier update. |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseOwner

> [**Case**](Case) PatchCasemanagementCaseOwner (string caseId, CaseOwnerUpdate body)


Update the ownerId of a Case

Requires ANY permissions: 

* caseManagement:caseOwner:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseOwnerExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseOwnerUpdate(); // CaseOwnerUpdate | OwnerId

            try
            { 
                // Update the ownerId of a Case
                Case result = apiInstance.PatchCasemanagementCaseOwner(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseOwner: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseOwnerUpdate**](CaseOwnerUpdate)| OwnerId |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCasePriority

> [**Case**](Case) PatchCasemanagementCasePriority (string caseId, CasePriorityUpdate body)


Update priority of a Case.

Requires ANY permissions: 

* caseManagement:casePriority:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCasePriorityExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CasePriorityUpdate(); // CasePriorityUpdate | Priority update.

            try
            { 
                // Update priority of a Case.
                Case result = apiInstance.PatchCasemanagementCasePriority(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCasePriority: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CasePriorityUpdate**](CasePriorityUpdate)| Priority update. |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseStage

> [**Stage**](Stage) PatchCasemanagementCaseStage (string caseId, string stageId, StageUpdate body)


Update the attributes of a Stage.

PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice

Requires ANY permissions: 

* caseManagement:stage:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseStageExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var stageId = stageId_example;  // string | Stage identifier.
            var body = new StageUpdate(); // StageUpdate | Stage update.

            try
            { 
                // Update the attributes of a Stage.
                Stage result = apiInstance.PatchCasemanagementCaseStage(caseId, stageId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseStage: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **stageId** | **string**| Stage identifier. |  |
| **body** | [**StageUpdate**](StageUpdate)| Stage update. |  |

### Return type

[**Stage**](Stage)


## PatchCasemanagementCaseSummary

> [**Case**](Case) PatchCasemanagementCaseSummary (string caseId, CaseSummaryUpdate body)


Update summary of a Case.

Requires ANY permissions: 

* caseManagement:caseSummary:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseSummaryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseSummaryUpdate(); // CaseSummaryUpdate | Summary update.

            try
            { 
                // Update summary of a Case.
                Case result = apiInstance.PatchCasemanagementCaseSummary(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseSummary: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseSummaryUpdate**](CaseSummaryUpdate)| Summary update. |  |

### Return type

[**Case**](Case)


## PatchCasemanagementCaseplan

> [**Caseplan**](Caseplan) PatchCasemanagementCaseplan (string caseplanId, CaseplanUpdate body)


Update the attributes of a Caseplan.

Requires ALL permissions: 

* caseManagement:caseplan:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var body = new CaseplanUpdate(); // CaseplanUpdate | Caseplan update.

            try
            { 
                // Update the attributes of a Caseplan.
                Caseplan result = apiInstance.PatchCasemanagementCaseplan(caseplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **body** | [**CaseplanUpdate**](CaseplanUpdate)| Caseplan update. |  |

### Return type

[**Caseplan**](Caseplan)


## PatchCasemanagementCaseplanStageplan

> [**Stageplan**](Stageplan) PatchCasemanagementCaseplanStageplan (string caseplanId, string stageplanId, StageplanUpdate body)


Update the attributes of a Stageplan.

Requires ANY permissions: 

* caseManagement:stageplan:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseplanStageplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var body = new StageplanUpdate(); // StageplanUpdate | Stageplan update.

            try
            { 
                // Update the attributes of a Stageplan.
                Stageplan result = apiInstance.PatchCasemanagementCaseplanStageplan(caseplanId, stageplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseplanStageplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **body** | [**StageplanUpdate**](StageplanUpdate)| Stageplan update. |  |

### Return type

[**Stageplan**](Stageplan)


## PatchCasemanagementCaseplanStageplanStepplan

> [**Stepplan**](Stepplan) PatchCasemanagementCaseplanStageplanStepplan (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body)


Update the attributes of a Stepplan.

Requires ANY permissions: 

* caseManagement:stepplan:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchCasemanagementCaseplanStageplanStepplanExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var stepplanId = stepplanId_example;  // string | Stepplan identifier.
            var body = new StepplanUpdate(); // StepplanUpdate | Stepplan update.

            try
            { 
                // Update the attributes of a Stepplan.
                Stepplan result = apiInstance.PatchCasemanagementCaseplanStageplanStepplan(caseplanId, stageplanId, stepplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PatchCasemanagementCaseplanStageplanStepplan: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **stepplanId** | **string**| Stepplan identifier. |  |
| **body** | [**StepplanUpdate**](StepplanUpdate)| Stepplan update. |  |

### Return type

[**Stepplan**](Stepplan)


## PostCasemanagementCaseAssociations

> [**CaseAssociation**](CaseAssociation) PostCasemanagementCaseAssociations (string caseId, CaseAssociationCreate body)


Create a Case association.

Requires ANY permissions: 

* caseManagement:caseAssociation:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseAssociationsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CaseAssociationCreate(); // CaseAssociationCreate | Case association create request.

            try
            { 
                // Create a Case association.
                CaseAssociation result = apiInstance.PostCasemanagementCaseAssociations(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseAssociations: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CaseAssociationCreate**](CaseAssociationCreate)| Case association create request. |  |

### Return type

[**CaseAssociation**](CaseAssociation)


## PostCasemanagementCaseComments

> [**Comment**](Comment) PostCasemanagementCaseComments (string caseId, CommentCreate body)


Add a comment to a Case.

Requires ANY permissions: 

* caseManagement:comment:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseCommentsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.
            var body = new CommentCreate(); // CommentCreate | Comment create request.

            try
            { 
                // Add a comment to a Case.
                Comment result = apiInstance.PostCasemanagementCaseComments(caseId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseComments: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |
| **body** | [**CommentCreate**](CommentCreate)| Comment create request. |  |

### Return type

[**Comment**](Comment)


## PostCasemanagementCaseTerminateJobs

> [**TerminateJob**](TerminateJob) PostCasemanagementCaseTerminateJobs (string caseId)


Create a Terminate Job for a Case.

Requires ANY permissions: 

* caseManagement:terminateJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseTerminateJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseId = caseId_example;  // string | Case identifier.

            try
            { 
                // Create a Terminate Job for a Case.
                TerminateJob result = apiInstance.PostCasemanagementCaseTerminateJobs(caseId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseTerminateJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseId** | **string**| Case identifier. |  |

### Return type

[**TerminateJob**](TerminateJob)


## PostCasemanagementCaseplanDataschemas

> [**CaseplanDataSchema**](CaseplanDataSchema) PostCasemanagementCaseplanDataschemas (string caseplanId, CaseplanDataSchemaRequest body)


Add a data schema to a draft Caseplan.

Requires ALL permissions: 

* caseManagement:caseplanDataSchemas:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplanDataschemasExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var body = new CaseplanDataSchemaRequest(); // CaseplanDataSchemaRequest | Data schema reference.

            try
            { 
                // Add a data schema to a draft Caseplan.
                CaseplanDataSchema result = apiInstance.PostCasemanagementCaseplanDataschemas(caseplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplanDataschemas: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **body** | [**CaseplanDataSchemaRequest**](CaseplanDataSchemaRequest)| Data schema reference. |  |

### Return type

[**CaseplanDataSchema**](CaseplanDataSchema)


## PostCasemanagementCaseplanPublish

> [**Caseplan**](Caseplan) PostCasemanagementCaseplanPublish (string caseplanId)


Publish Caseplan.

Requires ANY permissions: 

* caseManagement:caseplan:publish

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplanPublishExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.

            try
            { 
                // Publish Caseplan.
                Caseplan result = apiInstance.PostCasemanagementCaseplanPublish(caseplanId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplanPublish: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |

### Return type

[**Caseplan**](Caseplan)


## PostCasemanagementCaseplanStageplanReposition

> **Object** PostCasemanagementCaseplanStageplanReposition (string caseplanId, string stageplanId, StageplanReposition body)


Reposition a Stageplan within a draft Caseplan.

Requires ANY permissions: 

* caseManagement:stageplan:reposition

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplanStageplanRepositionExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var stageplanId = stageplanId_example;  // string | Stageplan identifier.
            var body = new StageplanReposition(); // StageplanReposition | Stageplan reposition request.

            try
            { 
                // Reposition a Stageplan within a draft Caseplan.
                Object result = apiInstance.PostCasemanagementCaseplanStageplanReposition(caseplanId, stageplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplanStageplanReposition: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **stageplanId** | **string**| Stageplan identifier. |  |
| **body** | [**StageplanReposition**](StageplanReposition)| Stageplan reposition request. |  |

### Return type

**Object**


## PostCasemanagementCaseplanStageplans

> [**Stageplan**](Stageplan) PostCasemanagementCaseplanStageplans (string caseplanId, StageplanCreate body)


Create a Stageplan on a draft Caseplan.

Requires ANY permissions: 

* caseManagement:stageplan:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplanStageplansExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var body = new StageplanCreate(); // StageplanCreate | Stageplan create request.

            try
            { 
                // Create a Stageplan on a draft Caseplan.
                Stageplan result = apiInstance.PostCasemanagementCaseplanStageplans(caseplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplanStageplans: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **body** | [**StageplanCreate**](StageplanCreate)| Stageplan create request. |  |

### Return type

[**Stageplan**](Stageplan)


## PostCasemanagementCaseplanVersions

> [**Caseplan**](Caseplan) PostCasemanagementCaseplanVersions (string caseplanId)


Create Caseplan version.

Requires ALL permissions: 

* caseManagement:caseplan:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplanVersionsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.

            try
            { 
                // Create Caseplan version.
                Caseplan result = apiInstance.PostCasemanagementCaseplanVersions(caseplanId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplanVersions: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |

### Return type

[**Caseplan**](Caseplan)


## PostCasemanagementCaseplans

> [**CaseplanCreateResponse**](CaseplanCreateResponse) PostCasemanagementCaseplans (CaseplanCreate body)


Create a Caseplan.

Requires ANY permissions: 

* caseManagement:caseplan:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplansExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var body = new CaseplanCreate(); // CaseplanCreate | Caseplan create request.

            try
            { 
                // Create a Caseplan.
                CaseplanCreateResponse result = apiInstance.PostCasemanagementCaseplans(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplans: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CaseplanCreate**](CaseplanCreate)| Caseplan create request. |  |

### Return type

[**CaseplanCreateResponse**](CaseplanCreateResponse)


## PostCasemanagementCaseplansQuery

> [**CaseplanQueryEntityListing**](CaseplanQueryEntityListing) PostCasemanagementCaseplansQuery (CaseplanQueryRequest body)


Query for Caseplans.

This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.

Requires ANY permissions: 

* caseManagement:caseplan:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCaseplansQueryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var body = new CaseplanQueryRequest(); // CaseplanQueryRequest | Caseplan query request.

            try
            { 
                // Query for Caseplans.
                CaseplanQueryEntityListing result = apiInstance.PostCasemanagementCaseplansQuery(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCaseplansQuery: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CaseplanQueryRequest**](CaseplanQueryRequest)| Caseplan query request. |  |

### Return type

[**CaseplanQueryEntityListing**](CaseplanQueryEntityListing)


## PostCasemanagementCases

> [**Case**](Case) PostCasemanagementCases (CaseCreate body)


Create a Case.

Requires ANY permissions: 

* caseManagement:case:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCasesExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var body = new CaseCreate(); // CaseCreate | Case create request.

            try
            { 
                // Create a Case.
                Case result = apiInstance.PostCasemanagementCases(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCases: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CaseCreate**](CaseCreate)| Case create request. |  |

### Return type

[**Case**](Case)


## PostCasemanagementCasesAssociationsQuery

> [**CaseAssociationQueryEntityListing**](CaseAssociationQueryEntityListing) PostCasemanagementCasesAssociationsQuery (CaseAssociationQuery body)


Query for Case associations by interaction.

Requires ANY permissions: 

* caseManagement:caseAssociation:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCasesAssociationsQueryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var body = new CaseAssociationQuery(); // CaseAssociationQuery | Case association query request.

            try
            { 
                // Query for Case associations by interaction.
                CaseAssociationQueryEntityListing result = apiInstance.PostCasemanagementCasesAssociationsQuery(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCasesAssociationsQuery: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CaseAssociationQuery**](CaseAssociationQuery)| Case association query request. |  |

### Return type

[**CaseAssociationQueryEntityListing**](CaseAssociationQueryEntityListing)


## PostCasemanagementCasesQueryJobs

> [**CaseQueryJobResponse**](CaseQueryJobResponse) PostCasemanagementCasesQueryJobs (CaseQueryJobCreate body)


Create a Case query job.

Requires ANY permissions: 

* caseManagement:queryJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostCasemanagementCasesQueryJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var body = new CaseQueryJobCreate(); // CaseQueryJobCreate | Case query job create request.

            try
            { 
                // Create a Case query job.
                CaseQueryJobResponse result = apiInstance.PostCasemanagementCasesQueryJobs(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PostCasemanagementCasesQueryJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**CaseQueryJobCreate**](CaseQueryJobCreate)| Case query job create request. |  |

### Return type

[**CaseQueryJobResponse**](CaseQueryJobResponse)


## PutCasemanagementCaseplanDataschema

> [**CaseplanDataSchema**](CaseplanDataSchema) PutCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body)


Update a data schema on a draft Caseplan.

Requires ALL permissions: 

* caseManagement:caseplanDataSchemas:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PutCasemanagementCaseplanDataschemaExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var schemaKeyName = schemaKeyName_example;  // string | Schema key (for example \"default\").
            var body = new CaseplanDataSchemaRequest(); // CaseplanDataSchemaRequest | Data schema reference.

            try
            { 
                // Update a data schema on a draft Caseplan.
                CaseplanDataSchema result = apiInstance.PutCasemanagementCaseplanDataschema(caseplanId, schemaKeyName, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PutCasemanagementCaseplanDataschema: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **schemaKeyName** | **string**| Schema key (for example \&quot;default\&quot;). |  |
| **body** | [**CaseplanDataSchemaRequest**](CaseplanDataSchemaRequest)| Data schema reference. |  |

### Return type

[**CaseplanDataSchema**](CaseplanDataSchema)


## PutCasemanagementCaseplanIntakesettings

> [**IntakeSettingsListing**](IntakeSettingsListing) PutCasemanagementCaseplanIntakesettings (string caseplanId, IntakeSettingsUpdate body)


Update the intake settings for a Caseplan.

Requires ANY permissions: 

* caseManagement:caseplanIntakeSettings:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PutCasemanagementCaseplanIntakesettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new CaseManagementApi();
            var caseplanId = caseplanId_example;  // string | Caseplan identifier.
            var body = new IntakeSettingsUpdate(); // IntakeSettingsUpdate | Intake settings update.

            try
            { 
                // Update the intake settings for a Caseplan.
                IntakeSettingsListing result = apiInstance.PutCasemanagementCaseplanIntakesettings(caseplanId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling CaseManagementApi.PutCasemanagementCaseplanIntakesettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **caseplanId** | **string**| Caseplan identifier. |  |
| **body** | [**IntakeSettingsUpdate**](IntakeSettingsUpdate)| Intake settings update. |  |

### Return type

[**IntakeSettingsListing**](IntakeSettingsListing)


_PureCloudPlatform.Client.V2 278.1.0_
