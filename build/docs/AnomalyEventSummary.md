# AnomalyEventSummary

## ININ.PureCloudApi.Model.AnomalyEventSummary


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **MetricName** | **string** | The metric that was being monitored by the rule that triggered the alert. | |
| **QueueName** | **string** | The queue that was being monitored by the rule that triggered the alert. | |
| **MediaType** | **string** | The media type that was being monitored by the rule that triggred the alert. | |
| **ExpectedValue** | **double?** | The expected value of the metric. | |
| **ActualValue** | **double?** | The reported value of the metric at the time the alert was triggred. | |
| **AnomalyScore** | **double?** | The reported score at the time the alert was triggered. | |
| **MetricValueType** | **string** | The value type of the metric monitored in the event. | |



_PureCloudPlatform.Client.V2 278.1.0_
