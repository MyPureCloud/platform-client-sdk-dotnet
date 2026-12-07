# ConversationContentSurvey

## ININ.PureCloudApi.Model.ConversationContentSurvey


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **SurveyId** | **string** | Unique identifier of the survey instance created by Quality Management. | |
| **SurveyFormId** | **string** | Identifier of the published survey form version pinned to this survey, used to fetch the form from Composer. | |
| **DateExpires** | **DateTime?** | Time at which the survey closes. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | |
| **InvitationTitle** | **string** | Invitation headline, mapped to the native card title. | |
| **InvitationButtonText** | **string** | Call-to-action label for the survey button. | |
| **InvitationMedia** | [**ConversationContentAttachment**](ConversationContentAttachment) | Invitation header image, where the channel supports one. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
