# LatestClusterScan

## ININ.PureCloudApi.Model.LatestClusterScan


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The unique ID of this scan | [optional] |
| **DateCompleted** | **DateTime?** | The date this scan completed. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Statistics** | [**ClusterScanStatistics**](ClusterScanStatistics) | Statistics collected about this scan | [optional] |
| **Settings** | [**ClusterScanGraphSettings**](ClusterScanGraphSettings) | The organization&#39;s current graph settings | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
