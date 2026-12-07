# AgenticVirtualAgentDataActionToolAllOf

## ININ.PureCloudApi.Model.AgenticVirtualAgentDataActionToolAllOf


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Errors** | [**List&lt;AgenticVirtualAgentToolError&gt;**](AgenticVirtualAgentToolError) | Error types this tool can raise. | [optional] |
| **Inputs** | [**List&lt;AgenticVirtualAgentToolInput&gt;**](AgenticVirtualAgentToolInput) | Inputs passed to this data action tool. | [optional] |
| **Output** | **string** | Name of the output type this tool returns when it completes successfully. | [optional] |
| **InputValidation** | [**List&lt;AgenticVirtualAgentInputValidation&gt;**](AgenticVirtualAgentInputValidation) | Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **Schemas** | [**AgenticVirtualAgentDataActionSchemas**](AgenticVirtualAgentDataActionSchemas) | Data action input and output JSON schemas used as schema metadata. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
