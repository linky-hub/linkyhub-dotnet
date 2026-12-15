# LinkyHub.Model.BlocksCreateRequestStyleEffectsBlockInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Kind** | **string** |  | 
**Trigger** | **string** | Default depends on the kind (spin: hover, float: loop, blurIn: inView, spark: click). Pointer-follow kinds (tilt3d, magnet, spotlight) always follow the pointer. | [optional] 
**Duration** | **int** | ms; default depends on the kind. | [optional] 
**Delay** | **int** | ms | [optional] 
**Intensity** | **decimal** | 1 is the default strength; for spin and flips it is the number of turns. | [optional] 
**Easing** | **string** |  | [optional] 
**Repeat** | **int?** |  | [optional] 
**Direction** | **string** | reverse spins counter-clockwise. | [optional] 
**Color** | **string** | For glow, shine, beams, rings, sparks and text effects; default the theme accent. | [optional] 
**Emoji** | **string** | emoji kind: what bursts out; default 🎉. | [optional] 
**Separator** | **string** | rotatingWords: splits the text into the words that take turns; default ·. | [optional] 
**Swap** | **string** | rotatingWords: how each word comes in; default fade. | [optional] 
**Order** | **string** | rotatingWords: take turns in order or at random; default sequence. | [optional] 
**PauseOnHover** | **bool** | rotatingWords: hold the current word while the pointer is over it; default false. | [optional] 
**Locale** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

