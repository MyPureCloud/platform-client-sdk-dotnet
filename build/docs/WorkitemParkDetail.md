# WorkitemParkDetail

## ININ.PureCloudApi.Model.WorkitemParkDetail


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DateUnpark** | **DateTime?** | The date and time the Workitem will be unparked. It is set only when the Workitem is Parked with Timer. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateParked** | **DateTime?** | The date and time the Workitem was parked. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **ParkedBy** | [**UserReference**](UserReference) | The user who parked the Workitem. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
