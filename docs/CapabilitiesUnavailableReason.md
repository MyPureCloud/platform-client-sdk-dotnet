# CapabilitiesUnavailableReason

## ININ.PureCloudApi.Model.CapabilitiesUnavailableReason


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **CustomCondition** | **string** |  | [optional] |
| **Enabled** | **bool?** |  | [optional] |
| **ExceptionEncountered** | **bool?** |  | [optional] |
| **Feature** | **string** | The capability isn&#39;t available because a feature is not available | [optional] |
| **FeaturesAllOf** | **List&lt;string&gt;** | The capability isn&#39;t available because all of a given set of features are not available | [optional] |
| **FeaturesOneOf** | **List&lt;string&gt;** | The capability isn&#39;t available because a feature isn&#39;t available | [optional] |
| **ProductsAllOf** | **List&lt;string&gt;** | The capability isn&#39;t available because all of a given set of products are not available | [optional] |
| **ProductsOneOf** | **List&lt;string&gt;** | The capability isn&#39;t available because a product is not available | [optional] |
| **UnavailableFeature** | **string** |  | [optional] |
| **UnavailableProduct** | **string** |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
