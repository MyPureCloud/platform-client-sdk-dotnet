# OrganizationsExport

## ININ.PureCloudApi.Model.OrganizationsExport


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **DivisionIds** | **List&lt;string&gt;** | Division IDs of entities. If omitted or empty on create, the caller&#39;s divisions are used. In responses, an empty list means all divisions. * means the Unassigned division | [optional] |
| **CreatedBy** | [**DomainEntityRef**](DomainEntityRef) | The user that created this request | [optional] |
| **DateCreated** | **DateTime?** | When the request was submitted. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateCompletion** | **DateTime?** | When the request reached a terminal state. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Status** | **string** | The status of the request | [optional] |
| **DownloadUrl** | **string** | The location where the results of the request can be retrieved | [optional] |
| **ResultRowCount** | **int?** | Number of rows returned by the export query | [optional] |
| **QueryConditions** | [**OrganizationsExportQueryConditions**](OrganizationsExportQueryConditions) | Query conditions to apply on export | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
