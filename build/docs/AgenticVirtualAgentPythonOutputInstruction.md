# AgenticVirtualAgentPythonOutputInstruction

## ININ.PureCloudApi.Model.AgenticVirtualAgentPythonOutputInstruction

AgenticVirtualAgentPythonOutputInstruction is a child class of [AgenticVirtualAgentToolOutputInstruction](AgenticVirtualAgentToolOutputInstruction).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "Python" for this class. Output instruction type discriminator. | |
| **Then** | **string** | Instruction to follow when the condition is met. | |
| **When** | **string** | Python condition evaluated against the successful tool result to determine when this instruction applies. | |



_PureCloudPlatform.Client.V2 278.0.0_
