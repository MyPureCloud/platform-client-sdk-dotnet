# EffortScoreTopFlows

## ININ.PureCloudApi.Model.EffortScoreTopFlows


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Digital** | [**List&lt;EffortScoreFlow&gt;**](EffortScoreFlow) | Top digital flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel | [optional] |
| **Voice** | [**List&lt;EffortScoreFlow&gt;**](EffortScoreFlow) | Top voice flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel | [optional] |
| **DigitalBot** | [**List&lt;EffortScoreFlow&gt;**](EffortScoreFlow) | Top digital bot flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel | [optional] |
| **Meta** | [**EffortScoreTopFlowsMeta**](EffortScoreTopFlowsMeta) | Limits applied to this ranking. Not a panel - do not iterate it as one | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
