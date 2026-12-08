# EvaluateTimeOffResponse

## ININ.PureCloudApi.Model.EvaluateTimeOffResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Status** | **string** | The status of the evaluate time-off job | |
| **Error** | [**ErrorBody**](ErrorBody) | Error information. Set only when status is Error | [optional] |
| **Result** | [**TimeOffRequestBulkEvaluateResult**](TimeOffRequestBulkEvaluateResult) | The result of the job operation, containing details and statuses for time‑off requests linked to this job | |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
