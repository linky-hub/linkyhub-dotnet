# LinkyHub.Api.OrdersApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**OrdersFulfil**](OrdersApi.md#ordersfulfil) | **POST** /orders/{orderId}/fulfil | Mark a paid order fulfilled (shipped), with optional tracking. Calling it again replaces the tracking. |
| [**OrdersGet**](OrdersApi.md#ordersget) | **GET** /orders/{orderId} | One order. Buyer details only with orders:read_customer. |
| [**OrdersGrantDownloads**](OrdersApi.md#ordersgrantdownloads) | **POST** /orders/{orderId}/grant-downloads | Give a buyer more downloads and a fresh 30-day window. |
| [**OrdersList**](OrdersApi.md#orderslist) | **GET** /orders | Sales, newest first. Buyer details only with orders:read_customer. Paginated. |
| [**OrdersRefund**](OrdersApi.md#ordersrefund) | **POST** /orders/{orderId}/refunds | Refund an order in full or in part, on the creator’s own payment account. Requires an Idempotency-Key header; repeating it returns the first refund instead of refunding again. |
| [**OrdersRefunds**](OrdersApi.md#ordersrefunds) | **GET** /orders/{orderId}/refunds | Refunds issued against an order. |
| [**OrdersResendReceipt**](OrdersApi.md#ordersresendreceipt) | **POST** /orders/{orderId}/resend-receipt | Email the buyer their receipt again. |

<a id="ordersfulfil"></a>
# **OrdersFulfil**
> Object OrdersFulfil (string orderId, OrdersFulfilRequest ordersFulfilRequest, string? idempotencyKey = null)

Mark a paid order fulfilled (shipped), with optional tracking. Calling it again replaces the tracking.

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
    public class OrdersFulfilExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 
            var ordersFulfilRequest = new OrdersFulfilRequest(); // OrdersFulfilRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Mark a paid order fulfilled (shipped), with optional tracking. Calling it again replaces the tracking.
                Object result = apiInstance.OrdersFulfil(orderId, ordersFulfilRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersFulfil: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersFulfilWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Mark a paid order fulfilled (shipped), with optional tracking. Calling it again replaces the tracking.
    ApiResponse<Object> response = apiInstance.OrdersFulfilWithHttpInfo(orderId, ordersFulfilRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersFulfilWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |
| **ordersFulfilRequest** | [**OrdersFulfilRequest**](OrdersFulfilRequest.md) |  |  |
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

<a id="ordersget"></a>
# **OrdersGet**
> Object OrdersGet (string orderId)

One order. Buyer details only with orders:read_customer.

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
    public class OrdersGetExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 

            try
            {
                // One order. Buyer details only with orders:read_customer.
                Object result = apiInstance.OrdersGet(orderId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // One order. Buyer details only with orders:read_customer.
    ApiResponse<Object> response = apiInstance.OrdersGetWithHttpInfo(orderId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |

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

<a id="ordersgrantdownloads"></a>
# **OrdersGrantDownloads**
> Object OrdersGrantDownloads (string orderId, OrdersGrantDownloadsRequest ordersGrantDownloadsRequest, string? idempotencyKey = null)

Give a buyer more downloads and a fresh 30-day window.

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
    public class OrdersGrantDownloadsExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 
            var ordersGrantDownloadsRequest = new OrdersGrantDownloadsRequest(); // OrdersGrantDownloadsRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Give a buyer more downloads and a fresh 30-day window.
                Object result = apiInstance.OrdersGrantDownloads(orderId, ordersGrantDownloadsRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersGrantDownloads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersGrantDownloadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Give a buyer more downloads and a fresh 30-day window.
    ApiResponse<Object> response = apiInstance.OrdersGrantDownloadsWithHttpInfo(orderId, ordersGrantDownloadsRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersGrantDownloadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |
| **ordersGrantDownloadsRequest** | [**OrdersGrantDownloadsRequest**](OrdersGrantDownloadsRequest.md) |  |  |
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

<a id="orderslist"></a>
# **OrdersList**
> PagesList200Response OrdersList (string? status = null, string? productId = null, DateTime? since = null, DateTime? updatedSince = null, int? limit = null, string? cursor = null)

Sales, newest first. Buyer details only with orders:read_customer. Paginated.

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
    public class OrdersListExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var status = "PENDING";  // string? |  (optional) 
            var productId = "productId_example";  // string? |  (optional) 
            var since = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? |  (optional) 
            var updatedSince = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? |  (optional) 
            var limit = 56;  // int? |  (optional) 
            var cursor = "cursor_example";  // string? |  (optional) 

            try
            {
                // Sales, newest first. Buyer details only with orders:read_customer. Paginated.
                PagesList200Response result = apiInstance.OrdersList(status, productId, since, updatedSince, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersList: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersListWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Sales, newest first. Buyer details only with orders:read_customer. Paginated.
    ApiResponse<PagesList200Response> response = apiInstance.OrdersListWithHttpInfo(status, productId, since, updatedSince, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersListWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **status** | **string?** |  | [optional]  |
| **productId** | **string?** |  | [optional]  |
| **since** | **DateTime?** |  | [optional]  |
| **updatedSince** | **DateTime?** |  | [optional]  |
| **limit** | **int?** |  | [optional]  |
| **cursor** | **string?** |  | [optional]  |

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

<a id="ordersrefund"></a>
# **OrdersRefund**
> Object OrdersRefund (string orderId, string idempotencyKey, OrdersRefundRequest ordersRefundRequest)

Refund an order in full or in part, on the creator’s own payment account. Requires an Idempotency-Key header; repeating it returns the first refund instead of refunding again.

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
    public class OrdersRefundExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string | 
            var ordersRefundRequest = new OrdersRefundRequest(); // OrdersRefundRequest | 

            try
            {
                // Refund an order in full or in part, on the creator’s own payment account. Requires an Idempotency-Key header; repeating it returns the first refund instead of refunding again.
                Object result = apiInstance.OrdersRefund(orderId, idempotencyKey, ordersRefundRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersRefund: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersRefundWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Refund an order in full or in part, on the creator’s own payment account. Requires an Idempotency-Key header; repeating it returns the first refund instead of refunding again.
    ApiResponse<Object> response = apiInstance.OrdersRefundWithHttpInfo(orderId, idempotencyKey, ordersRefundRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersRefundWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |
| **idempotencyKey** | **string** |  |  |
| **ordersRefundRequest** | [**OrdersRefundRequest**](OrdersRefundRequest.md) |  |  |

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

<a id="ordersrefunds"></a>
# **OrdersRefunds**
> Object OrdersRefunds (string orderId)

Refunds issued against an order.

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
    public class OrdersRefundsExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 

            try
            {
                // Refunds issued against an order.
                Object result = apiInstance.OrdersRefunds(orderId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersRefunds: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersRefundsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Refunds issued against an order.
    ApiResponse<Object> response = apiInstance.OrdersRefundsWithHttpInfo(orderId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersRefundsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |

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

<a id="ordersresendreceipt"></a>
# **OrdersResendReceipt**
> Object OrdersResendReceipt (string orderId, string? idempotencyKey = null)

Email the buyer their receipt again.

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
    public class OrdersResendReceiptExample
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
            var apiInstance = new OrdersApi(httpClient, config, httpClientHandler);
            var orderId = "orderId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Email the buyer their receipt again.
                Object result = apiInstance.OrdersResendReceipt(orderId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OrdersApi.OrdersResendReceipt: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the OrdersResendReceiptWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Email the buyer their receipt again.
    ApiResponse<Object> response = apiInstance.OrdersResendReceiptWithHttpInfo(orderId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OrdersApi.OrdersResendReceiptWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **orderId** | **string** |  |  |
| **idempotencyKey** | **string?** | A unique key per action (a UUID). A retry with the same key returns the first response (header &#x60;idempotent-replayed: true&#x60;) instead of running again; with a different request, a 409. Kept 24 hours. | [optional]  |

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

