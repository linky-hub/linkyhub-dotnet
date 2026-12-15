# LinkyHub.Model.BlocksCreateRequestStyleSurface
Card surface for every card-like part of this block (cards, tiles, plans, options, rows): fill, border, shadow, padding, radius, text, hover. { preset: \"glass\" } expands; explicit keys override.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Preset** | **string** | Named starting point; the other keys override it. | [optional] 
**Fill** | **string** | none | solid (color) | gradient | image | glass | tint (accent/secondary wash). | [optional] 
**Color** | **string** | Solid fill colour. | [optional] 
**Gradient** | [**BlocksCreateRequestStyleSurfaceGradient**](BlocksCreateRequestStyleSurfaceGradient.md) |  | [optional] 
**Image** | [**BlocksCreateRequestStyleSurfaceImage**](BlocksCreateRequestStyleSurfaceImage.md) |  | [optional] 
**Glass** | [**BlocksCreateRequestStyleSurfaceGlass**](BlocksCreateRequestStyleSurfaceGlass.md) |  | [optional] 
**Tint** | [**BlocksCreateRequestStyleSurfaceTint**](BlocksCreateRequestStyleSurfaceTint.md) |  | [optional] 
**Border** | [**BlocksCreateRequestStyleSurfaceBorder**](BlocksCreateRequestStyleSurfaceBorder.md) |  | [optional] 
**Shadow** | [**BlocksCreateRequestStyleSurfaceShadow**](BlocksCreateRequestStyleSurfaceShadow.md) |  | [optional] 
**Padding** | **string** | Density. | [optional] 
**Radius** | **int** | Corner radius in px (sets the card shape token). | [optional] 
**Text** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | [optional] 
**Hover** | **string** |  | [optional] 
**HoverMs** | **int** | Hover transition in ms (off under reduced motion). | [optional] 
**Accent** | **string** | Accent for this surface: icon tile, accent borders, glow. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

