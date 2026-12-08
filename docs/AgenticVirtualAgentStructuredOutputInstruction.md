# AgenticVirtualAgentStructuredOutputInstruction

## ININ.PureCloudApi.Model.AgenticVirtualAgentStructuredOutputInstruction

AgenticVirtualAgentStructuredOutputInstruction is a child class of [AgenticVirtualAgentToolOutputInstruction](AgenticVirtualAgentToolOutputInstruction).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "Structured" for this class. Output instruction type discriminator. | |
| **Then** | **string** | Instruction to follow when the condition is met. | |
| **When** | [**AgenticVirtualAgentStructuredOutputConditionGroup**](AgenticVirtualAgentStructuredOutputConditionGroup) | Structured condition group evaluated against the successful tool result to determine when this instruction applies. Output rules identify the value to evaluate with a mapping path into the tool output type. | |



_PureCloudPlatform.Client.V2 278.1.0_
