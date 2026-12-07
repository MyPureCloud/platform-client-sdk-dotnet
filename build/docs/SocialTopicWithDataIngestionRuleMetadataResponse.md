# SocialTopicWithDataIngestionRuleMetadataResponse

## ININ.PureCloudApi.Model.SocialTopicWithDataIngestionRuleMetadataResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | ID of the social topic. | [optional] |
| **Name** | **string** | The name of the social topic. | [optional] |
| **Description** | **string** | A description of the social topic. | [optional] |
| **DateCreated** | **DateTime?** | Timestamp indicating when the social topic was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | Timestamp indicating when the social topic was last updated. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DivisionId** | **string** | The ID of the division to which the social topic belongs to. | [optional] |
| **Status** | **string** | The status of the social topic. | [optional] |
| **DataIngestionRulesMetadata** | [**List&lt;DataIngestionRulesMetadata&gt;**](DataIngestionRulesMetadata) | The data ingestion rule metadata. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
