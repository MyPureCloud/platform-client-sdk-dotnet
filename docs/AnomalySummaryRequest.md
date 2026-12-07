# AnomalySummaryRequest

## ININ.PureCloudApi.Model.AnomalySummaryRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Interval** | **string** | Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss | |
| **Filters** | [**AnomalyQueryFilters**](AnomalyQueryFilters) | Expresses boolean logical predicates as well as dimensional filters | [optional] |
| **Settings** | [**AnomalySummarySettings**](AnomalySummarySettings) | The summary settings which include the granularity for time window grouping | |



_PureCloudPlatform.Client.V2 278.0.0_
