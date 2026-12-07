# GetGenerationResponse

## ININ.PureCloudApi.Model.GetGenerationResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **SnapshotId** | **string** | The snapshot ID for the generation job. | [optional] |
| **RfcName** | **string** | The name of the RFC (Reason For Contact). | [optional] |
| **GenerationStatus** | **string** | The current status of the generation job. | [optional] |
| **GuideDraft** | **string** | The generated guide draft (only present when status is READY). | [optional] |
| **ErrorCode** | **string** | Error code (only present when status is FAILED). | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
