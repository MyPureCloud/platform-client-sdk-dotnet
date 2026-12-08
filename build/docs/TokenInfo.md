# TokenInfo

## ININ.PureCloudApi.Model.TokenInfo


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Organization** | [**NamedEntity**](NamedEntity) | The current organization | [optional] |
| **HomeOrganization** | [**NamedEntity**](NamedEntity) | The token&#39;s home organization | [optional] |
| **AuthorizedScope** | **List&lt;string&gt;** | The list of scopes authorized for the OAuth client | [optional] |
| **ClonedUser** | [**TokenInfoClonedUser**](TokenInfoClonedUser) | Only present when a user is a clone of trustee user in the trustor org. | [optional] |
| **DateTokenIdles** | **DateTime?** | Date/Time when token is due to expire. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z | [optional] |
| **Amr** | **List&lt;string&gt;** | The Authentication Methods References (amr, RFC 8176) that produced this token. Typical values are \&quot;pwd\&quot; for a native password login, \&quot;fed\&quot; for a federated SSO sign-in, and \&quot;mfa\&quot; when a second factor was completed. Empty for tokens that were not issued through user authentication (e.g. the client credentials grant). | [optional] |
| **OAuthClient** | [**OrgOAuthClient**](OrgOAuthClient) |  | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
