# LinkyHub.Model.AppsCreateRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Slug** | **string** | Lowercase letters, numbers and single hyphens. Fixed once registered. | 
**Name** | **string** |  | 
**Tagline** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**HomepageUrl** | **string** | https, on a public host. | 
**WidgetUrl** | **string** | Framed on pages that connect the app. Omit for an API-only app. | [optional] 
**RedirectUris** | **List&lt;string&gt;** | Matched exactly. Public clients may also use http://127.0.0.1:&lt;port&gt; or com.example.app:/callback. | 
**Category** | **string** |  | [optional] 
**Scopes** | **List&lt;AppsCreateRequest.ScopesEnum&gt;** | Catalogue scopes the app will ask creators for. | 
**IsPublic** | **bool** | No secret: mobile, desktop and CLI apps (PKCE and the device flow). Fixed once registered. | [optional] 
**AcceptTerms** | **Object** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

