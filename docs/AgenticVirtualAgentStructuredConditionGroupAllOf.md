# AgenticVirtualAgentStructuredConditionGroupAllOf

## ININ.PureCloudApi.Model.AgenticVirtualAgentStructuredConditionGroupAllOf


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Group** | **string** | Logical operator used to combine the rules in this group. | |
| **Rules** | [**List&lt;AgenticVirtualAgentStructuredCondition&gt;**](AgenticVirtualAgentStructuredCondition) | Structured rules or nested condition groups in this group. AgenticVirtualAgentStructuredCondition is defined as an interface (abstract class). In this context, it means the property value is an instance of one of the following class variants: AgenticVirtualAgentStructuredRule, AgenticVirtualAgentStructuredConditionGroup or AgenticVirtualAgentStructuredConditionOutdatedSdkVersion. AgenticVirtualAgentStructuredConditionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | |



_PureCloudPlatform.Client.V2 278.1.0_
