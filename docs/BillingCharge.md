# BillingCharge

## ININ.PureCloudApi.Model.BillingCharge


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | [optional] |
| **Name** | **string** | The name of the object. | [optional] |
| **Product** | [**BillingProduct**](BillingProduct) | Represents the details of a product. | [optional] |
| **Organizations** | [**List&lt;NamedEntity&gt;**](NamedEntity) | Organizations associated with this charge. | [optional] |
| **PrepaidQuantity** | **double?** | The quantity of usage that is prepaid. | [optional] |
| **FreeAllocationQuantity** | **double?** | The quantity of usage included at no charge for the billing period, allocated per organization regardless of license count, in the product&#39;s unit of measure. | [optional] |
| **FairUseAllocationQuantity** | **double?** | The quantity of usage included for the billing period under the fair use policy, calculated from the licenses and add-ons consumed, in the product&#39;s unit of measure. The allocation is based on the greater of the prepaid (committed) license quantity or the actual license consumption for the period. | [optional] |
| **ActualQuantity** | **double?** | The actual quantity of usage, in the product&#39;s unit of measure. | [optional] |
| **OverageQuantity** | **double?** | The quantity of usage that exceeds the combined prepaid, free allocation, and fair use quantities, in the product&#39;s unit of measure. | [optional] |
| **OverageRate** | **double?** | The rate charged per unit of overage. | [optional] |
| **OverageCharge** | **double?** | The total charge for overage usage. | [optional] |
| **OverageCurrency** | **string** | The currency in which the overage charge is billed. | [optional] |
| **AiSubItems** | [**List&lt;BillingAiSubItem&gt;**](BillingAiSubItem) | Usage that makes up this AI parent bundle, including the bundle&#39;s own token usage and each child product&#39;s usage converted to tokens; the converted total is the parent&#39;s actual quantity. | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
