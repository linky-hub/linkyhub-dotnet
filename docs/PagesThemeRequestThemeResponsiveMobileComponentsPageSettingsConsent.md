# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsConsent
Cookie consent banner for tracking pixels.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Mode** | **string** | banner: tracking pixels load only after the visitor accepts. Default none (pixels load at once). | [optional] 
**Regions** | **string** | Who sees the banner: everyone, or only visitors in the EU/EEA, UK and Switzerland (unknown country counts as EU). Default eu-uk. | [optional] 
**RememberDays** | **int** | Days a choice is remembered. Default 180. | [optional] 
**Position** | **string** | Where the banner sits. Default bottom. | [optional] 
**Style** | **string** | Full-width bar or a floating card. Default bar. | [optional] 
**ShowReject** | **bool** | Show a Reject button next to Accept. Default true. | [optional] 
**GoogleConsentMode** | **bool** | Load Google Analytics at once in Consent Mode (no cookies until accepted). Default true. | [optional] 
**Granular** | **bool** | Banner gets a Preferences panel with an Analytics and a Marketing switch. Default false (Accept/Reject only). | [optional] 
**Provider** | **string** | Who asks for consent: builtin (our banner) or the creator’s own consent tool, connected under Pixels. A tool replaces the banner and gates pixels by its own per-category answer; nothing loads until it grants. Default builtin. | [optional] 
**RespectGpc** | **bool** | Treat Global Privacy Control / Do Not Track as a reject. Default false. | [optional] 
**GpcScope** | **string** | What GPC/DNT rejects: marketing only, or analytics too. Default marketing. | [optional] 
**EuMode** | **string** | EU/EEA, UK, Switzerland (and unknown country). Default opt-in. | [optional] 
**UsMode** | **string** | US states with privacy laws (all of the US when the state is unknown). Default: as otherMode. | [optional] 
**OtherMode** | **string** | Everywhere else. Default opt-in with regions all, else none. | [optional] 
**ReopenLink** | **string** | Where the “Cookie settings” link sits once a choice is made (label: consentSettings). Default none; window.lhConsent.open() works either way. | [optional] 
**DoNotSellLink** | **bool** | In opt-out regions, show “Do not sell or share my personal information” in the footer (label: doNotSell). Default true. | [optional] 
**ClientGeo** | **bool** | When the server cannot place the visitor (a creator proxy that forwards no visitor IP), the browser asks Linky Hub for its own country/state (up to 1.5 s) before falling back to the strictest rules. Default true. | [optional] 
**CmpTimeoutMs** | **int** | With a consent tool: how long to wait for its answer before falling back to our own rule, and only in a detected opt-out region (unknown region stays closed). Default 3000. | [optional] 
**LucidaMode** | **string** | Lucida before analytics consent. block: not loaded until granted; cookieless: loads at once, counting anonymously with no lc_* cookies or replay (needs cookieless mode on in the Lucida project), upgraded to full identity when analytics is granted. Default block. | [optional] 
**ReloadOnWithdraw** | **bool** | Reload the page after a visitor withdraws consent, as well as revoking at once. Default false. | [optional] 
**Records** | **bool** | Keep proof of each choice (pseudonymous id, choices, banner version, region, browser family; no IP). Default false. | [optional] 
**RecordRetentionMonths** | **int** | Months consent records are kept. Default 12. | [optional] 
**GoogleMode** | **string** | Consent Mode v2. basic: only Google Analytics loads before consent (as before); advanced: Google Ads and GTM load too, sending cookieless pings until granted. Default basic. | [optional] 
**GoogleUrlPassthrough** | **bool** | Consent Mode url_passthrough: carry ad click ids in links while cookies are denied. Default false. | [optional] 
**GoogleAdsDataRedaction** | **bool** | Consent Mode ads_data_redaction while ad_storage is denied. Default false. | [optional] 
**GoogleWaitForUpdate** | **int** | Consent Mode wait_for_update in ms (0 &#x3D; off). Default 0. | [optional] 
**GoogleRegionDefaults** | **bool** | Apply the denied defaults only to EU/EEA, UK and Switzerland; granted elsewhere. Default false (denied everywhere). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

