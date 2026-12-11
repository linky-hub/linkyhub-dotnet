# LinkyHub.Api.DefaultApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**WebhookEventRegistration**](DefaultApi.md#webhookeventregistration) | **POST** /event.registration | Delivered by Atlas as &#x60;event.registration&#x60; to apps granted events:read. |
| [**WebhookInventoryLow**](DefaultApi.md#webhookinventorylow) | **POST** /inventory.low | Delivered by Atlas as &#x60;inventory.low&#x60; to apps granted products:read. |
| [**WebhookLinkClicked**](DefaultApi.md#webhooklinkclicked) | **POST** /link.clicked | Delivered by Atlas as &#x60;link.clicked&#x60; to apps granted analytics:read. |
| [**WebhookOrderFulfilled**](DefaultApi.md#webhookorderfulfilled) | **POST** /order.fulfilled | Delivered by Atlas as &#x60;order.fulfilled&#x60; to apps granted orders:read. |
| [**WebhookOrderPaid**](DefaultApi.md#webhookorderpaid) | **POST** /order.paid | Delivered by Atlas as &#x60;order.paid&#x60; to apps granted orders:read. |
| [**WebhookOrderRefunded**](DefaultApi.md#webhookorderrefunded) | **POST** /order.refunded | Delivered by Atlas as &#x60;order.refunded&#x60; to apps granted orders:read. |
| [**WebhookProductUpdated**](DefaultApi.md#webhookproductupdated) | **POST** /product.updated | Delivered by Atlas as &#x60;product.updated&#x60; to apps granted products:read. |
| [**WebhookSubscriberCreated**](DefaultApi.md#webhooksubscribercreated) | **POST** /subscriber.created | Delivered by Atlas as &#x60;subscriber.created&#x60; to apps granted audience:read. |

<a id="webhookeventregistration"></a>
# **WebhookEventRegistration**
> void WebhookEventRegistration (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `event.registration` to apps granted events:read.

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
    public class WebhookEventRegistrationExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `event.registration` to apps granted events:read.
                apiInstance.WebhookEventRegistration(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookEventRegistration: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookEventRegistrationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `event.registration` to apps granted events:read.
    apiInstance.WebhookEventRegistrationWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookEventRegistrationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhookinventorylow"></a>
# **WebhookInventoryLow**
> void WebhookInventoryLow (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `inventory.low` to apps granted products:read.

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
    public class WebhookInventoryLowExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `inventory.low` to apps granted products:read.
                apiInstance.WebhookInventoryLow(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookInventoryLow: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookInventoryLowWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `inventory.low` to apps granted products:read.
    apiInstance.WebhookInventoryLowWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookInventoryLowWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhooklinkclicked"></a>
# **WebhookLinkClicked**
> void WebhookLinkClicked (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `link.clicked` to apps granted analytics:read.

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
    public class WebhookLinkClickedExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `link.clicked` to apps granted analytics:read.
                apiInstance.WebhookLinkClicked(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookLinkClicked: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookLinkClickedWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `link.clicked` to apps granted analytics:read.
    apiInstance.WebhookLinkClickedWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookLinkClickedWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhookorderfulfilled"></a>
# **WebhookOrderFulfilled**
> void WebhookOrderFulfilled (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `order.fulfilled` to apps granted orders:read.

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
    public class WebhookOrderFulfilledExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `order.fulfilled` to apps granted orders:read.
                apiInstance.WebhookOrderFulfilled(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookOrderFulfilled: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookOrderFulfilledWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `order.fulfilled` to apps granted orders:read.
    apiInstance.WebhookOrderFulfilledWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookOrderFulfilledWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhookorderpaid"></a>
# **WebhookOrderPaid**
> void WebhookOrderPaid (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `order.paid` to apps granted orders:read.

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
    public class WebhookOrderPaidExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `order.paid` to apps granted orders:read.
                apiInstance.WebhookOrderPaid(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookOrderPaid: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookOrderPaidWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `order.paid` to apps granted orders:read.
    apiInstance.WebhookOrderPaidWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookOrderPaidWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhookorderrefunded"></a>
# **WebhookOrderRefunded**
> void WebhookOrderRefunded (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `order.refunded` to apps granted orders:read.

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
    public class WebhookOrderRefundedExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `order.refunded` to apps granted orders:read.
                apiInstance.WebhookOrderRefunded(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookOrderRefunded: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookOrderRefundedWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `order.refunded` to apps granted orders:read.
    apiInstance.WebhookOrderRefundedWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookOrderRefundedWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhookproductupdated"></a>
# **WebhookProductUpdated**
> void WebhookProductUpdated (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `product.updated` to apps granted products:read.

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
    public class WebhookProductUpdatedExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `product.updated` to apps granted products:read.
                apiInstance.WebhookProductUpdated(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookProductUpdated: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookProductUpdatedWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `product.updated` to apps granted products:read.
    apiInstance.WebhookProductUpdatedWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookProductUpdatedWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="webhooksubscribercreated"></a>
# **WebhookSubscriberCreated**
> void WebhookSubscriberCreated (WebhookOrderPaidRequest? webhookOrderPaidRequest = null)

Delivered by Atlas as `subscriber.created` to apps granted audience:read.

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
    public class WebhookSubscriberCreatedExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://linkyhub.net/api/v3";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new DefaultApi(httpClient, config, httpClientHandler);
            var webhookOrderPaidRequest = new WebhookOrderPaidRequest?(); // WebhookOrderPaidRequest? |  (optional) 

            try
            {
                // Delivered by Atlas as `subscriber.created` to apps granted audience:read.
                apiInstance.WebhookSubscriberCreated(webhookOrderPaidRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DefaultApi.WebhookSubscriberCreated: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WebhookSubscriberCreatedWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delivered by Atlas as `subscriber.created` to apps granted audience:read.
    apiInstance.WebhookSubscriberCreatedWithHttpInfo(webhookOrderPaidRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DefaultApi.WebhookSubscriberCreatedWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookOrderPaidRequest** | [**WebhookOrderPaidRequest?**](WebhookOrderPaidRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **2XX** | Received. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

