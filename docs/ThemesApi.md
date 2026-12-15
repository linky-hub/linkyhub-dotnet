# LinkyHub.Api.ThemesApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ThemesExport**](ThemesApi.md#themesexport) | **GET** /pages/{pageId}/theme/export | The page’s theme as a versioned, portable JSON file (format linkyhub.theme), optionally with its blocks. |
| [**ThemesImport**](ThemesApi.md#themesimport) | **POST** /pages/{pageId}/theme/import | Apply a theme file from themes.export. Validated like any theme and block write (including Pro checks). Blocks replace the page’s only with includeBlocks. Live by default, with a revision to undo it; toDraft writes the draft instead. |
| [**ThemesSchema**](ThemesApi.md#themesschema) | **GET** /theme-schema | Everything a theme can be: the theme fields as JSON Schema, layouts, button styles, fonts, background types with the backgroundConfig each takes, common layers/seasonal/dark-mode keys, the animated preset catalogue with params and defaults, ready-made theme presets, component look settings (inputs, controls, block buttons, surfaces, scrollbars, focus, spacing) with presets, and which values need Pro. Colour fields (format: color) take hex (#rgb, #rgba, #rrggbb, #rrggbbaa), rgb()/rgba(), hsl()/hsla(), hwb(), oklch(), oklab(), lab(), lch(), CSS colour names, transparent and currentColor. |

<a id="themesexport"></a>
# **ThemesExport**
> Object ThemesExport (string pageId, bool? includeBlocks = null, string? source = null)

The page’s theme as a versioned, portable JSON file (format linkyhub.theme), optionally with its blocks.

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
    public class ThemesExportExample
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
            var apiInstance = new ThemesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var includeBlocks = true;  // bool? |  (optional) 
            var source = "live";  // string? |  (optional) 

            try
            {
                // The page’s theme as a versioned, portable JSON file (format linkyhub.theme), optionally with its blocks.
                Object result = apiInstance.ThemesExport(pageId, includeBlocks, source);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThemesApi.ThemesExport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ThemesExportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // The page’s theme as a versioned, portable JSON file (format linkyhub.theme), optionally with its blocks.
    ApiResponse<Object> response = apiInstance.ThemesExportWithHttpInfo(pageId, includeBlocks, source);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThemesApi.ThemesExportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **includeBlocks** | **bool?** |  | [optional]  |
| **source** | **string?** |  | [optional]  |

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

<a id="themesimport"></a>
# **ThemesImport**
> Object ThemesImport (string pageId, ThemesImportRequest themesImportRequest, string? idempotencyKey = null)

Apply a theme file from themes.export. Validated like any theme and block write (including Pro checks). Blocks replace the page’s only with includeBlocks. Live by default, with a revision to undo it; toDraft writes the draft instead.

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
    public class ThemesImportExample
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
            var apiInstance = new ThemesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var themesImportRequest = new ThemesImportRequest(); // ThemesImportRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Apply a theme file from themes.export. Validated like any theme and block write (including Pro checks). Blocks replace the page’s only with includeBlocks. Live by default, with a revision to undo it; toDraft writes the draft instead.
                Object result = apiInstance.ThemesImport(pageId, themesImportRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThemesApi.ThemesImport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ThemesImportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Apply a theme file from themes.export. Validated like any theme and block write (including Pro checks). Blocks replace the page’s only with includeBlocks. Live by default, with a revision to undo it; toDraft writes the draft instead.
    ApiResponse<Object> response = apiInstance.ThemesImportWithHttpInfo(pageId, themesImportRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThemesApi.ThemesImportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **themesImportRequest** | [**ThemesImportRequest**](ThemesImportRequest.md) |  |  |
| **idempotencyKey** | **string?** | A unique key per action (a UUID). A retry with the same key returns the first response (header &#x60;idempotent-replayed: true&#x60;) instead of running again; with a different request, a 409. Kept 24 hours. | [optional]  |

### Return type

**Object**

### Authorization

[personalKey](../README.md#personalKey), [atlas](../README.md#atlas)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Done. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |
| **0** | An error. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="themesschema"></a>
# **ThemesSchema**
> Object ThemesSchema ()

Everything a theme can be: the theme fields as JSON Schema, layouts, button styles, fonts, background types with the backgroundConfig each takes, common layers/seasonal/dark-mode keys, the animated preset catalogue with params and defaults, ready-made theme presets, component look settings (inputs, controls, block buttons, surfaces, scrollbars, focus, spacing) with presets, and which values need Pro. Colour fields (format: color) take hex (#rgb, #rgba, #rrggbb, #rrggbbaa), rgb()/rgba(), hsl()/hsla(), hwb(), oklch(), oklab(), lab(), lch(), CSS colour names, transparent and currentColor.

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
    public class ThemesSchemaExample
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
            var apiInstance = new ThemesApi(httpClient, config, httpClientHandler);

            try
            {
                // Everything a theme can be: the theme fields as JSON Schema, layouts, button styles, fonts, background types with the backgroundConfig each takes, common layers/seasonal/dark-mode keys, the animated preset catalogue with params and defaults, ready-made theme presets, component look settings (inputs, controls, block buttons, surfaces, scrollbars, focus, spacing) with presets, and which values need Pro. Colour fields (format: color) take hex (#rgb, #rgba, #rrggbb, #rrggbbaa), rgb()/rgba(), hsl()/hsla(), hwb(), oklch(), oklab(), lab(), lch(), CSS colour names, transparent and currentColor.
                Object result = apiInstance.ThemesSchema();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ThemesApi.ThemesSchema: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ThemesSchemaWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Everything a theme can be: the theme fields as JSON Schema, layouts, button styles, fonts, background types with the backgroundConfig each takes, common layers/seasonal/dark-mode keys, the animated preset catalogue with params and defaults, ready-made theme presets, component look settings (inputs, controls, block buttons, surfaces, scrollbars, focus, spacing) with presets, and which values need Pro. Colour fields (format: color) take hex (#rgb, #rgba, #rrggbb, #rrggbbaa), rgb()/rgba(), hsl()/hsla(), hwb(), oklch(), oklab(), lab(), lch(), CSS colour names, transparent and currentColor.
    ApiResponse<Object> response = apiInstance.ThemesSchemaWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ThemesApi.ThemesSchemaWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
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

