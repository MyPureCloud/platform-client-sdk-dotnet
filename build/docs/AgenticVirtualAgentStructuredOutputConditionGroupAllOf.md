# AgenticVirtualAgentStructuredOutputConditionGroupAllOf

## ININ.PureCloudApi.Model.AgenticVirtualAgentStructuredOutputConditionGroupAllOf


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Group** | **string** | Logical operator used to combine the rules in this group. | |
| **Rules** | [**List&lt;AgenticVirtualAgentStructuredOutputCondition&gt;**](AgenticVirtualAgentStructuredOutputCondition) | Structured output rules or nested condition groups in this group. AgenticVirtualAgentStructuredOutputCondition is defined as an interface (abstract class). In this context, it means the property value is an instance of one of the following class variants: AgenticVirtualAgentStructuredOutputRule, AgenticVirtualAgentStructuredOutputConditionGroup or AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion. AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | |



_PureCloudPlatform.Client.V2 278.0.0_
