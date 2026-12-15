# LinkyHub.Api.QrApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**QrGet**](QrApi.md#qrget) | **GET** /qr | An SVG QR code pointing at the creator’s page, in their colours and optionally with their avatar. |

<a id="qrget"></a>
# **QrGet**
> Object QrGet (string? foreground = null, string? background = null, int? size = null, bool? logo = null, int? margin = null, bool? track = null, string? utmMedium = null, string? shortLinkId = null)

An SVG QR code pointing at the creator’s page, in their colours and optionally with their avatar.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using LinkyHub.Api;
using LinkyHub.Client;
using LinkyHub.Model;

namespace Example
{
    public class QrGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // Configure Bearer token for authorization: personalKey
            config.AccessToken = "YOUR_BEARER_TOKEN";
            // Configure OAuth2 access token for authorization: atlas
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new QrApi(httpClient, config, httpClientHandler);
            var foreground = "foreground_example";  // string? |  (optional) 
            var background = "background_example";  // string? |  (optional) 
            var size = 56;  // int? |  (optional) 
            var logo = true;  // bool? |  (optional) 
            var margin = 56;  // int? |  (optional) 
            var track = true;  // bool? |  (optional) 
            var utmMedium = "utmMedium_example";  // string? |  (optional) 
            var shortLinkId = "shortLinkId_example";  // string? |  (optional) 

            try
            {
                // An SVG QR code pointing at the creator’s page, in their colours and optionally with their avatar.
                Object result = apiInstance.QrGet(foreground, background, size, logo, margin, track, utmMedium, shortLinkId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling QrApi.QrGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the QrGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // An SVG QR code pointing at the creator’s page, in their colours and optionally with their avatar.
    ApiResponse<Object> response = apiInstance.QrGetWithHttpInfo(foreground, background, size, logo, margin, track, utmMedium, shortLinkId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling QrApi.QrGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **foreground** | **string?** |  | [optional]  |
| **background** | **string?** |  | [optional]  |
| **size** | **int?** |  | [optional]  |
| **logo** | **bool?** |  | [optional]  |
| **margin** | **int?** |  | [optional]  |
| **track** | **bool?** |  | [optional]  |
| **utmMedium** | **string?** |  | [optional]  |
| **shortLinkId** | **string?** |  | [optional]  |

### Return type

**Object**

### Authorization

[personalKey](../README.md#personalKey), [atlas](../README.md#atlas)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Done. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |
| **0** | An error. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

