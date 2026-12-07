# DynamicListValuesAllOf

## ININ.PureCloudApi.Model.DynamicListValuesAllOf


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DataActionId** | **string** | The ID of the data action to invoke at runtime to retrieve list values and synonyms. | |
| **Inputs** | [**List&lt;DataActionInput&gt;**](DataActionInput) | Array of input mappings for the data action. Maps guide variables to data action input parameters. | [optional] |
| **FieldMapping** | [**FieldMapping**](FieldMapping) | Maps data action output fields to list values/synonyms. | |
| **MatchType** | **string** | Defines how matching should work at runtime. Only &#39;Exact&#39; matching is supported for dynamic lists. | |



_PureCloudPlatform.Client.V2 278.0.0_
