# LinkyHub.Model.DraftsSaveRequestBlocksInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | An existing block id to keep (with its clicks and product); omit for a new block. | [optional] 
**Key** | **string** | Stable name from a page spec; unique per page. | [optional] 
**Type** | **string** |  | 
**Settings** | **Object** |  | [optional] 
**Style** | [**DraftsSaveRequestBlocksInnerStyle**](DraftsSaveRequestBlocksInnerStyle.md) |  | [optional] 
**Hidden** | **bool** |  | [optional] 
**Locales** | **Dictionary&lt;string, Object&gt;** | By language: this block’s translation override (text, swapped media, list items, _hidden). Omitted keeps what the live page has. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

