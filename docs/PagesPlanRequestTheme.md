# LinkyHub.Model.PagesPlanRequestTheme
The whole theme, as GET /theme-schema describes it. Omitted leaves the theme alone; null on a field resets it to the default.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**BackgroundColor** | **string** |  | 
**TextColor** | **string** |  | 
**ButtonColor** | **string** |  | 
**AccentColor** | **string** |  | 
**SecondaryColor** | **string** |  | 
**FontFamily** | **string** |  | 
**FontSource** | **string** |  | 
**Typography** | [**PagesThemeRequestThemeTypography**](PagesThemeRequestThemeTypography.md) |  | [optional] 
**Layout** | **string** |  | 
**ButtonStyle** | **string** |  | 
**ButtonRadius** | **int** |  | 
**BackgroundType** | **string** |  | 
**BackgroundImageUrl** | **string** |  | [optional] 
**BackgroundVideoUrl** | **string** |  | [optional] 
**BackgroundConfig** | **Object** |  | [optional] 
**Motion** | [**PagesThemeRequestThemeMotion**](PagesThemeRequestThemeMotion.md) |  | [optional] 
**Responsive** | [**PagesThemeRequestThemeResponsive**](PagesThemeRequestThemeResponsive.md) |  | [optional] 
**Components** | [**PagesThemeRequestThemeComponents**](PagesThemeRequestThemeComponents.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

