# LinkyHub.Model.PagesApplyRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Spec** | [**PagesApplyRequestSpec**](PagesApplyRequestSpec.md) |  | 
**Prune** | **bool** | Remove blocks that have no key. Default false: they are left alone and listed as unmanaged. | [optional] 
**PruneFields** | **bool** | Clear block settings the live block has but the spec leaves out (default false: omitted settings are kept). null on a setting always clears it. | [optional] 
**AllowEmpty** | **bool** | Allow new blocks whose required content is empty. | [optional] 
**Draft** | **bool** | Compare with (plan) or write to (apply) the page’s draft instead of the live page. | [optional] 
**Publish** | **bool** | Default true: publish the page if it is not live yet. Ignored with draft. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

