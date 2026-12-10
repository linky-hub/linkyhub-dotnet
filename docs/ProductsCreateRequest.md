# LinkyHub.Model.ProductsCreateRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | 
**Description** | **string** | Plain text; line breaks are kept. | [optional] 
**Images** | [**List&lt;ProductsCreateRequestImagesInner&gt;**](ProductsCreateRequestImagesInner.md) | The whole gallery, cover first. | [optional] 
**PriceCents** | **int** | In the smallest currency unit: 12.50 is 1250. | 
**CompareAtCents** | **int?** | Shown struck through. Null clears it. | [optional] 
**Currency** | **string** | ISO 4217. Defaults to USD. | [optional] 
**SoldOut** | **bool** |  | [optional] 
**AllowCustomAmount** | **bool** | Pay what you want: the buyer picks the amount. | [optional] 
**MinimumCents** | **int** | With allowCustomAmount: the lowest amount accepted. | [optional] 
**IsPhysical** | **bool** | Shipped goods: checkout collects a shipping address and the order waits for fulfilment. | [optional] 
**Inventory** | **int?** | Units in stock; null for unlimited. | [optional] 
**PageId** | **string** | Defaults to the main page. | [optional] 
**Variants** | [**List&lt;ProductsCreateRequestVariantsInner&gt;**](ProductsCreateRequestVariantsInner.md) |  | [optional] 
**ExternalId** | **string** | Your own id for it, unique per creator for your app. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

