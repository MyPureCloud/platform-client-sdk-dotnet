# CapabilitiesLimitCondition

## ININ.PureCloudApi.Model.CapabilitiesLimitCondition


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **IsAvailable** | **bool?** | Whether this limit is available for the organization | [optional] |
| **Value** | [**CapabilitiesLimitValue**](CapabilitiesLimitValue) | The resolved limit value | [optional] |
| **FlowTypes** | [**Dictionary&lt;string, CapabilitiesLimitCondition&gt;**](CapabilitiesLimitCondition) | Flow-type-specific limit overrides that take precedence over the action-level default.  Only present on action limits. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
