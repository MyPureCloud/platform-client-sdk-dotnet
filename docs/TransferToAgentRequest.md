# TransferToAgentRequest

## ININ.PureCloudApi.Model.TransferToAgentRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **TransferType** | **string** | The type of transfer to perform. Attended, where the initiating agent maintains ownership of the conversation until the intended recipient accepts the transfer, or Unattended, where the initiating agent immediately disconnects. Default is Unattended. | [optional] |
| **KeepInternalMessageAlive** | **bool?** | If true, the digital internal message will NOT be terminated. | [optional] |
| **AgentIndicatedAddress** | **string** | The agent indicated address of the transfer initiator. May override the address depending on trunk address priority. Only available for call conversations. | [optional] |
| **UserId** | **string** | The id of the internal user. | [optional] |
| **UserName** | **string** | The userName (like user’s email) of the internal user. | [optional] |
| **UserDisplayName** | **string** | The name of the internal user. | [optional] |
| **Voicemail** | **bool?** | If true, transfer to the voicemail inbox of the participant that is being replaced. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
