# LinkyHub.Model.ProductsList200ResponseDataInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | 
**BlockId** | **string** |  | [optional] 
**Kind** | **string** |  | 
**Name** | **string** |  | 
**Description** | **string** |  | [optional] 
**Images** | [**List&lt;ProductsList200ResponseDataInnerImagesInner&gt;**](ProductsList200ResponseDataInnerImagesInner.md) |  | 
**PriceCents** | **int** |  | 
**CompareAtCents** | **int?** |  | [optional] 
**Currency** | **string** |  | 
**IsActive** | **bool** |  | 
**IsPhysical** | **bool** |  | 
**SoldOut** | **bool** |  | 
**Inventory** | **int?** |  | [optional] 
**Variants** | [**List&lt;ProductsList200ResponseDataInnerVariantsInner&gt;**](ProductsList200ResponseDataInnerVariantsInner.md) |  | 
**SalesCount** | **int** |  | 
**Source** | **string** |  | 
**EditableInPlace** | **bool** |  | 
**ExternalId** | **string** | Your own id for the product, as you set it. Other apps never see it. | [optional] 
**Url** | **string** | The product on the creator’s public page; null when no block sells it. | [optional] 
**UpdatedAt** | **DateTime** | The latest change to the product or any of its variants. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

