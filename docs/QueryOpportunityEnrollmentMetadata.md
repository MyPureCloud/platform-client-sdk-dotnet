# QueryOpportunityEnrollmentMetadata

## ININ.PureCloudApi.Model.QueryOpportunityEnrollmentMetadata


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **ModifiedBy** | [**UserReference**](UserReference) | The user who last modified the associated entity. The id may be &#39;System&#39; if it was an automated process | [optional] |
| **DateModified** | **DateTime?** | The date the associated entity was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **CreatedBy** | [**UserReference**](UserReference) | The user who created the associated entity, if available. The id may be &#39;System&#39; if it was an automated process | [optional] |
| **DateCreated** | **DateTime?** | The date the associated entity was created, if available. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Version** | **int?** | The version of the associated entity.  Used to prevent conflicts on concurrent edits | |
| **ReviewedBy** | [**UserReference**](UserReference) | The user who reviewed the enrollment | [optional] |
| **DateReviewed** | **DateTime?** | The date the enrollment was reviewed. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
