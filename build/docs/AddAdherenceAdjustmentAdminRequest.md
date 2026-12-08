# AddAdherenceAdjustmentAdminRequest

## ININ.PureCloudApi.Model.AddAdherenceAdjustmentAdminRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **ReasonCodeId** | **string** | The ID of the reason code for this adherence adjustment | |
| **StartDate** | **DateTime?** | The start timestamp of the adherence adjustment in ISO-8601 format | |
| **LengthMinutes** | **int?** | The length of the adherence adjustment in minutes | |
| **SubmitterNotes** | **string** | Notes provided by the submitter for this adherence adjustment | [optional] |
| **Status** | **string** | The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
