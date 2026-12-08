# ArchitectPromptResourceNotificationPromptResourceNotification

## ININ.PureCloudApi.Model.ArchitectPromptResourceNotificationPromptResourceNotification


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **PromptId** | **string** | Id of the prompt that this notification is for. | [optional] |
| **Id** | **string** | Id of the prompt resource that this notification is for. | [optional] |
| **Language** | **string** | Language resource that this notification is for. | [optional] |
| **MediaUri** | **string** | Uri to the file for this prompt resource. | [optional] |
| **UploadStatus** | **string** | Current upload status of the prompt resource (created, uploaded, transcoded, transcodeFailed). | [optional] |
| **DurationSeconds** | **double?** | Duration (in seconds) for the transcoded audio file. | [optional] |
| **AudioFormat** | [**ArchitectPromptResourceNotificationPromptResourceAudioFormat**](ArchitectPromptResourceNotificationPromptResourceAudioFormat) |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
