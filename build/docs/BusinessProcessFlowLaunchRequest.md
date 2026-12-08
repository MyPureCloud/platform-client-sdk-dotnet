# BusinessProcessFlowLaunchRequest

## ININ.PureCloudApi.Model.BusinessProcessFlowLaunchRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **FlowId** | **string** | ID of the business process flow to launch. | |
| **FlowVersion** | **string** | The version of the flow to launch. Omit this value (or supply null/empty) to use the latest published version. Supply &#39;debug&#39; to launch the flow&#39;s current debug version. | [optional] |
| **InputData** | **Dictionary&lt;string, Object&gt;** | Input values to the flow. Valid values are defined by a flow&#39;s input JSON schema. | [optional] |
| **FlowInstanceName** | **string** | The execution name to give this flow instance. Execution names can be given when launching workflows and business process flows at the time of launch. The name cannot be longer than 180 characters or contain any of these characters: . { } ? | [optional] |
| **ConversationId** | **string** | The ID of the conversation this flow execution is related to. | [optional] |
| **Language** | **string** | The language to run the flow in, specified as a language tag, for example en-US. The language tag is matched case-insensitively against the flow&#39;s supported languages. If no match is found, the flow&#39;s configured default language is used at runtime. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
