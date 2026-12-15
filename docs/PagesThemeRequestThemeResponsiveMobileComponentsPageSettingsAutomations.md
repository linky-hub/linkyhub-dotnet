# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsAutomations
Automatic emails: welcome on subscribe, abandoned-checkout reminder.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**WelcomeEmail** | **bool** | Email new newsletter subscribers once they join. Default false. | [optional] 
**WelcomeSubject** | **string** | Welcome email subject. {name} &#x3D; your name. Default “Welcome — thanks for subscribing to {name}”. | [optional] 
**WelcomeBody** | **string** | Welcome email text. {name}, {page} (your page link). Default a short thank-you. | [optional] 
**AbandonedCheckout** | **bool** | Email buyers who started a checkout and did not pay. Default false. | [optional] 
**AbandonedDelayMinutes** | **int** | How long after the checkout started. Default 60. | [optional] 
**AbandonedSubject** | **string** | Reminder subject. {product}, {name}. Default “Still thinking about {product}?”. | [optional] 
**AbandonedBody** | **string** | Reminder text. {product}, {name}, {page}. Default a short nudge with the page link. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

