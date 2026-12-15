# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsMedia
Theme-wide media loading for every video and image: placeholder, reveal, preload. Blocks (style.mediaLoad) and items (mediaLoad) override.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Placeholder** | **string** | Placeholder while loading: poster | blur | dominant | surface | skeleton | none | [optional] 
**Reveal** | **string** | Reveal: fade | blur-to-sharp | scale-in | slide-up | wipe | dissolve | none | [optional] 
**Duration** | **int** | Reveal duration (ms, 0 to 3000) | [optional] 
**Easing** | **string** | Reveal easing: ease | ease-in | ease-out | ease-in-out | linear | spring | [optional] 
**Delay** | **int** | Reveal delay (ms, 0 to 2000) | [optional] 
**Background** | **string** | Background behind media | [optional] 
**Preload** | **string** | Loading: eager | near | lazy | [optional] 
**NearMargin** | **int** | Start loading this far before view (px, 0 to 2000) | [optional] 
**KeepLastFrame** | **bool** | Paused video keeps its last frame (default true) | [optional] 
**PosterFit** | **string** | Poster fit: cover | contain | [optional] 
**Srcset** | **string** | Responsive image sizes (srcset): off | on | [optional] 
**Quality** | **int** | Image quality with responsive sizes (%, 30 to 100) | [optional] 
**Priority** | **string** | Fetch priority: auto | high | low | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

