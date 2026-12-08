# GenericDataIngestionRuleResponse

## ININ.PureCloudApi.Model.GenericDataIngestionRuleResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | ID of the data ingestion rule. | [optional] |
| **Name** | **string** | The name of the data ingestion rule. | [optional] |
| **Description** | **string** | A description of the data ingestion rule. | [optional] |
| **Status** | **string** | The status of the data ingestion rule. | [optional] |
| **Version** | **int?** | The version number of the data ingestion rule. | [optional] |
| **DateCreated** | **DateTime?** | Timestamp indicating when the data ingestion rule was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | Timestamp indicating when the data ingestion rule was last updated. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Platform** | **string** | The platform of the data ingestion rule. | [optional] |
| **IngestionRuleInfo** | [**MessageInfo**](MessageInfo) | The Info about ingestion rule. | [optional] |
| **Countries** | **List&lt;string&gt;** | ISO 3166-1 alpha-2 country codes where Data Ingestion Rules should apply. Defaults to worldwide. | [optional] |
| **NonOwnedAccount** | **Object** | The non-owned Instagram account for listening. Can be present when source is External. | [optional] |
| **Hashtags** | **Object** | The hashtags configuration for listening. Can be present when source is External. | [optional] |
| **IntegrationId** | **string** | The Integration Id from which public social posts are ingested. | [optional] |
| **SearchTerms** | **string** | Search terms for X (formally Twitter). | [optional] |
| **MessageTypes** | **List&lt;string&gt;** | Array of message types to fetch when source type is external. | [optional] |
| **PageId** | **string** | The ID of the Facebook page when source is external. | [optional] |
| **ExternalSource** | [**DomainEntityRef**](DomainEntityRef) | The external source associated with this data ingestion rule, which is used when performing identity resolution. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
