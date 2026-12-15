# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsShareCard
The generated share image.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Layout** | **string** | Card layout. Default left (avatar beside the name). | [optional] 
**AvatarShape** | **string** | Default circle. | [optional] 
**ShowAvatar** | **bool** | Default true. | [optional] 
**ShowTagline** | **bool** | Default true. | [optional] 
**Tagline** | **string** | Line under the name. Default: first line of the bio. | [optional] 
**TitleSize** | **int** | Name size in px. Default 68. | [optional] 
**Overlay** | **decimal** | Darkening over the background, 0–1. Default 0. | [optional] 
**CustomImage** | **string** | An uploaded share image (Page.ogImageUrl): normalize re-renders it as a 1200×630 PNG so WhatsApp, LinkedIn and iMessage accept it; direct links the upload as is. Default normalize. | [optional] 
**ImageFit** | **string** | normalize: crop to fill (cover) or fit inside on the page background (contain). Default cover. | [optional] 
**FocalX** | **int** | Horizontal focal point (%) kept when a picture is cropped to fill (uploaded share image, background, cover). Default 50. | [optional] 
**FocalY** | **int** | Vertical focal point (%). Default 50. | [optional] 
**Template** | **string** | classic: avatar and name; cover: the background or avatar full bleed with the name over it; miniPage: a phone-style list of the first links; featured: the first product or link image beside the name. Default classic. | [optional] 
**Buttons** | **int** | Link pills drawn on the card (miniPage defaults to 3, others 0). | [optional] 
**TaglineLines** | **int** | Tagline lines before an ellipsis. Unset &#x3D; no limit. | [optional] 
**SafeArea** | **int** | Padding (px) around the content. Default 80. | [optional] 
**SquareSafe** | **bool** | Keep content inside the central 630×630 so square crops (WhatsApp, iMessage) show all of it. Default false. | [optional] 
**SquareVariant** | **bool** | Also link a 1200×1200 square image (first for the small X card). Default false. | [optional] 
**BlockPages** | **string** | Share links per block (/{username}/s/{blockId}) with their own preview card. Default off. | [optional] 
**ShowPrice** | **bool** | Block share cards show the product price. Default true. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

