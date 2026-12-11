# LinkyHub.Model.BlocksCreateRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | A block type, e.g. LINK, TEXT, PRODUCT. | 
**AfterBlockId** | **string** |  | [optional] 
**Settings** | **Object** | Checked against the block type’s schema. | [optional] 
**Style** | [**BlocksCreateRequestStyle**](BlocksCreateRequestStyle.md) |  | [optional] 
**DryRun** | **bool** | Validate only: returns the settings as they would be saved, and creates nothing. | [optional] 
**AllowEmpty** | **bool** | Allow a block whose required content (e.g. SOCIAL items, GALLERY images) is empty. Off by default: such blocks render nothing. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

