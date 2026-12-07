# AgenticVirtualAgentPythonInputValidation

## ININ.PureCloudApi.Model.AgenticVirtualAgentPythonInputValidation

AgenticVirtualAgentPythonInputValidation is a child class of [AgenticVirtualAgentInputValidation](AgenticVirtualAgentInputValidation).

## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | Always "Python" for this class. Validation type discriminator. | |
| **If** | **string** | Python condition that must evaluate to true before invoking the tool. | |
| **Else** | **string** | Instruction for the virtual agent when the validation condition is not met. | |



_PureCloudPlatform.Client.V2 278.0.0_
