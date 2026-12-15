# LinkyHub.Model.PagesPlanRequestTheme
The whole theme, as GET /theme-schema describes it. Omitted leaves the theme alone; null on a field resets it to the default.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**BackgroundColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | 
**TextColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | 
**ButtonColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | 
**AccentColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | 
**SecondaryColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | 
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

