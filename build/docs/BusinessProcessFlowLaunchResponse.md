# BusinessProcessFlowLaunchResponse

## ININ.PureCloudApi.Model.BusinessProcessFlowLaunchResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The flow execution ID | [optional] |
| **Name** | **string** |  | [optional] |
| **FlowVersion** | [**DomainEntityRef**](DomainEntityRef) | The version of the flow that launched | [optional] |
| **FlowInstanceName** | **string** | If available, the execution name for this flow instance. Execution names can be given when launching workflows and business process flows at the time of launch. | [optional] |
| **Conversation** | [**DomainEntityRef**](DomainEntityRef) | The conversation to which this flow execution is related | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
