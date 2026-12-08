# AttemptLimits

## ININ.PureCloudApi.Model.AttemptLimits


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** |  | [optional] |
| **DateCreated** | **DateTime?** | Creation time of the entity. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **DateModified** | **DateTime?** | Last modified time of the entity. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Version** | **int?** | Required for updates, must match the version number of the most recent update | [optional] |
| **MaxAttemptsPerContact** | **int?** | The maximum number of times a contact can be called within the resetPeriod. Required if maxAttemptsPerNumber is not defined. | [optional] |
| **MaxAttemptsPerNumber** | **int?** | The maximum number of times a phone number can be called within the resetPeriod. Required if maxAttemptsPerContact is not defined. | [optional] |
| **TimeZoneId** | **string** | If the resetPeriod is TODAY, this specifies the timezone in which TODAY occurs. Required if the resetPeriod is TODAY. Time zones are represented as a string of the zone name as found in the IANA time zone database. For example: UTC, Etc/UTC, or Europe/London | [optional] |
| **ResetPeriod** | **string** | After how long the number of attempts will be set back to 0. Defaults to NEVER. | [optional] |
| **RecallEntries** | [**Dictionary&lt;string, RecallEntry&gt;**](RecallEntry) | Configuration for recall attempts. | [optional] |
| **PhoneTypeRecallEntries** | **Dictionary&lt;string, Dictionary&lt;string, RecallEntry&gt;&gt;** | Configuration for recall attempts per phone type | [optional] |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
