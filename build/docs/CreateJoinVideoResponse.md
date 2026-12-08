# CreateJoinVideoResponse

## ININ.PureCloudApi.Model.CreateJoinVideoResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **CommunicationId** | **string** | The communication id for the video or modified by the command. | [optional] |
| **ConversationId** | **string** | The conversation id for the conversation created or modified by the command. | [optional] |
| **JoinCode** | **string** | The join code for the video conference. Only returned by the voice-to-video upgrade endpoint (POST /conversations/videos/{conversationId}/agentconference/communications/{communicationId}); not populated by POST /conversations/videos. Valid until dateJoinCodeExpires or until a guest uses it. One-time use. | [optional] |
| **DateJoinCodeExpires** | **DateTime?** | When the join code expires. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z. Present only when joinCode is present. | [optional] |
| **JoinCodeExpiresInMs** | **long?** | Milliseconds until the join code expires, measured when the response was sent. Unlike dateJoinCodeExpires, it doesn&#39;t depend on the client&#39;s clock. Present only when joinCode is present. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
