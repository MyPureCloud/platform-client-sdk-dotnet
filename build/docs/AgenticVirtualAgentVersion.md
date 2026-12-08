# AgenticVirtualAgentVersion

## ININ.PureCloudApi.Model.AgenticVirtualAgentVersion


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Version** | **string** | The virtual agent version. | [optional] |
| **SelfUri** | **string** |  | [optional] |
| **VirtualAgent** | [**AddressableEntityRef**](AddressableEntityRef) | The virtual agent this version belongs to. | [optional] |
| **Status** | **string** | The current status of the virtual agent version. | [optional] |
| **DateCreated** | **DateTime?** | The date and time the virtual agent version was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | The date and time the virtual agent version was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Definition** | [**AgenticVirtualAgentVersionDefinition**](AgenticVirtualAgentVersionDefinition) | The definition of the virtual agent. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
