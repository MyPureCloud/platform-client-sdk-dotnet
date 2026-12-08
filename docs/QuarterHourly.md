# QuarterHourly

## ININ.PureCloudApi.Model.QuarterHourly


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DownloadUrls** | **List&lt;string&gt;** | List of download URLs to fetch the result of quarter hour time series. This field is populated only if session state is Complete. The downloaded data contains Newline Delimited JSON (NDJSON): one JSON object per line | [optional] |
| **DownloadResult** | [**List&lt;ContinuousForecastTimeSeries&gt;**](ContinuousForecastTimeSeries) | Result will always come via downloadUrls; however the schema is included for documentation | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
