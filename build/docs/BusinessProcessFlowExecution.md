# BusinessProcessFlowExecution

## ININ.PureCloudApi.Model.BusinessProcessFlowExecution


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The flow execution ID | [optional] |
| **Name** | **string** |  | [optional] |
| **FlowVersion** | [**DomainEntityRef**](DomainEntityRef) | The version of the flow that was launched. | [optional] |
| **FlowIsDebug** | **bool?** | Whether the flow was launched as a test. | [optional] |
| **InvokingUser** | [**DomainEntityRef**](DomainEntityRef) | The user that launched the flow. Not present if an OAuth client launched it with a client credentials grant. | [optional] |
| **InvokingOauthClient** | [**DomainEntityRef**](DomainEntityRef) | The OAuth client that made the launch request, if there was one. | [optional] |
| **FlowInstanceName** | **string** | The name the launch gave this flow instance, if it gave one. | [optional] |
| **Conversation** | [**DomainEntityRef**](DomainEntityRef) | The conversation to which this flow execution is related, if the launch named one. | [optional] |
| **DateStarted** | **DateTime?** | The time the flow was launched. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ | [optional] |
| **FlowStatus** | **string** | The flow&#39;s running status, which indicates whether the flow is running normally or completed, etc. | [optional] |
| **DateEnded** | **DateTime?** | The time the flow ended. Only present once the flow has ended. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ | [optional] |
| **FlowOutcomeValue** | **string** | Whether the flow achieved its outcome. Only present once the flow has ended. | [optional] |
| **FlowErrorInfo** | [**ErrorBody**](ErrorBody) | Additional information if the flow is in error or has failed. | [optional] |
| **OutputData** | **Dictionary&lt;string, Object&gt;** | The current values of the flow&#39;s output variables, by variable name, whatever state the flow is in. While the flow is running, they can still change. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
