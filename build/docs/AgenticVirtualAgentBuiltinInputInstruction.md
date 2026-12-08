# AgenticVirtualAgentBuiltinInputInstruction

## ININ.PureCloudApi.Model.AgenticVirtualAgentBuiltinInputInstruction


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Type** | **string** | The kind of built-in instruction. A tool can have at most one built-in instruction of each type. | |
| **Index** | **int?** | Position of this instruction in the tool&#39;s merged input instruction list. Must be unique per tool and less than the combined count of inputInstructions and builtinInputInstructions. | |
| **Override** | **string** | Author-provided instruction text that replaces the default. Omit or set to null to use the default. Maximum 4000 characters. | [optional] |
| **Default** | **string** | The default instruction text. Used when no override is set. Maximum 4000 characters. | |



_PureCloudPlatform.Client.V2 278.1.0_
