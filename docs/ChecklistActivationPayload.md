# ChecklistActivationPayload

## ININ.PureCloudApi.Model.ChecklistActivationPayload


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **ActivationTriggerType** | **string** | Trigger type that activated this checklist. | |
| **IntentId** | **string** | The intent ID if checklist was triggered by an intent. | [optional] |
| **IntentName** | **string** | The intent name if checklist was triggered by an intent. | [optional] |
| **Language** | **string** | Language associated with the checklist. | |
| **AgentId** | **string** | Agent ID. | [optional] |
| **ParticipantId** | **string** | Participant ID. | [optional] |
| **QueueId** | **string** | Queue ID. | [optional] |
| **AssistantId** | **string** | Assistant ID. | [optional] |
| **MediaType** | **string** | Media type. | [optional] |
| **Direction** | **string** | Direction of the conversation. | [optional] |
| **Preview** | **bool?** | Whether this checklist session is a preview. Preview sessions use shorter TTL and do not publish runtime events. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
