# OutboundDomain

## ININ.PureCloudApi.Model.OutboundDomain


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | Unique Id of the domain such as: example.com | |
| **Name** | **string** |  | [optional] |
| **CnameVerificationResult** | [**VerificationResult**](VerificationResult) | CNAME registration Status | [optional] |
| **DkimVerificationResult** | [**VerificationResult**](VerificationResult) | DKIM registration Status | [optional] |
| **SenderType** | **string** | Sender Type | [optional] |
| **EmailSetting** | [**EmailSetting**](EmailSetting) | The email settings associated with this domain. | [optional] |
| **DmarcVerificationResult** | [**DmarcResult**](DmarcResult) | The DMARC verification status for this domain. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
