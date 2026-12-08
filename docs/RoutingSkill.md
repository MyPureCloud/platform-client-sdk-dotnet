# RoutingSkill

## ININ.PureCloudApi.Model.RoutingSkill


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** | The name of the skill. | |
| **Division** | [**Division**](Division) | The id of the division this skill belongs to. | [optional] |
| **DateModified** | **DateTime?** | Date last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **State** | **string** | The current state for this skill. | [optional] |
| **Version** | **string** | Required when updating. Version must be the current version. Only the system can assign version. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
