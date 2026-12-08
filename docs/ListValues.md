# ListValues

## ININ.PureCloudApi.Model.ListValues

ListValues is the parent class of [DynamicListValues](DynamicListValues), [StaticListValues](StaticListValues), and [ListValuesOutdatedSdkVersion](ListValuesOutdatedSdkVersion).

[ListValuesOutdatedSdkVersion](ListValuesOutdatedSdkVersion) is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the ListValues class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Validation type discriminator. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
