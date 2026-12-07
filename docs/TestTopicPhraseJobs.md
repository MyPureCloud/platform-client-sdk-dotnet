# TestTopicPhraseJobs

## ININ.PureCloudApi.Model.TestTopicPhraseJobs


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **State** | **string** |  | [optional] |
| **CreatedBy** | [**AddressableEntityRef**](AddressableEntityRef) |  | [optional] |
| **DateCreated** | **DateTime?** | Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **ProcessedTranscriptsCount** | **int?** | Total count of transcripts processed. 0 until the job is completed | [optional] |
| **MatchedTranscriptsCount** | **int?** | Count of transcripts that matched the phrase. 0 until the job is completed | [optional] |
| **Action** | **string** |  | [optional] |
| **EntityType** | **string** |  | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
