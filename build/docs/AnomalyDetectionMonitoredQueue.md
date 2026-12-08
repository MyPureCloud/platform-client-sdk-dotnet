# AnomalyDetectionMonitoredQueue

## ININ.PureCloudApi.Model.AnomalyDetectionMonitoredQueue


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **OverallAnomalyScore** | **double?** | System-determined numeric value representing how anomalous the queue was when last evaluated. Only present when the queue has been evaluated by the anomaly detection model | [optional] |
| **DateLastEvaluated** | **DateTime?** | The timestamp when the queue was last evaluated for anomalies, in ISO-8601 format. Only present when the queue has been evaluated by the anomaly detection model | [optional] |
| **DateModified** | **DateTime?** | The timestamp when this monitoring configuration was last updated, in ISO-8601 format | |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
