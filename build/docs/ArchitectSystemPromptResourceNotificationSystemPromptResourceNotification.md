# ArchitectSystemPromptResourceNotificationSystemPromptResourceNotification

## ININ.PureCloudApi.Model.ArchitectSystemPromptResourceNotificationSystemPromptResourceNotification


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **PromptId** | **string** | Id of the prompt that this notification is for. | [optional] |
| **Id** | **string** | Id of the prompt resource that this notification is for. | [optional] |
| **Language** | **string** | Language resource that this notification is for. | [optional] |
| **MediaUri** | **string** | Uri to the file for this system prompt resource. | [optional] |
| **UploadStatus** | **string** | Current upload status of the prompt resource (created, uploaded, transcoded, transcodeFailed). | [optional] |
| **DurationSeconds** | **double?** | Duration (in seconds) for the transcoded audio file. | [optional] |
| **AudioFormat** | [**ArchitectSystemPromptResourceNotificationPromptResourceAudioFormat**](ArchitectSystemPromptResourceNotificationPromptResourceAudioFormat) |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
