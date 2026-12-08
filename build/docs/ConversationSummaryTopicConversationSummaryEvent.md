# ConversationSummaryTopicConversationSummaryEvent

## ININ.PureCloudApi.Model.ConversationSummaryTopicConversationSummaryEvent


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **ConversationId** | **Guid?** |  | [optional] |
| **QueueId** | **Guid?** |  | [optional] |
| **Participants** | [**List&lt;ConversationSummaryTopicConversationSummaryParticipant&gt;**](ConversationSummaryTopicConversationSummaryParticipant) |  | [optional] |
| **CommunicationIds** | **List&lt;string&gt;** |  | [optional] |
| **LatestCommunicationId** | **Guid?** |  | [optional] |
| **CreatedDate** | **DateTime?** |  | [optional] |
| **MessageType** | **string** |  | [optional] |
| **MediaType** | **string** |  | [optional] |
| **SummaryId** | **Guid?** |  | [optional] |
| **Language** | **string** |  | [optional] |
| **Summary** | [**ConversationSummaryTopicConversationSummary**](ConversationSummaryTopicConversationSummary) |  | [optional] |
| **Headline** | [**ConversationSummaryTopicConversationHeadline**](ConversationSummaryTopicConversationHeadline) |  | [optional] |
| **Reason** | [**ConversationSummaryTopicConversationReason**](ConversationSummaryTopicConversationReason) |  | [optional] |
| **Resolution** | [**ConversationSummaryTopicConversationResolution**](ConversationSummaryTopicConversationResolution) |  | [optional] |
| **FollowupActions** | [**List&lt;ConversationSummaryTopicConversationFollowupAction&gt;**](ConversationSummaryTopicConversationFollowupAction) |  | [optional] |
| **ExtractedEntities** | [**List&lt;ConversationSummaryTopicSummaryExtractedCustomEntity&gt;**](ConversationSummaryTopicSummaryExtractedCustomEntity) |  | [optional] |
| **WrapUpCodes** | [**List&lt;ConversationSummaryTopicConversationWrapUpCode&gt;**](ConversationSummaryTopicConversationWrapUpCode) |  | [optional] |
| **WrapUpCodePredictionEnabled** | **bool?** |  | [optional] |
| **TriggerSource** | [**ConversationSummaryTopicTriggerSource**](ConversationSummaryTopicTriggerSource) |  | [optional] |
| **SummarySourceType** | **string** |  | [optional] |
| **TriggerType** | **string** |  | [optional] |
| **LastEditedBy** | [**ConversationSummaryTopicConversationSummaryParticipant**](ConversationSummaryTopicConversationSummaryParticipant) |  | [optional] |
| **ErrorType** | **string** |  | [optional] |
| **DurationMs** | **long?** |  | [optional] |
| **Labels** | [**List&lt;ConversationSummaryTopicConversationSummaryLabel&gt;**](ConversationSummaryTopicConversationSummaryLabel) |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
