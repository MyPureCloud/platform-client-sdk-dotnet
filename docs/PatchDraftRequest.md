# PatchDraftRequest

## ININ.PureCloudApi.Model.PatchDraftRequest


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Subject** | **string** | The subject of the email draft. Replaces the existing subject. | [optional] |
| **To** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The To recipients of the email draft. Replaces the entire To list. | [optional] |
| **Cc** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The CC recipients of the email draft. Replaces the entire CC list. | [optional] |
| **Bcc** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The BCC recipients of the email draft. Replaces the entire BCC list. | [optional] |
| **OverrideHeaders** | [**List&lt;HeaderEntry&gt;**](HeaderEntry) | Custom headers to set on the outbound email. Replaces the entire override headers list. Header keys are case-sensitive: keys differing only in case (e.g. MSIP and msip) are kept as distinct headers, while exact duplicate keys result in a 400 Bad Request. | [optional] |
| **HistoryIncluded** | **bool?** | Whether to include message history in the draft. Once set to true, cannot be reverted to false. | [optional] |
| **Translation** | [**HistoryHeadersTranslation**](HistoryHeadersTranslation) | A set of definitions to translate email attributes and correctly display date and time, for a given language. Used when historyIncluded is set to true. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
