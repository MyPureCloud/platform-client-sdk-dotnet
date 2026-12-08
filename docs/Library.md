# Library

## ININ.PureCloudApi.Model.Library


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** | The library name. | |
| **Version** | **int?** | Current version for this resource. | [optional] |
| **CreatedBy** | [**User**](User) | User that created the library. | [optional] |
| **DateCreated** | **DateTime?** | The date and time the response was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **ResponseType** | **string** | This value is deprecated. Responses representing message templates may be added to any library. | [optional] |
| **Division** | [**WritableDivision**](WritableDivision) | The division to which this entity belongs. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
