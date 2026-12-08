# ShiftTradeInitiatingSideResponseItem

## ININ.PureCloudApi.Model.ShiftTradeInitiatingSideResponseItem


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **User** | [**UserReference**](UserReference) | The user who initiated this trade | |
| **ManagementUnit** | [**ManagementUnitReference**](ManagementUnitReference) | The management unit of the user who initiated this trade | |
| **Schedule** | [**ScheduleReferenceWithBusinessUnit**](ScheduleReferenceWithBusinessUnit) | Associated schedule information for the initiating user | |
| **Shift** | [**ShiftTradeShiftResponseItem**](ShiftTradeShiftResponseItem) | The shift offered for trade by the initiating user | |
| **ReviewNote** | **string** | Optional note from the initiating user for shift trade review | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
