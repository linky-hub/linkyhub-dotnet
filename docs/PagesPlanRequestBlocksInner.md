# LinkyHub.Model.PagesPlanRequestBlocksInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Key** | **string** | Stable name, unique on the page; how apply matches blocks. | 
**Type** | **string** | A block type, e.g. LINK; GET /block-types lists them. | 
**Settings** | **Object** | The type’s settings. Omitted keeps an existing block’s settings (defaults for a new one); a setting set to null is cleared (back to its default). | [optional] 
**Style** | [**PagesPlanRequestBlocksInnerStyle**](PagesPlanRequestBlocksInnerStyle.md) |  | [optional] 
**Visible** | **bool** | Default true for a new block; omitted keeps an existing block’s visibility. | [optional] 
**Responsive** | [**PagesPlanRequestBlocksInnerResponsive**](PagesPlanRequestBlocksInnerResponsive.md) |  | [optional] 
**Translations** | **Dictionary&lt;string, Object&gt;** | By language: this block’s translation override. Omitted keeps the stored translations. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

