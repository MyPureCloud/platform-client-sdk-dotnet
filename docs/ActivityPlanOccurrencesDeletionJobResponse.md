# ActivityPlanOccurrencesDeletionJobResponse

## ININ.PureCloudApi.Model.ActivityPlanOccurrencesDeletionJobResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | |
| **Status** | **string** | The status of the job | |
| **Exceptions** | [**List&lt;ActivityPlanJobException&gt;**](ActivityPlanJobException) | The list of exceptions that occurred while running this activity plan job. These are exceptions that affect individual occurrences but didn&#39;t prevent the job from completing | |
| **Error** | [**ErrorBody**](ErrorBody) | Error details if status &#x3D;&#x3D; &#39;Error&#39;. These are errors that caused the job to fail to complete | [optional] |
| **ActivityPlan** | [**ActivityPlanStructureWithOccurrencesReference**](ActivityPlanStructureWithOccurrencesReference) | The activity plan associated with this job | |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
