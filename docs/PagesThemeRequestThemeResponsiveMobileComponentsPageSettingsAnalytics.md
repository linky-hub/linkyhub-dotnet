# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsAnalytics
The analytics dashboard and summary email.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LinkDetailRange** | **string** | Range a link’s detail opens on. Default 30d. | [optional] 
**Campaigns** | **bool** | Show a Campaigns table (utm_source / medium / campaign on visits). Default false. | [optional] 
**Geo** | **string** | Places below country level. Default country (no extra table). | [optional] 
**Funnel** | **bool** | Show the view → product click → checkout → paid funnel and revenue by source. Default false. | [optional] 
**Digest** | **string** | The email summary: weekly (Mondays, last 7 days) or monthly (first Monday, last 28 days). Default weekly. | [optional] 
**DigestRecipients** | **string** | Extra addresses for the summary, comma-separated. The account email always gets it. | [optional] 
**DigestTopLinks** | **bool** | Summary: list the top links. Default false. | [optional] 
**DigestCountries** | **bool** | Summary: list the top countries. Default false. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

