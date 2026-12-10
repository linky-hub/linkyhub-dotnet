# LinkyHub.Model.AppsUpdateRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Tagline** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**HomepageUrl** | **string** | https, on a public host. | [optional] 
**WidgetUrl** | **string** | Framed on pages that connect the app. Omit for an API-only app. | [optional] 
**RedirectUris** | **List&lt;string&gt;** | Matched exactly. Public clients may also use http://127.0.0.1:&lt;port&gt; or com.example.app:/callback. | [optional] 
**Category** | **string** |  | [optional] 
**Scopes** | **List&lt;AppsUpdateRequest.ScopesEnum&gt;** | Catalogue scopes the app will ask creators for. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

