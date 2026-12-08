# MeteredAssignmentByAgent

## ININ.PureCloudApi.Model.MeteredAssignmentByAgent


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **EvaluationContextId** | **string** |  | [optional] |
| **Evaluators** | [**List&lt;User&gt;**](User) |  | [optional] |
| **MaxNumberEvaluations** | **int?** |  | [optional] |
| **EvaluationForm** | [**EvaluationForm**](EvaluationForm) |  | [optional] |
| **TimeInterval** | [**TimeInterval**](TimeInterval) |  | [optional] |
| **TimeZone** | **string** |  | [optional] |
| **Percentage** | **float?** | Percentage of eligible conversations to sample for evaluation, from 0.00 to 100.00. If 0.00 or not set, percentage sampling is not used and maxNumberEvaluations applies. | [optional] |
| **Minimum** | **int?** | Minimum number of evaluations to create when percentage sampling is used. | [optional] |
| **AgentConnectedTimeCriteria** | [**DurationCondition**](DurationCondition) | Only create evaluations for conversations where the agent&#39;s connected time satisfies this duration condition. Connected time runs from when the agent connected until the conversation ended, excluding alerting, dialing and wrap-up. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
