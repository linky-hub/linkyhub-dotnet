# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsCache
CDN caching of the public page and purging your own Cloudflare zone.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Cdn** | **bool** | Let CDNs (yours or ours) cache this page when nothing on it varies per visitor. Default false. | [optional] 
**SMaxAge** | **int** | Seconds a CDN may serve its copy. Default 300. | [optional] 
**StaleWhileRevalidate** | **int** | Seconds a CDN may serve a stale copy while it refetches. Default 3600. | [optional] 
**CloudflarePurge** | **bool** | Purge your own Cloudflare zone (Integrations → Cloudflare) when the page changes. Default false. | [optional] 
**CloudflarePurgeMode** | **string** | files: every URL of the page (base, each language, ?lang&#x3D;), any plan. prefixes: also purge by path prefix (Cloudflare Enterprise). Default files. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

