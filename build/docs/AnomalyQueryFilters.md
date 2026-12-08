# AnomalyQueryFilters

## ININ.PureCloudApi.Model.AnomalyQueryFilters


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Operator** | **string** | Boolean operation to apply to the provided predicates and clauses | |
| **Clauses** | [**List&lt;AnomalyQueryClause&gt;**](AnomalyQueryClause) | Boolean &#39;And/Or&#39; logic with up to two levels of nesting. At least one of clauses or predicates is required | [optional] |
| **Predicates** | [**List&lt;AnomalyQueryPredicate&gt;**](AnomalyQueryPredicate) | Predicates to include data in the resulting query. At least one of clauses or predicates is required | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
