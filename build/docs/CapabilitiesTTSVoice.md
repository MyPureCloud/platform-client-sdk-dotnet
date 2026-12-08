# CapabilitiesTTSVoice

## ININ.PureCloudApi.Model.CapabilitiesTTSVoice


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **DisplayName** | **string** | The display name of the TTS voice | [optional] |
| **Gender** | **string** | The gender of the TTS voice | [optional] |
| **Language** | **string** | The language supported by the TTS voice, as a lowercase language-region tag, e.g. en-us | [optional] |
| **Name** | **string** | The name of the TTS voice | [optional] |
| **Provider** | **string** | The provider of the TTS voice. Values are defined by the upstream Speech Integration Service and driven by third-party vendor integrations, so new values may appear without a corresponding API change; treat as an opaque string | [optional] |
| **SupportedModels** | **List&lt;string&gt;** | The models supported by the TTS voice. Model identifiers are vendor-specific and are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as opaque strings | [optional] |
| **VoiceType** | **string** | The type of the TTS voice. Values are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as an opaque string | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
