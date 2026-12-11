# LinkyHub.Model.PagesPlanRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Username** | **string** | A guard: apply refuses when it is not the page owner’s username. | [optional] 
**Profile** | [**PagesPlanRequestProfile**](PagesPlanRequestProfile.md) |  | [optional] 
**Theme** | [**PagesPlanRequestTheme**](PagesPlanRequestTheme.md) |  | [optional] 
**Seo** | [**PagesPlanRequestSeo**](PagesPlanRequestSeo.md) |  | [optional] 
**HideBranding** | **bool** |  | [optional] 
**Site** | **string** | Where the page lives on your own site (Pro); null clears it. See /site. | [optional] 
**LinkSettings** | [**PagesPlanRequestLinkSettings**](PagesPlanRequestLinkSettings.md) |  | [optional] 
**Blocks** | [**List&lt;PagesPlanRequestBlocksInner&gt;**](PagesPlanRequestBlocksInner.md) |  | 
**Prune** | **bool** | Remove blocks that have no key. Default false: they are left alone and listed as unmanaged. | [optional] 
**PruneFields** | **bool** | Clear block settings the live block has but the spec leaves out (default false: omitted settings are kept). null on a setting always clears it. | [optional] 
**AllowEmpty** | **bool** | Allow new blocks whose required content is empty. | [optional] 
**Draft** | **bool** | Compare with (plan) or write to (apply) the page’s draft instead of the live page. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

