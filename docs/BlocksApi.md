# LinkyHub.Api.BlocksApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**BlocksAudience**](BlocksApi.md#blocksaudience) | **PUT** /blocks/{blockId}/audience | Show a block only to some countries or devices. Empty lists show it to everyone. |
| [**BlocksConnectChat**](BlocksApi.md#blocksconnectchat) | **POST** /blocks/{blockId}/chat | Turn on a CHAT block by setting up the creator’s live chat. Replies are read in the Linky Hub dashboard. |
| [**BlocksCreate**](BlocksApi.md#blockscreate) | **POST** /pages/{pageId}/blocks | Add a block to a page, after another block or at the end. Visible as soon as the page is published. |
| [**BlocksDelete**](BlocksApi.md#blocksdelete) | **DELETE** /blocks/{blockId} | Remove a block. A product block takes its product with it. |
| [**BlocksDuplicate**](BlocksApi.md#blocksduplicate) | **POST** /blocks/{blockId}/duplicate | Copy a block, placing the copy straight after it. |
| [**BlocksMove**](BlocksApi.md#blocksmove) | **POST** /blocks/{blockId}/move | Move a block between two others. Positions are computed here; never send one. |
| [**BlocksPassword**](BlocksApi.md#blockspassword) | **PUT** /blocks/{blockId}/password | Put a password on a link block, or null to remove it. |
| [**BlocksStyle**](BlocksApi.md#blocksstyle) | **PUT** /blocks/{blockId}/style | Override one block’s look, for any block type: text, background, button, accent and border colours, radius, padding, font and an animation preset; device shows it on mobile or desktop only; responsive holds per-device settings overrides (e.g. { desktop: { layout: \&quot;grid2\&quot; } }) checked against the block’s schema. null clears it. |
| [**BlocksTypes**](BlocksApi.md#blockstypes) | **GET** /block-types | Every block type: what it is for, whether it needs Pro, whether a page can hold more than one, its settings as JSON Schema (with defaults) and the editor fields that set them. |
| [**BlocksUpdate**](BlocksApi.md#blocksupdate) | **PATCH** /blocks/{blockId} | Change a block’s settings, hide or show it, or schedule when it is visible. |

<a id="blocksaudience"></a>
# **BlocksAudience**
> Object BlocksAudience (string blockId, BlocksAudienceRequest blocksAudienceRequest, string? idempotencyKey = null)

Show a block only to some countries or devices. Empty lists show it to everyone.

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
    public class BlocksAudienceExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var blocksAudienceRequest = new BlocksAudienceRequest(); // BlocksAudienceRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Show a block only to some countries or devices. Empty lists show it to everyone.
                Object result = apiInstance.BlocksAudience(blockId, blocksAudienceRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksAudience: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksAudienceWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Show a block only to some countries or devices. Empty lists show it to everyone.
    ApiResponse<Object> response = apiInstance.BlocksAudienceWithHttpInfo(blockId, blocksAudienceRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksAudienceWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
| **blocksAudienceRequest** | [**BlocksAudienceRequest**](BlocksAudienceRequest.md) |  |  |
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

<a id="blocksconnectchat"></a>
# **BlocksConnectChat**
> Object BlocksConnectChat (string blockId, string? idempotencyKey = null)

Turn on a CHAT block by setting up the creator’s live chat. Replies are read in the Linky Hub dashboard.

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
    public class BlocksConnectChatExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Turn on a CHAT block by setting up the creator’s live chat. Replies are read in the Linky Hub dashboard.
                Object result = apiInstance.BlocksConnectChat(blockId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksConnectChat: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksConnectChatWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Turn on a CHAT block by setting up the creator’s live chat. Replies are read in the Linky Hub dashboard.
    ApiResponse<Object> response = apiInstance.BlocksConnectChatWithHttpInfo(blockId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksConnectChatWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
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

<a id="blockscreate"></a>
# **BlocksCreate**
> Object BlocksCreate (string pageId, BlocksCreateRequest blocksCreateRequest, string? idempotencyKey = null)

Add a block to a page, after another block or at the end. Visible as soon as the page is published.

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
    public class BlocksCreateExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var pageId = "pageId_example";  // string | 
            var blocksCreateRequest = new BlocksCreateRequest(); // BlocksCreateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Add a block to a page, after another block or at the end. Visible as soon as the page is published.
                Object result = apiInstance.BlocksCreate(pageId, blocksCreateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksCreate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksCreateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add a block to a page, after another block or at the end. Visible as soon as the page is published.
    ApiResponse<Object> response = apiInstance.BlocksCreateWithHttpInfo(pageId, blocksCreateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksCreateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageId** | **string** |  |  |
| **blocksCreateRequest** | [**BlocksCreateRequest**](BlocksCreateRequest.md) |  |  |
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
| **201** | Done. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |
| **0** | An error. |  * RateLimit-Limit - Requests allowed in the current window. <br>  * RateLimit-Remaining - Requests left in the current window. <br>  * RateLimit-Reset - Seconds until the window resets. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="blocksdelete"></a>
# **BlocksDelete**
> Object BlocksDelete (string blockId, string? idempotencyKey = null)

Remove a block. A product block takes its product with it.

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
    public class BlocksDeleteExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Remove a block. A product block takes its product with it.
                Object result = apiInstance.BlocksDelete(blockId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove a block. A product block takes its product with it.
    ApiResponse<Object> response = apiInstance.BlocksDeleteWithHttpInfo(blockId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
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

<a id="blocksduplicate"></a>
# **BlocksDuplicate**
> Object BlocksDuplicate (string blockId, string? idempotencyKey = null)

Copy a block, placing the copy straight after it.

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
    public class BlocksDuplicateExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Copy a block, placing the copy straight after it.
                Object result = apiInstance.BlocksDuplicate(blockId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksDuplicate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksDuplicateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Copy a block, placing the copy straight after it.
    ApiResponse<Object> response = apiInstance.BlocksDuplicateWithHttpInfo(blockId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksDuplicateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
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

<a id="blocksmove"></a>
# **BlocksMove**
> Object BlocksMove (string blockId, BlocksMoveRequest blocksMoveRequest, string? idempotencyKey = null)

Move a block between two others. Positions are computed here; never send one.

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
    public class BlocksMoveExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var blocksMoveRequest = new BlocksMoveRequest(); // BlocksMoveRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Move a block between two others. Positions are computed here; never send one.
                Object result = apiInstance.BlocksMove(blockId, blocksMoveRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksMove: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksMoveWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Move a block between two others. Positions are computed here; never send one.
    ApiResponse<Object> response = apiInstance.BlocksMoveWithHttpInfo(blockId, blocksMoveRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksMoveWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
| **blocksMoveRequest** | [**BlocksMoveRequest**](BlocksMoveRequest.md) |  |  |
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

<a id="blockspassword"></a>
# **BlocksPassword**
> Object BlocksPassword (string blockId, BlocksPasswordRequest blocksPasswordRequest, string? idempotencyKey = null)

Put a password on a link block, or null to remove it.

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
    public class BlocksPasswordExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var blocksPasswordRequest = new BlocksPasswordRequest(); // BlocksPasswordRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Put a password on a link block, or null to remove it.
                Object result = apiInstance.BlocksPassword(blockId, blocksPasswordRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksPassword: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksPasswordWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Put a password on a link block, or null to remove it.
    ApiResponse<Object> response = apiInstance.BlocksPasswordWithHttpInfo(blockId, blocksPasswordRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksPasswordWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
| **blocksPasswordRequest** | [**BlocksPasswordRequest**](BlocksPasswordRequest.md) |  |  |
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

<a id="blocksstyle"></a>
# **BlocksStyle**
> Object BlocksStyle (string blockId, BlocksStyleRequest blocksStyleRequest, string? idempotencyKey = null)

Override one block’s look, for any block type: text, background, button, accent and border colours, radius, padding, font and an animation preset; device shows it on mobile or desktop only; responsive holds per-device settings overrides (e.g. { desktop: { layout: \"grid2\" } }) checked against the block’s schema. null clears it.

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
    public class BlocksStyleExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var blocksStyleRequest = new BlocksStyleRequest(); // BlocksStyleRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Override one block’s look, for any block type: text, background, button, accent and border colours, radius, padding, font and an animation preset; device shows it on mobile or desktop only; responsive holds per-device settings overrides (e.g. { desktop: { layout: \"grid2\" } }) checked against the block’s schema. null clears it.
                Object result = apiInstance.BlocksStyle(blockId, blocksStyleRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksStyle: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksStyleWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Override one block’s look, for any block type: text, background, button, accent and border colours, radius, padding, font and an animation preset; device shows it on mobile or desktop only; responsive holds per-device settings overrides (e.g. { desktop: { layout: \"grid2\" } }) checked against the block’s schema. null clears it.
    ApiResponse<Object> response = apiInstance.BlocksStyleWithHttpInfo(blockId, blocksStyleRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksStyleWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
| **blocksStyleRequest** | [**BlocksStyleRequest**](BlocksStyleRequest.md) |  |  |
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

<a id="blockstypes"></a>
# **BlocksTypes**
> Object BlocksTypes ()

Every block type: what it is for, whether it needs Pro, whether a page can hold more than one, its settings as JSON Schema (with defaults) and the editor fields that set them.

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
    public class BlocksTypesExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);

            try
            {
                // Every block type: what it is for, whether it needs Pro, whether a page can hold more than one, its settings as JSON Schema (with defaults) and the editor fields that set them.
                Object result = apiInstance.BlocksTypes();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksTypes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksTypesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Every block type: what it is for, whether it needs Pro, whether a page can hold more than one, its settings as JSON Schema (with defaults) and the editor fields that set them.
    ApiResponse<Object> response = apiInstance.BlocksTypesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksTypesWithHttpInfo: " + e.Message);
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

<a id="blocksupdate"></a>
# **BlocksUpdate**
> Object BlocksUpdate (string blockId, BlocksUpdateRequest blocksUpdateRequest, string? idempotencyKey = null)

Change a block’s settings, hide or show it, or schedule when it is visible.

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
    public class BlocksUpdateExample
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
            var apiInstance = new BlocksApi(httpClient, config, httpClientHandler);
            var blockId = "blockId_example";  // string | 
            var blocksUpdateRequest = new BlocksUpdateRequest(); // BlocksUpdateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Change a block’s settings, hide or show it, or schedule when it is visible.
                Object result = apiInstance.BlocksUpdate(blockId, blocksUpdateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling BlocksApi.BlocksUpdate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BlocksUpdateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Change a block’s settings, hide or show it, or schedule when it is visible.
    ApiResponse<Object> response = apiInstance.BlocksUpdateWithHttpInfo(blockId, blocksUpdateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling BlocksApi.BlocksUpdateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **blockId** | **string** |  |  |
| **blocksUpdateRequest** | [**BlocksUpdateRequest**](BlocksUpdateRequest.md) |  |  |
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

