# AgenticVirtualAgentToolOutputInstruction

## ININ.PureCloudApi.Model.AgenticVirtualAgentToolOutputInstruction

AgenticVirtualAgentToolOutputInstruction is the parent class of [AgenticVirtualAgentPythonOutputInstruction](AgenticVirtualAgentPythonOutputInstruction), [AgenticVirtualAgentStructuredOutputInstruction](AgenticVirtualAgentStructuredOutputInstruction), and [AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion](AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion).

[AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion](AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion) is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the AgenticVirtualAgentToolOutputInstruction class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Output instruction type discriminator. | |
| **Then** | **string** | Instruction to follow when the condition is met. | |



_PureCloudPlatform.Client.V2 278.1.0_
