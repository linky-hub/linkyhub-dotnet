# LinkyHub.Model.PagesThemeRequestThemeMotionReveal
Blocks fade in as they scroll into view: true, or { style, distancePx, durationMs, easing, staggerMs, thresholdPct, once }.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Style** | **string** | How blocks enter: fade, slide from a side (up &#x3D; rises into place), zoom or blur. | [optional] 
**DistancePx** | **int** | Slide distance in px, 0 to 120. Default by level: 10 (subtle), 28 (full). | [optional] 
**DurationMs** | **int** | In ms, 100 to 2000. Default by level: 380 (subtle), 650 (full). | [optional] 
**Easing** | **string** |  | [optional] 
**StaggerMs** | **int** | Delay between blocks that enter together, ms. | [optional] 
**ThresholdPct** | **int** | How far (% of the screen height) a block must be inside the view before it enters. | [optional] 
**Once** | **bool** | false: blocks hide again when scrolled out and re-enter. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

