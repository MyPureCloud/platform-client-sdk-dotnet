# AgenticVirtualAgentKnowledgeSettingToolAllOf

## ININ.PureCloudApi.Model.AgenticVirtualAgentKnowledgeSettingToolAllOf


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Inputs** | [**List&lt;AgenticVirtualAgentToolInput&gt;**](AgenticVirtualAgentToolInput) | Inputs for this knowledge tool. Knowledge tool inputs are used for gating/preconditions only and are not sent with the underlying tool at runtime. | [optional] |
| **InputValidation** | [**List&lt;AgenticVirtualAgentInputValidation&gt;**](AgenticVirtualAgentInputValidation) | Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
