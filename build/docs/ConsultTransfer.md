# ConsultTransfer

## ININ.PureCloudApi.Model.ConsultTransfer


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **SpeakTo** | **string** | Determines to whom the initiating participant is requesting to speak. Defaults to DESTINATION | |
| **ConsultingUserId** | **string** | The user ID of the person who wants to talk before completing the transfer. Could be the same of the context user ID | [optional] |
| **AgentIndicatedAddress** | **string** | The agent indicated address of the transfer initiator. May override the address depending on trunk address priority. | [optional] |
| **Destination** | [**Destination**](Destination) | Destination. Specify one and only one parameter from the list below. | |



_PureCloudPlatform.Client.V2 278.0.0_
