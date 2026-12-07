# CampaignDiagnosticCurrentState

## ININ.PureCloudApi.Model.CampaignDiagnosticCurrentState


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Campaign** | [**AddressableEntityRef**](AddressableEntityRef) | The campaign for which this is the current diagnostic state | [optional] |
| **Date** | **DateTime?** | The timestamp when this state was captured. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Division** | [**AddressableEntityRef**](AddressableEntityRef) | The division this campaign belongs to | [optional] |
| **CampaignStatus** | **string** | The current status of the campaign | [optional] |
| **DialingMode** | **string** | The dialing mode of the campaign | [optional] |
| **AlwaysRunning** | **bool?** | Whether this campaign is set to always run | [optional] |
| **ConfiguredAbandonRate** | **double?** | The configured abandon rate for this campaign | [optional] |
| **InSchedule** | **bool?** | Whether the campaign is executed by Schedule | [optional] |
| **InSequence** | **bool?** | Whether the campaign is part of a sequence | [optional] |
| **WaitingForAgents** | **bool?** | Whether the campaign is waiting for agents | [optional] |
| **WaitingForContacts** | **bool?** | Whether the campaign is waiting for contacts | [optional] |
| **WaitingForLines** | **bool?** | Whether the campaign is waiting for lines | [optional] |
| **WarnThresholdCPS** | **bool?** | Whether the campaign is at the warning threshold for calls per second | [optional] |
| **WarnMaxCallsPerAgentAlarm** | **bool?** | Whether the campaign triggered the max calls per agent alarm | [optional] |
| **ConfiguredCallsPerAgent** | **double?** | The configured calls per agent for this campaign | [optional] |
| **SharedList** | **bool?** | Whether the contact list is shared across campaigns | [optional] |
| **OperationalAlert** | **bool?** | Operational alert for this campaign is ON | [optional] |
| **ConfigurationAlert** | **bool?** | Configuration alert for this campaign is ON | [optional] |
| **RelativeWeight** | **int?** | Relative weight of this campaign in dynamic line balancing | [optional] |
| **OutboundLineCount** | **int?** | The number of outbound lines to be concurrently dialed | [optional] |
| **ValidationReport** | [**CampaignDiagnosticValidationReport**](CampaignDiagnosticValidationReport) | Structured validation results categorized into informational messages, operational alerts, and configuration alerts | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
