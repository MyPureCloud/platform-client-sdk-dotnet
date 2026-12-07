# AgenticVirtualAgentVersionJob

## ININ.PureCloudApi.Model.AgenticVirtualAgentVersionJob


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Status** | **string** | The status of the job. | [optional] |
| **Errors** | [**List&lt;ErrorBody&gt;**](ErrorBody) | The list of errors in case of job failure. | [optional] |
| **TokenCount** | **int?** | The token count for the version definition at publish time, if available. | [optional] |
| **VirtualAgentVersion** | [**AgenticVirtualAgentVersion**](AgenticVirtualAgentVersion) | The version of the virtual agent. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
