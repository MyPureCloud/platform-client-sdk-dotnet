# AgentMaxUtilizationResponse

## ININ.PureCloudApi.Model.AgentMaxUtilizationResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Utilization** | [**Dictionary&lt;string, MediaUtilization&gt;**](MediaUtilization) | Map of media type to utilization settings. | [optional] |
| **LabelUtilizations** | [**Dictionary&lt;string, LabelUtilizationResponse&gt;**](LabelUtilizationResponse) | Map of label ids to utilization settings. | [optional] |
| **MaxInboundCalls** | **int?** | Max number of inbound voice calls. | [optional] |
| **Level** | **string** |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
