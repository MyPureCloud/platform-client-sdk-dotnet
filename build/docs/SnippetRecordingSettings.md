# SnippetRecordingSettings

## ININ.PureCloudApi.Model.SnippetRecordingSettings


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DaysToArchive** | **int?** | The number of days after a snippet recording has ended before it is archived. Use -1 to never archive, or a positive number | [optional] |
| **DaysToDelete** | **int?** | The number of days after a snippet recording has ended before it is deleted. Use -1 to retain indefinitely, or a positive number | [optional] |
| **ExportIntegration** | [**DomainEntityRef**](DomainEntityRef) | The aws-s3-recording-bulk-actions-integration used for snippet recording exports. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
