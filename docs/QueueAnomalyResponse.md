# QueueAnomalyResponse

## ININ.PureCloudApi.Model.QueueAnomalyResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The ID of the queue anomaly | |
| **Queue** | [**QueueReference**](QueueReference) | The queue for which the anomaly was detected | |
| **MediaType** | **string** | The media type associated with the detected anomaly | |
| **Division** | [**DivisionReference**](DivisionReference) | The division in which the anomaly was detected | |
| **FalsePositive** | **bool?** | Indicates whether the anomaly has been flagged as a false positive | |
| **Metric** | **string** | The name of the metric for which the anomaly was detected | |
| **DateAnomalyDetected** | **DateTime?** | The date and time at which the anomaly was detected, in ISO-8601 format | |
| **DateIntervalStart** | **DateTime?** | The beginning of the measured time period during which the anomaly was detected, in ISO-8601 format | |
| **DateIntervalEnd** | **DateTime?** | The end of the measured time period during which the anomaly was detected, in ISO-8601 format | |
| **ConsensusAnalyses** | [**List&lt;AnomalyConsensusAnalysis&gt;**](AnomalyConsensusAnalysis) | The consensus methods used for analysis and their metadata | |
| **AnomalyScorePercent** | **double?** | Percentage value (0-100) representing confidence that the detected value is anomalous | |
| **DetectedValue** | **double?** | The historical value that was analyzed | |
| **LowerBound** | **double?** | The lower bound of the normal range | |
| **UpperBound** | **double?** | The upper bound of the normal range | |
| **ExpectedValue** | **double?** | The expected value based on historical data | |
| **Deviation** | **double?** | Percentage deviation from the expected value | [optional] |
| **DateExpires** | **DateTime?** | The date and time when this anomaly expires, in ISO-8601 format | |
| **DateModified** | **DateTime?** | The date and time at which this anomaly was last modified, in ISO-8601 format | |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
