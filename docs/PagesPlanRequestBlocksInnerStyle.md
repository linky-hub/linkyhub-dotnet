# LinkyHub.Model.PagesPlanRequestBlocksInnerStyle
Look overrides; omitted keeps the existing style. null on a field clears it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TextColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | [optional] 
**BackgroundColor** | **string** | Fills the block wrapper. | [optional] 
**ButtonColor** | **string** | Overrides the theme button colour inside this block. | [optional] 
**AccentColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | [optional] 
**BorderColor** | **string** | Use a colour like #4f46e5, #4f46e580 (with transparency), rgb(79 70 229 / 50%), hsl(243 75% 59%), oklch(0.51 0.23 277) or a name like white. | [optional] 
**Radius** | **int** | Corner radius in px for this block: its wrapper, buttons and every surface in it (cards, tiles, chips, inputs, media). Overrides the theme corners. | [optional] 
**Padding** | **int** | Inner padding in px. | [optional] 
**SpaceAbove** | **int** | Space above this block in px (-32 to 160); replaces the theme gap between blocks there. Unset &#x3D; the theme gap. | [optional] 
**SpaceBelow** | **int** | Space below this block in px (-32 to 160); replaces the theme gap between blocks there. Unset &#x3D; the theme gap. | [optional] 
**FontFamily** | [**BlocksCreateRequestStyleFontFamily**](BlocksCreateRequestStyleFontFamily.md) |  | [optional] 
**Align** | **string** | Content alignment; overrides the theme default (components.spacing.align). | [optional] 
**Look** | [**BlocksCreateRequestStyleLook**](BlocksCreateRequestStyleLook.md) |  | [optional] 
**MediaLoad** | [**BlocksCreateRequestStyleMediaLoad**](BlocksCreateRequestStyleMediaLoad.md) |  | [optional] 
**Surface** | [**BlocksUpdateRequestStyleSurface**](BlocksUpdateRequestStyleSurface.md) |  | [optional] 
**Animation** | **string** |  | [optional] 
**AnimationOptions** | [**BlocksCreateRequestStyleAnimationOptions**](BlocksCreateRequestStyleAnimationOptions.md) |  | [optional] 
**Reveal** | **string** | How this block enters with the page&#39;s reveal on scroll (theme motion.reveal); none opts it out. Absent &#x3D; the page&#39;s style. | [optional] 
**ItemStagger** | **int** | Items of this block (cards, stats, images…) enter one after another, this many ms apart (0 to 400), when the block appears. Off for reduced motion. Absent/0 &#x3D; together. | [optional] 
**Effects** | [**BlocksCreateRequestStyleEffects**](BlocksCreateRequestStyleEffects.md) |  | [optional] 
**ItemEffects** | [**List&lt;BlocksCreateRequestStyleItemEffectsInner&gt;**](BlocksCreateRequestStyleItemEffectsInner.md) | Effects on one item only (the Nth link, card, image…): [{ item: 2, effects: [{ kind: \&quot;glow\&quot; }] }]. Wins over the item effects above. | [optional] 
**Device** | **string** | Show the block only on this device (CSS, breakpoint 768px). Absent &#x3D; both. | [optional] 
**Responsive** | [**BlocksCreateRequestStyleResponsive**](BlocksCreateRequestStyleResponsive.md) |  | [optional] 
**ResponsiveStyle** | [**BlocksCreateRequestStyleResponsiveStyle**](BlocksCreateRequestStyleResponsiveStyle.md) |  | [optional] 
**Order** | [**BlocksCreateRequestStyleOrder**](BlocksCreateRequestStyleOrder.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

