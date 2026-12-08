# OrgAuthSettings

## ININ.PureCloudApi.Model.OrgAuthSettings


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **MultifactorAuthenticationRequired** | **bool?** | Indicates whether multi-factor authentication is required. | [optional] |
| **DomainAllowlistEnabled** | **bool?** | Indicates whether the domain allowlist is enabled. | [optional] |
| **DomainAllowlist** | **List&lt;string&gt;** | The list of domains that will be allowed to embed Genesys Cloud applications. | [optional] |
| **IpAddressAllowlist** | **List&lt;string&gt;** | The list of IP addresses that will be allowed to authenticate with Genesys Cloud. | [optional] |
| **PasswordRequirements** | [**PasswordRequirements**](PasswordRequirements) | The password requirements for the organization. | [optional] |
| **InactivityTimeoutExclusions** | **List&lt;string&gt;** | The list of exempt apis from inactivity timeout. | [optional] |
| **UniversalLogout** | **bool?** | Indicates whether universal logout is enabled for the organization. | [optional] |
| **TokenStorageLocation** | **string** | The browser storage location used for authentication tokens. | [optional] |
| **SsoLoginFirst** | **bool?** | Indicates whether single sign-on is displayed before Genesys Cloud credentials on the login page. | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
