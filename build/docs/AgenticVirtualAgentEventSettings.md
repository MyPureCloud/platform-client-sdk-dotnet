# AgenticVirtualAgentEventSettings

## ININ.PureCloudApi.Model.AgenticVirtualAgentEventSettings

AgenticVirtualAgentEventSettings is the parent class of [AgenticVirtualAgentEscalationEventSettings](AgenticVirtualAgentEscalationEventSettings), [AgenticVirtualAgentGuardrailsSettings](AgenticVirtualAgentGuardrailsSettings), [AgenticVirtualAgentUserExitEventSettings](AgenticVirtualAgentUserExitEventSettings), and [AgenticVirtualAgentEventSettingsOutdatedSdkVersion](AgenticVirtualAgentEventSettingsOutdatedSdkVersion).

[AgenticVirtualAgentEventSettingsOutdatedSdkVersion](AgenticVirtualAgentEventSettingsOutdatedSdkVersion) is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the AgenticVirtualAgentEventSettings class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Event type discriminator. | |
| **Message** | **string** | Message the virtual agent should return when this event is handled. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
