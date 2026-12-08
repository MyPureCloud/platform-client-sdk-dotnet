# BuCreateTimeOffLimitRequest

## ININ.PureCloudApi.Model.BuCreateTimeOffLimitRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **StaffingGroupId** | **string** | The ID of the staffing group to which this time-off limit is associated. It can be either management unit or business unit level staffing group. One of managementUnitId or staffingGroupId must be set. This must not be set if managementUnitId has value | [optional] |
| **ManagementUnitId** | **string** | The ID of the management unit to which this time-off limit is associated. One of managementUnitId or staffingGroupId must be set. This must not be set if staffingGroupId has value | [optional] |
| **Granularity** | **string** | Granularity choice for time off limit | [optional] |
| **FullDayTimeOffStartTime** | **string** | The start time of full day time off requests associated with this limit interval in HH:mm format.Setting this value is allowed only for time-off limit with fifteen minutes granularity | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
