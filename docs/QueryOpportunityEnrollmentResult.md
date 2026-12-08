# QueryOpportunityEnrollmentResult

## ININ.PureCloudApi.Model.QueryOpportunityEnrollmentResult


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **OpportunityId** | **string** | The ID of the opportunity | |
| **Agent** | [**UserReference**](UserReference) | A reference to the agent who created the enrollment | |
| **Status** | **string** | The current status of the enrollment | |
| **Schedule** | [**BuScheduleReference**](BuScheduleReference) | The schedule on which the enrollment was added when this enrollment was approved | [optional] |
| **SystemMessageCode** | **string** | The system-generated message code about enrollment processing results or failures | [optional] |
| **ShiftActivityRuleEvaluation** | [**OpportunityShiftActivityRuleEvaluation**](OpportunityShiftActivityRuleEvaluation) | The evaluation of the shift activity rule for the enrollment. Absent when the evaluation did not run or the business unit mode is off | [optional] |
| **ScheduleChangeConstraintEvaluation** | [**OpportunityScheduleChangeConstraintEvaluation**](OpportunityScheduleChangeConstraintEvaluation) | The evaluation of the schedule change constraint for the enrollment. Absent when the evaluation did not run or the business unit mode is off | [optional] |
| **ReviewNote** | **string** | Supervisor&#39;s note explaining the agent&#39;s enrollment status change | [optional] |
| **DenialCode** | **string** | The denial code | [optional] |
| **Metadata** | [**QueryOpportunityEnrollmentMetadata**](QueryOpportunityEnrollmentMetadata) | The metadata for the enrollment | |



_PureCloudPlatform.Client.V2 278.1.0_
