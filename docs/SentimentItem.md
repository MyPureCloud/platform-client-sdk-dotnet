# SentimentItem

## ININ.PureCloudApi.Model.SentimentItem


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **TranscriptId** | **string** | The ID of the transcript the phrase belongs to | [optional] |
| **Duration** | [**SentimentItemDuration**](SentimentItemDuration) | The duration of the phrase | [optional] |
| **Score** | **double?** | The sentiment score of the phrase | [optional] |
| **Phrase** | **string** | The phrase text | [optional] |
| **StartTimeMs** | **long?** | The start time of the phrase in milliseconds | [optional] |
| **Offset** | [**SentimentItemOffset**](SentimentItemOffset) | The offset of the phrase within the transcript | [optional] |
| **Type** | **string** | The part of the email the phrase belongs to. Only set for email interactions, null otherwise | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
