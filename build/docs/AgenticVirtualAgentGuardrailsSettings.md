# AgenticVirtualAgentGuardrailsSettings

## ININ.PureCloudApi.Model.AgenticVirtualAgentGuardrailsSettings

AgenticVirtualAgentGuardrailsSettings is a child class of [AgenticVirtualAgentEventSettings](AgenticVirtualAgentEventSettings).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "Guardrails" for this class. Event type discriminator. | |
| **Message** | **string** | Message the virtual agent should return when this event is handled. | [optional] |
| **ViolationThreshold** | **int?** | Number of guardrail violations allowed before the threshold is crossed. | |
| **ViolationThresholdCrossedMessage** | **string** | Message the virtual agent should return when the guardrail violation threshold is crossed. | |



_PureCloudPlatform.Client.V2 278.0.0_
