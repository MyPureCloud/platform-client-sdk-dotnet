# AgenticVirtualAgentDataActionTool

## ININ.PureCloudApi.Model.AgenticVirtualAgentDataActionTool

AgenticVirtualAgentDataActionTool is a child class of [AgenticVirtualAgentTool](AgenticVirtualAgentTool).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "DataAction" for this class. Tool type discriminator. | |
| **Name** | **string** | Name of the tool. Use a clear, specific action name. | |
| **Description** | **string** | Additional information about how this tool works to help the virtual agent decide when and how to use it. | |
| **InputInstructions** | **List&lt;string&gt;** | Additional instructions specific to using this tool. | [optional] |
| **OutputInstructions** | [**List&lt;AgenticVirtualAgentToolOutputInstruction&gt;**](AgenticVirtualAgentToolOutputInstruction) | Instructions that apply after successful tool execution based on tool output conditions. AgenticVirtualAgentToolOutputInstruction is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonOutputInstruction (type: Python), AgenticVirtualAgentStructuredOutputInstruction (type: Structured) or AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **Target** | [**DomainEntityRef**](DomainEntityRef) | Resource selected for this tool. | |
| **Errors** | [**List&lt;AgenticVirtualAgentToolError&gt;**](AgenticVirtualAgentToolError) | Error types this tool can raise. | [optional] |
| **Inputs** | [**List&lt;AgenticVirtualAgentToolInput&gt;**](AgenticVirtualAgentToolInput) | Inputs passed to this data action tool. | [optional] |
| **Output** | **string** | Name of the output type this tool returns when it completes successfully. | [optional] |
| **InputValidation** | [**List&lt;AgenticVirtualAgentInputValidation&gt;**](AgenticVirtualAgentInputValidation) | Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **Schemas** | [**AgenticVirtualAgentDataActionSchemas**](AgenticVirtualAgentDataActionSchemas) | Data action input and output JSON schemas used as schema metadata. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
