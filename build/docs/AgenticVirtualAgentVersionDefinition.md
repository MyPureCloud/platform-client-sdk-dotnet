# AgenticVirtualAgentVersionDefinition

## ININ.PureCloudApi.Model.AgenticVirtualAgentVersionDefinition


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Role** | **string** | A brief description of the virtual agent&#39;s high-level capabilities. Specific policies go in the instructions field. | |
| **Instructions** | **List&lt;string&gt;** | List of instructions, rules, or guidelines the virtual agent must always follow. | |
| **Guardrails** | [**AgenticVirtualAgentGuardrails**](AgenticVirtualAgentGuardrails) | Custom guardrail rules used to detect and block matching user behavior. | [optional] |
| **Tools** | [**List&lt;AgenticVirtualAgentTool&gt;**](AgenticVirtualAgentTool) | Tools available to the virtual agent. Each tool is a single action the virtual agent can take, and the virtual agent can call multiple tools in a single turn before responding to the user. AgenticVirtualAgentTool is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentDataActionTool (type: DataAction), AgenticVirtualAgentExternalA2AServerTool (type: ExternalA2AServer), AgenticVirtualAgentKnowledgeBaseTool (type: KnowledgeBase), AgenticVirtualAgentKnowledgeSettingTool (type: KnowledgeSetting), AgenticVirtualAgentMcpTool (type: MCP) or AgenticVirtualAgentToolOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **Types** | [**List&lt;AgenticVirtualAgentTypeDefinition&gt;**](AgenticVirtualAgentTypeDefinition) | Types the virtual agent can use for tool inputs, return types, and errors. | [optional] |
| **Events** | [**List&lt;AgenticVirtualAgentEventSettings&gt;**](AgenticVirtualAgentEventSettings) | Event settings for the virtual agent. Guardrails events configure generated guardrail behavior. AgenticVirtualAgentEventSettings is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentEscalationEventSettings (type: Escalation), AgenticVirtualAgentGuardrailsSettings (type: Guardrails), AgenticVirtualAgentUserExitEventSettings (type: UserExit) or AgenticVirtualAgentEventSettingsOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentEventSettingsOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **Settings** | [**AgenticVirtualAgentVersionSettings**](AgenticVirtualAgentVersionSettings) | Additional settings for the virtual agent version. | [optional] |
| **Model** | **string** | The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
