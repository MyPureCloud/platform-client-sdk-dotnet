# Variable

## ININ.PureCloudApi.Model.Variable


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Name** | **string** | The name of the variable. | |
| **Type** | **string** | The data type of the variable. | |
| **Scope** | **string** | The scope that determines the variable&#39;s usage context within Guides runtime. | |
| **Description** | **string** | The description of the variable used by Guides runtime for input/output handling. | [optional] |
| **Validation** | **Object** | The validation configuration for the variable. Optional - if not present, no validation is applied. | [optional] |
| **ListValues** | [**ListValues**](ListValues) | The values configuration for List variables. Only applicable when type is &#39;List&#39;. ListValues is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: DynamicListValues (type: Dynamic), StaticListValues (type: Static) or ListValuesOutdatedSdkVersion (type: unknown values). ListValuesOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK). | [optional] |
| **ListVariables** | [**List&lt;Variable&gt;**](Variable) | The variables that the list result will be stored in. Only applicable when type is &#39;List&#39;. | [optional] |
| **CustomConversationAttributes** | [**List&lt;ConversationAttribute&gt;**](ConversationAttribute) | The Conversation Custom Attributes (CCA) for this variable. When present, the variable value is bound to the specified conversation attributes. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
