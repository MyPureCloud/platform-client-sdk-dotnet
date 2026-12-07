# AnomalySummaryResponse

## ININ.PureCloudApi.Model.AnomalySummaryResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Interval** | **string** | Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss | |
| **TimeZone** | **string** | The time zone identifier for the organization, in IANA format | |
| **Summaries** | [**List&lt;AnomalySummary&gt;**](AnomalySummary) | The summarized anomaly count for each time window | |



_PureCloudPlatform.Client.V2 278.0.0_
