# EffortScoreResponse

## ININ.PureCloudApi.Model.EffortScoreResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **EffortScore** | **int?** | Average effort score for the filtered window | [optional] |
| **Change** | [**EffortScoreChange**](EffortScoreChange) | Comparison of the current effort score against the prior window | [optional] |
| **ConversationCount** | **int?** | Conversation count after filters are applied | [optional] |
| **CustomerCount** | **int?** | Distinct customer count after filters are applied | [optional] |
| **CustomerBandRatio** | **double?** | Percentage (0-100) of customers in the filtered band relative to all customers for the time range | [optional] |
| **Bands** | [**EffortScoreBands**](EffortScoreBands) | Effort score band cutoffs for the org | [optional] |
| **Trends** | [**EffortScoreTrends**](EffortScoreTrends) | Per-day effort score trends for the filtered window | [optional] |
| **Contributors** | [**EffortScoreContributors**](EffortScoreContributors) | Effort driver contribution percentages that sum to 100 | [optional] |
| **DateWindowStart** | **String** | Inclusive start date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd | [optional] |
| **DateWindowEnd** | **String** | Inclusive end date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd | [optional] |
| **TopFlowsByConversation** | [**EffortScoreTopFlows**](EffortScoreTopFlows) | Top flows for the filtered window ranked by distinct conversations | [optional] |
| **TopFlowsByCustomer** | [**EffortScoreTopFlows**](EffortScoreTopFlows) | Top flows for the filtered window ranked by distinct customers | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
