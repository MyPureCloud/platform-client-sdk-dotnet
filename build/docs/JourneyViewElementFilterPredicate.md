# JourneyViewElementFilterPredicate

## ININ.PureCloudApi.Model.JourneyViewElementFilterPredicate


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Dimension** | **string** | the element&#39;s attribute being filtered on | |
| **Values** | **List&lt;string&gt;** | the values of the attribute to filter on | |
| **Operator** | **string** | Optional operator, default is Matches. Valid values: Matches, NotMatches | [optional] |
| **ArrayOperator** | **string** | Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly | [optional] |
| **NoValue** | **bool?** | set this to true if no specific value to be considered | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
