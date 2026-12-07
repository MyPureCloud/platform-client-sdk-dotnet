# OperationalEvent

## ININ.PureCloudApi.Model.OperationalEvent


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **EventDefinition** | [**AddressableEntityRef**](AddressableEntityRef) | The event that occurred. | [optional] |
| **EntityId** | **string** | The unique identifier for the entity | [optional] |
| **EntityToken** | **string** | A token representing the entity | [optional] |
| **EntityName** | **string** | The name for the entity | [optional] |
| **PreviousValue** | **string** | The value prior to the event | [optional] |
| **CurrentValue** | **string** | The changed value following the event | [optional] |
| **ErrorCode** | **string** | The error code of the entity in the providing service associated to the event | [optional] |
| **ParentEntityId** | **string** | The unique identifier for the parent of the entity | [optional] |
| **Conversation** | [**AddressableEntityRef**](AddressableEntityRef) | The link to a conversation | [optional] |
| **DateCreated** | **DateTime?** | The date when the event created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | The date and time the entity affected by the event was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **EntityModifiedBy** | **string** | The unique identifier of the user who last modified the entity affected by the event. | [optional] |
| **EntityVersion** | **string** | The version of the entity in the providing service | [optional] |
| **PhoneNumber** | **string** | The phone number associated with the event | [optional] |
| **ExternalContactId** | **string** | The external contact ID associated with the event | [optional] |
| **ReferenceId** | **string** | The identifier of an external record that provides additional information or context related to the event | [optional] |
| **ReferenceType** | **string** | The type of external record that referenceId refers to | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
