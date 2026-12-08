# AgenticVirtualAgentStructuredInputValidation

## ININ.PureCloudApi.Model.AgenticVirtualAgentStructuredInputValidation

AgenticVirtualAgentStructuredInputValidation is a child class of [AgenticVirtualAgentInputValidation](AgenticVirtualAgentInputValidation).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "Structured" for this class. Validation type discriminator. | |
| **If** | [**AgenticVirtualAgentStructuredConditionGroup**](AgenticVirtualAgentStructuredConditionGroup) | Structured condition group that must evaluate to true before invoking the tool. | |
| **Else** | **string** | Instruction for the virtual agent when the validation condition is not met. | |



_PureCloudPlatform.Client.V2 278.1.0_
