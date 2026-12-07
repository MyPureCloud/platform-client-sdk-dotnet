# DurationCondition

## ININ.PureCloudApi.Model.DurationCondition


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DurationTarget** | **string** | Whether durationRange holds a single duration to compare using durationOperator (DURATION), or a start/end range (DURATION_RANGE). | [optional] |
| **DurationOperator** | **string** | Comparison operator, one of &gt;, &lt;, &gt;&#x3D;, &lt;&#x3D;, &#x3D;&#x3D; or !&#x3D;. Required when durationTarget is DURATION, and must not be set when durationTarget is DURATION_RANGE. | [optional] |
| **DurationRange** | **string** | Duration in milliseconds. For DURATION this is a single value, for example 60000. For DURATION_RANGE this is a start and end separated by a slash, for example 60000/120000, where the start is inclusive, the end is inclusive and the start is less than the end. | [optional] |
| **DurationMode** | **string** | How the range was entered: Between, Over or Under. It describes the range for display and does not change which conversations match; durationTarget, durationOperator and durationRange decide that. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
