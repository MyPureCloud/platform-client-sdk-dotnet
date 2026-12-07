# GetDiscoveryResponse

## ININ.PureCloudApi.Model.GetDiscoveryResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **SnapshotId** | **string** | The snapshot ID for the discovery job. | [optional] |
| **SnapshotStatus** | **string** | The current status of the discovery snapshot. | [optional] |
| **Items** | [**List&lt;RfcMetadata&gt;**](RfcMetadata) | List of RFC metadata items (only present when status is READY). | [optional] |
| **ErrorCode** | **string** | Error code (only present when status is FAILED). | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
