# AnomalyDetectionQueueAnalysis

## ININ.PureCloudApi.Model.AnomalyDetectionQueueAnalysis


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Metric** | **string** | The name of the metric for which analysis was performed | |
| **MediaType** | **string** | The media type that was analyzed | |
| **DateLastUpdated** | **DateTime?** | The timestamp when the model was last updated, in ISO-8601 format | |
| **AnalysisCode** | **string** | When specified, indicates issues with the anomaly detection analysis | [optional] |
| **TimeIntervalData** | [**List&lt;AnomalyDetectionTimeIntervalData&gt;**](AnomalyDetectionTimeIntervalData) | The time interval data with forecasted bounds. Not populated when analysisCode indicates an issue with the analysis | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
