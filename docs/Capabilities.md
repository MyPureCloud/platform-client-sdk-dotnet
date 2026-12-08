# Capabilities

## ININ.PureCloudApi.Model.Capabilities


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Actions** | [**Dictionary&lt;string, CapabilitiesAction&gt;**](CapabilitiesAction) | Architect flow actions, mapped by action ID | [optional] |
| **DataTypes** | [**Dictionary&lt;string, CapabilitiesDataType&gt;**](CapabilitiesDataType) | Architect flow data types, mapped by data type ID | [optional] |
| **DependencyTypes** | [**Dictionary&lt;string, CapabilitiesDependencyType&gt;**](CapabilitiesDependencyType) | Architect dependency types, mapped by dependency type ID | [optional] |
| **Expansions** | **Dictionary&lt;string, Dictionary&lt;string, List&lt;string&gt;&gt;&gt;** | Expansion metadata. e.g. flowType all to a list of all of the flow types | [optional] |
| **Features** | [**Dictionary&lt;string, CapabilitiesAvailability&gt;**](CapabilitiesAvailability) | Architect features status, mapped by feature ID | [optional] |
| **FeatureSupport** | [**CapabilitiesFeatureSupport**](CapabilitiesFeatureSupport) | Architect features metadata | [optional] |
| **FlowTypes** | [**Dictionary&lt;string, CapabilitiesFlowType&gt;**](CapabilitiesFlowType) | Architect flow types, mapped by flow type ID | [optional] |
| **Functions** | [**Dictionary&lt;string, CapabilitiesFunction&gt;**](CapabilitiesFunction) | Architect functions, mapped by function ID | [optional] |
| **Languages** | [**Dictionary&lt;string, CapabilitiesLanguage&gt;**](CapabilitiesLanguage) | Architect languages, mapped by language ID | [optional] |
| **Organization** | [**CapabilitiesOrganization**](CapabilitiesOrganization) | Information about the organization. e.g. list of available products | [optional] |
| **ETag** | **string** |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
