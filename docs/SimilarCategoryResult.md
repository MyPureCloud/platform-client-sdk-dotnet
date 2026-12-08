# SimilarCategoryResult

## ININ.PureCloudApi.Model.SimilarCategoryResult


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** | Name of the category | |
| **Description** | **string** | Description of the category | |
| **DateCreated** | **DateTime?** | Creation date of the category. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Usage** | [**List&lt;CustomerIntentUsage&gt;**](CustomerIntentUsage) | Places where the category is used. Omitted when usage tracking is off or includeUsage is false or omitted. Otherwise, empty when unused or populated with usage entries. | [optional] |
| **Distance** | **double?** | The distance score indicating similarity (lower is more similar) | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
