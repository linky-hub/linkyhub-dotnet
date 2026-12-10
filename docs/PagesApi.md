# LinkyHub.Api.PagesApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**PagesApplyTemplate**](PagesApi.md#pagesapplytemplate) | **POST** /pages/{pageId}/template | Replace a page’s theme and blocks with a template’s. The old page is kept as a revision. |
| [**PagesList**](PagesApi.md#pageslist) | **GET** /pages | The creator’s pages and the blocks on each, in display order. |
| [**PagesLock**](PagesApi.md#pageslock) | **PUT** /pages/{pageId}/lock | Password-protect a page. Omit password to change only the hint; null removes the lock. |
| [**PagesMain**](PagesApi.md#pagesmain) | **GET** /page | The main page in editing order, with its blocks and links. |
| [**PagesPublish**](PagesApi.md#pagespublish) | **POST** /pages/{pageId}/publish | Put a page on the public internet. |
| [**PagesSettings**](PagesApi.md#pagessettings) | **GET** /pages/{pageId}/settings | A page’s search title and description, custom CSS, branding, password lock and per-block audiences. |
| [**PagesTheme**](PagesApi.md#pagestheme) | **PUT** /pages/{pageId}/theme | Replace a page’s theme: layout, colours, background and font, as pages.main returns it. |
| [**PagesUnpublish**](PagesApi.md#pagesunpublish) | **POST** /pages/{pageId}/unpublish | Take a page offline. |
| [**PagesUpdate**](PagesApi.md#pagesupdate) | **PATCH** /pages/{pageId} | Change a page’s search title and description, custom CSS (Pro), or hide Linky Hub branding (Pro). |

<a id="pagesapplytemplate"></a>
# **PagesApplyTemplate**
> Object PagesApplyTemplate (string pageId, PagesApplyTemplateRequest pagesApplyTemplateRequest)

Replace a page’s theme and blocks with a template’s. The old page is kept as a revision.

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
    public class PagesApplyTemplateExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var pagesApplyTemplateRequest = new PagesApplyTemplateRequest(); // PagesApplyTemplateRequest | 

            try
            {
                // Replace a page’s theme and blocks with a template’s. The old page is kept as a revision.
                Object result = apiInstance.PagesApplyTemplate(pageId, pagesApplyTemplateRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesApplyTemplate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesApplyTemplateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Replace a page’s theme and blocks with a template’s. The old page is kept as a revision.
    ApiResponse<Object> response = apiInstance.PagesApplyTemplateWithHttpInfo(pageId, pagesApplyTemplateRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesApplyTemplateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **pagesApplyTemplateRequest** | [**PagesApplyTemplateRequest**](PagesApplyTemplateRequest.md) |  |  |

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

<a id="pageslist"></a>
# **PagesList**
> PagesList200Response PagesList ()

The creator’s pages and the blocks on each, in display order.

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
    public class PagesListExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);

            try
            {
                // The creator’s pages and the blocks on each, in display order.
                PagesList200Response result = apiInstance.PagesList();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesList: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesListWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // The creator’s pages and the blocks on each, in display order.
    ApiResponse<PagesList200Response> response = apiInstance.PagesListWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesListWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**PagesList200Response**](PagesList200Response.md)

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

<a id="pageslock"></a>
# **PagesLock**
> Object PagesLock (string pageId, PagesLockRequest pagesLockRequest)

Password-protect a page. Omit password to change only the hint; null removes the lock.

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
    public class PagesLockExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var pagesLockRequest = new PagesLockRequest(); // PagesLockRequest | 

            try
            {
                // Password-protect a page. Omit password to change only the hint; null removes the lock.
                Object result = apiInstance.PagesLock(pageId, pagesLockRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesLock: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesLockWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Password-protect a page. Omit password to change only the hint; null removes the lock.
    ApiResponse<Object> response = apiInstance.PagesLockWithHttpInfo(pageId, pagesLockRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesLockWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **pagesLockRequest** | [**PagesLockRequest**](PagesLockRequest.md) |  |  |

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

<a id="pagesmain"></a>
# **PagesMain**
> Object PagesMain ()

The main page in editing order, with its blocks and links.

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
    public class PagesMainExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);

            try
            {
                // The main page in editing order, with its blocks and links.
                Object result = apiInstance.PagesMain();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesMain: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesMainWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // The main page in editing order, with its blocks and links.
    ApiResponse<Object> response = apiInstance.PagesMainWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesMainWithHttpInfo: " + e.Message);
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

<a id="pagespublish"></a>
# **PagesPublish**
> Object PagesPublish (string pageId)

Put a page on the public internet.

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
    public class PagesPublishExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 

            try
            {
                // Put a page on the public internet.
                Object result = apiInstance.PagesPublish(pageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesPublish: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesPublishWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Put a page on the public internet.
    ApiResponse<Object> response = apiInstance.PagesPublishWithHttpInfo(pageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesPublishWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |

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

<a id="pagessettings"></a>
# **PagesSettings**
> Object PagesSettings (string pageId)

A page’s search title and description, custom CSS, branding, password lock and per-block audiences.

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
    public class PagesSettingsExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 

            try
            {
                // A page’s search title and description, custom CSS, branding, password lock and per-block audiences.
                Object result = apiInstance.PagesSettings(pageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesSettings: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesSettingsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // A page’s search title and description, custom CSS, branding, password lock and per-block audiences.
    ApiResponse<Object> response = apiInstance.PagesSettingsWithHttpInfo(pageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesSettingsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |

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

<a id="pagestheme"></a>
# **PagesTheme**
> Object PagesTheme (string pageId, PagesThemeRequest pagesThemeRequest)

Replace a page’s theme: layout, colours, background and font, as pages.main returns it.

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
    public class PagesThemeExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var pagesThemeRequest = new PagesThemeRequest(); // PagesThemeRequest | 

            try
            {
                // Replace a page’s theme: layout, colours, background and font, as pages.main returns it.
                Object result = apiInstance.PagesTheme(pageId, pagesThemeRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesTheme: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesThemeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Replace a page’s theme: layout, colours, background and font, as pages.main returns it.
    ApiResponse<Object> response = apiInstance.PagesThemeWithHttpInfo(pageId, pagesThemeRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesThemeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **pagesThemeRequest** | [**PagesThemeRequest**](PagesThemeRequest.md) |  |  |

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

<a id="pagesunpublish"></a>
# **PagesUnpublish**
> Object PagesUnpublish (string pageId)

Take a page offline.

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
    public class PagesUnpublishExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 

            try
            {
                // Take a page offline.
                Object result = apiInstance.PagesUnpublish(pageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesUnpublish: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesUnpublishWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Take a page offline.
    ApiResponse<Object> response = apiInstance.PagesUnpublishWithHttpInfo(pageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesUnpublishWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |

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

<a id="pagesupdate"></a>
# **PagesUpdate**
> Object PagesUpdate (string pageId, PagesUpdateRequest pagesUpdateRequest)

Change a page’s search title and description, custom CSS (Pro), or hide Linky Hub branding (Pro).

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
    public class PagesUpdateExample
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
            var apiInstance = new PagesApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var pagesUpdateRequest = new PagesUpdateRequest(); // PagesUpdateRequest | 

            try
            {
                // Change a page’s search title and description, custom CSS (Pro), or hide Linky Hub branding (Pro).
                Object result = apiInstance.PagesUpdate(pageId, pagesUpdateRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PagesApi.PagesUpdate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PagesUpdateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Change a page’s search title and description, custom CSS (Pro), or hide Linky Hub branding (Pro).
    ApiResponse<Object> response = apiInstance.PagesUpdateWithHttpInfo(pageId, pagesUpdateRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PagesApi.PagesUpdateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **pagesUpdateRequest** | [**PagesUpdateRequest**](PagesUpdateRequest.md) |  |  |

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

