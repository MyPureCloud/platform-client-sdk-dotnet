# OpenContentAttachment

## ININ.PureCloudApi.Model.OpenContentAttachment


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | Provider specific ID for attachment. For example, middleware media UUID. | [optional] |
| **MediaType** | **string** | The type of attachment this instance represents. | |
| **Url** | **string** | URL of the attachment. | |
| **Mime** | **string** | Attachment mime type (https://www.iana.org/assignments/media-types/media-types.xhtml). | |
| **Text** | **string** | Text associated with attachment such as an image caption. | [optional] |
| **Sha256** | **string** | Secure hash of the attachment content. | [optional] |
| **Filename** | **string** | Suggested file name for attachment. | [optional] |
| **Thumbnail** | [**OpenContentThumbnail**](OpenContentThumbnail) | Thumbnail image for the attachment content. Not always available. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
