# EmailMessage

## ININ.PureCloudApi.Model.EmailMessage


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** |  | [optional] |
| **To** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The recipients of the email message. | |
| **Cc** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The recipients that were copied on the email message. | [optional] |
| **Bcc** | [**List&lt;EmailAddress&gt;**](EmailAddress) | The recipients that were blind copied on the email message. | [optional] |
| **From** | [**EmailAddress**](EmailAddress) | The sender of the email message. | |
| **ReplyTo** | [**EmailAddress**](EmailAddress) | The receiver of the reply email message. | [optional] |
| **Subject** | **string** | The subject of the email message. | [optional] |
| **Attachments** | [**List&lt;Attachment&gt;**](Attachment) | The attachments of the email message. | [optional] |
| **TextBody** | **string** | The text body of the email message. | |
| **HtmlBody** | **string** | The html body of the email message. | [optional] |
| **Time** | **DateTime?** | The time when the message was received or sent. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **HistoryIncluded** | **bool?** | Indicates whether the history of previous emails of the conversation is included within the email bodies of this message. | [optional] |
| **State** | **string** | The state of the current draft. | [optional] |
| **DraftType** | **string** | The type of draft that need to be treated. | [optional] |
| **EmailSizeBytes** | **int?** | Indicates an estimation of the size of the current email as a whole, in its final, ready to be sent form. | [optional] |
| **MaxEmailSizeBytes** | **int?** | Indicates the maximum allowed size for an email to be send via SMTP server, based on the email domain configuration | [optional] |
| **OverrideHeaders** | [**List&lt;HeaderEntry&gt;**](HeaderEntry) | Custom headers to set on the outbound email. | [optional] |
| **RecipientWarnings** | [**List&lt;RecipientWarning&gt;**](RecipientWarning) | The recipients that failed validation. Advisory only; recipient policy is enforced at send time. | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
