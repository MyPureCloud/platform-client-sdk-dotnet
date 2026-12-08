# CapabilitiesFlowType

## ININ.PureCloudApi.Model.CapabilitiesFlowType


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **IsAvailable** | **bool?** |  | [optional] |
| **UnavailableReason** | [**CapabilitiesUnavailableReason**](CapabilitiesUnavailableReason) |  | [optional] |
| **Components** | [**Dictionary&lt;string, CapabilitiesFlowComponent&gt;**](CapabilitiesFlowComponent) |  | [optional] |
| **IsSecure** | **bool?** |  | [optional] |
| **SupportsLanguages** | [**CapabilitiesFlowTypeLanguageSupport**](CapabilitiesFlowTypeLanguageSupport) |  | [optional] |
| **UserCreatable** | [**CapabilitiesAvailability**](CapabilitiesAvailability) |  | [optional] |
| **MaxSize** | **int?** |  | [optional] |
| **UserVariableLimits** | [**CapabilitiesFlowTypeUserVariableLimits**](CapabilitiesFlowTypeUserVariableLimits) | Flow type user variable limits | [optional] |
| **Limits** | [**CapabilitiesFlowTypeLimitInfo**](CapabilitiesFlowTypeLimitInfo) | Limit information for this flow type | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
