# AnalyticsConversationWithoutAttributes

## ININ.PureCloudApi.Model.AnalyticsConversationWithoutAttributes


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **AccessAttributes** | **List&lt;string&gt;** | Set of attributes that limit which users can access the conversation | [optional] |
| **AssociatedConversationId** | **string** | ID of the conversation the initiator is signaling this new conversation is associated with | [optional] |
| **ConferenceStart** | **DateTime?** | The start time of a conference call. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **ConsultationConversationIds** | **List&lt;string&gt;** | Set of conversationIds the initiator has signaled this conversation is associated with | [optional] |
| **ConversationEnd** | **DateTime?** | The end time of a conversation. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **ConversationId** | **string** | Unique identifier for the conversation | [optional] |
| **ConversationInitiator** | **string** | Indicates the participant purpose of the participant initiating a message conversation | [optional] |
| **ConversationStart** | **DateTime?** | The start time of a conversation. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **CustomerParticipation** | **bool?** | Indicates a messaging conversation in which the customer participated by sending at least one message | [optional] |
| **DivisionIds** | **List&lt;string&gt;** | Identifier(s) of division(s) associated with a conversation | [optional] |
| **ExternalTag** | **string** | External tag for the conversation | [optional] |
| **InactivityTimeout** | **DateTime?** | The time in the future, after which this conversation would be considered inactive. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **KnowledgeBaseIds** | **List&lt;string&gt;** | The unique identifier(s) of the knowledge base(s) used | [optional] |
| **MediaStatsMinConversationMos** | **double?** | The lowest estimated average MOS among all the audio streams belonging to this conversation | [optional] |
| **MediaStatsMinConversationRFactor** | **double?** | The lowest R-factor value among all of the audio streams belonging to this conversation | [optional] |
| **OriginatingDirection** | **string** | The original direction of the conversation | [optional] |
| **OriginatingSocialMediaPublic** | **bool?** | Indicates that the conversation originated from a public message on social media | [optional] |
| **SelfServed** | **bool?** | Indicates whether all flow sessions were self serviced | [optional] |
| **Evaluations** | [**List&lt;AnalyticsEvaluation&gt;**](AnalyticsEvaluation) | Evaluations associated with this conversation | [optional] |
| **Surveys** | [**List&lt;AnalyticsSurvey&gt;**](AnalyticsSurvey) | Surveys associated with this conversation | [optional] |
| **Resolutions** | [**List&lt;AnalyticsResolution&gt;**](AnalyticsResolution) | Resolutions associated with this conversation | [optional] |
| **Participants** | [**List&lt;AnalyticsParticipantWithoutAttributes&gt;**](AnalyticsParticipantWithoutAttributes) | Participants in the conversation | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
