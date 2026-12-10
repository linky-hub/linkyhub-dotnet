# LinkyHub.Model.ProductsUpdateRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Description** | **string** | Plain text; line breaks are kept. | [optional] 
**Images** | [**List&lt;ProductsCreateRequestImagesInner&gt;**](ProductsCreateRequestImagesInner.md) | The whole gallery, cover first. | [optional] 
**PriceCents** | **int** | In the smallest currency unit: 12.50 is 1250. | [optional] 
**CompareAtCents** | **int?** | Shown struck through. Null clears it. | [optional] 
**Currency** | **string** | ISO 4217. Defaults to USD. | [optional] 
**SoldOut** | **bool** |  | [optional] 
**AllowCustomAmount** | **bool** | Pay what you want: the buyer picks the amount. | [optional] 
**MinimumCents** | **int** | With allowCustomAmount: the lowest amount accepted. | [optional] 
**IsPhysical** | **bool** | Shipped goods: checkout collects a shipping address and the order waits for fulfilment. | [optional] 
**IsActive** | **bool** | False hides it without deleting it. | [optional] 
**ExternalId** | **string** | Your own id for it; null clears it. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

