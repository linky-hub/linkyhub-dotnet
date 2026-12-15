# LinkyHub.Model.PagesUpdateRequestLinkSettings
Page link defaults. Per-link settings win. null resets to defaults (direct routing, nofollow).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LinkRouting** | **string** |  | [optional] 
**UtmSource** | **string** |  | [optional] 
**UtmMedium** | **string** |  | [optional] 
**UtmCampaign** | **string** |  | [optional] 
**UtmContent** | **string** |  | [optional] 
**DefaultFollow** | **string** |  | [optional] 
**AutoSponsored** | **bool** |  | [optional] 
**SponsoredDomains** | **List&lt;string&gt;** |  | [optional] 
**FollowDomains** | **List&lt;string&gt;** |  | [optional] 
**NofollowDomains** | **List&lt;string&gt;** |  | [optional] 
**DefaultGate** | **string** | Mark every link on the page as sensitive or age-restricted (links can override). | [optional] 
**AttributionDays** | **int** | Credit a sale to the last link clicked within this many days (0 &#x3D; off). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

