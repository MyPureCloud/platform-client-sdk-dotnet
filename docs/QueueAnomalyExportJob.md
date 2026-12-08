# QueueAnomalyExportJob

## ININ.PureCloudApi.Model.QueueAnomalyExportJob


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Status** | **string** | The status of the export job | |
| **DownloadUrl** | **string** | The URL from which to download the completed export. Populated when status is Complete | [optional] |
| **DownloadTemplate** | [**QueueAnomalyExportJobTemplate**](QueueAnomalyExportJobTemplate) | Anomalies always come through downloadUrl, the schema included here is just for documentation | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
