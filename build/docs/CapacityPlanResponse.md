# CapacityPlanResponse

## ININ.PureCloudApi.Model.CapacityPlanResponse


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **Id** | **string** | The globally unique identifier for the object. | |
| **Name** | **string** |  | [optional] |
| **Description** | **string** | Description of the capacity plan | [optional] |
| **Forecast** | [**BuShortTermForecastReference**](BuShortTermForecastReference) | The generated forecast for this capacity plan. Null when the capacity plan uses other forecast types | [optional] |
| **ImportedForecast** | [**CapacityPlanImportedForecast**](CapacityPlanImportedForecast) | The externally imported forecast for this capacity plan. Null when the capacity plan uses other forecast types | [optional] |
| **StartBusinessUnitDate** | **String** | The start date for the capacity plan relative to the business unit time zone in yyyy-MM-dd format. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd | |
| **EndBusinessUnitDate** | **String** | The end date for the capacity plan relative to the business unit time zone in yyyy-MM-dd format. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd | |
| **FullTimeEquivalentWeeklyHours** | **double?** | The weekly hours used to calculate full time equivalent agents | |
| **Metadata** | [**CapacityPlanMetadata**](CapacityPlanMetadata) | The metadata of this capacity plan | |
| **SelfUri** | **string** | The URI for this object | [optional] |



_PureCloudPlatform.Client.V2 278.0.0_
