# LinkyHub.Model.PagesThemeRequestThemeMotion

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Level** | **string** | none turns every effect off; visitors who prefer reduced motion always get none. | [optional] 
**Reveal** | [**PagesThemeRequestThemeMotionReveal**](PagesThemeRequestThemeMotionReveal.md) |  | [optional] 
**ProgressBar** | **bool** | A thin bar at the top that fills as the visitor scrolls. | [optional] 
**Progress** | [**PagesThemeRequestThemeMotionProgress**](PagesThemeRequestThemeMotionProgress.md) |  | [optional] 
**Intro** | **string** | A skippable opening: the avatar (logo) or the display name, once per visit. | [optional] 
**IntroSkip** | **string** | The skip control: a themed pill button, a plain text link, or none (tapping anywhere or any key still skips). | [optional] 
**IntroSkipLabel** | **string** |  | [optional] 
**IntroSkipPosition** | **string** |  | [optional] 
**IntroDurationMs** | **int** | How long the intro shows before fading out. | [optional] 
**IntroRepeat** | **string** | session: once per visit; always: on every page load. | [optional] 
**IntroStyle** | [**PagesThemeRequestThemeMotionIntroStyle**](PagesThemeRequestThemeMotionIntroStyle.md) |  | [optional] 
**Cursor** | **string** | Desktop only; the system cursor stays usable. | [optional] 
**CursorEmoji** | **string** |  | [optional] 
**CursorStyle** | [**PagesThemeRequestThemeMotionCursorStyle**](PagesThemeRequestThemeMotionCursorStyle.md) |  | [optional] 
**CursorTrail** | **bool** | Fading dots behind the pointer; full level only. | [optional] 
**Trail** | [**PagesThemeRequestThemeMotionTrail**](PagesThemeRequestThemeMotionTrail.md) |  | [optional] 
**Effects** | **bool** | Global switch for effects (page defaults and every block style.effects); false turns them all off. | [optional] 
**EffectsPreset** | **string** | A ready-made set of effects for the whole page (avatar, name, buttons, cards…). A block&#39;s own style.effects for a target wins there. | [optional] 
**EffectsDefaults** | [**PagesThemeRequestThemeMotionEffectsDefaults**](PagesThemeRequestThemeMotionEffectsDefaults.md) |  | [optional] 
**EffectsIntensity** | **decimal** | Multiplies every effect&#39;s intensity; 0 turns them off. | [optional] 
**EffectsSpeed** | **decimal** | Speeds every effect up (2 &#x3D; twice as fast) or down (0.5 &#x3D; half speed). | [optional] 
**ColorSchemeToggle** | **bool** | Legacy: same as scheme.toggle.enabled. | [optional] 
**Scheme** | [**PagesThemeRequestThemeMotionScheme**](PagesThemeRequestThemeMotionScheme.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

