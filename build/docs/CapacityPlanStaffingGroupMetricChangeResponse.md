# CapacityPlanStaffingGroupMetricChangeResponse

## ININ.PureCloudApi.Model.CapacityPlanStaffingGroupMetricChangeResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **NumberOfWeeks** | **int?** | The number of weeks to which the metric change applies | |
| **WeekStartNumber** | **int?** | The start number of the week (starting from 1) to which the metric change applies, related to numberOfWeeks | |
| **Value** | **double?** | The value of the metric | |
| **Metric** | **string** | The metric which is going to be modified for the selected staffing groups | |
| **Notes** | **string** | Notes about the staffing groups metric changes | [optional] |
| **TransfersFullTimeEquivalent** | [**TransfersFullTimeEquivalent**](TransfersFullTimeEquivalent) | Full time equivalent transfer from one staffing group to another | [optional] |
| **StaffingGroups** | [**List&lt;StaffingGroupReference&gt;**](StaffingGroupReference) | The staffing groups affected by the metric change | |
| **CreatedBy** | [**UserReference**](UserReference) | The user who created the metric change | |
| **CreatedDate** | **DateTime?** | The date the entity was created, in ISO-8601 format | |
| **Version** | **int?** | The version of the capacity plan | |



_PureCloudPlatform.Client.V2 278.0.0_
