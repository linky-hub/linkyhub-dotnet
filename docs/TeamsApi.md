# LinkyHub.Api.TeamsApi

All URIs are relative to *https://linkyhub.net/api/v3*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**TeamsBrandingGet**](TeamsApi.md#teamsbrandingget) | **GET** /teams/{teamId}/branding | A team’s brand kit: logo and colours. |
| [**TeamsBrandingUpdate**](TeamsApi.md#teamsbrandingupdate) | **PUT** /teams/{teamId}/branding | Set the logo and colours. Colours replace the whole set; anything but #rgb or #rrggbb is dropped. |
| [**TeamsCreate**](TeamsApi.md#teamscreate) | **POST** /teams | Create a team, owned by the creator (Business). |
| [**TeamsDelete**](TeamsApi.md#teamsdelete) | **DELETE** /teams/{teamId} | Delete a team. Its profiles survive, detached from it. |
| [**TeamsGet**](TeamsApi.md#teamsget) | **GET** /teams/{teamId} | A team’s members and pending invites. |
| [**TeamsInvitesCreate**](TeamsApi.md#teamsinvitescreate) | **POST** /teams/{teamId}/invites | Invite someone to a team. |
| [**TeamsInvitesDelete**](TeamsApi.md#teamsinvitesdelete) | **DELETE** /teams/{teamId}/invites/{inviteId} | Withdraw a pending invite. |
| [**TeamsList**](TeamsApi.md#teamslist) | **GET** /teams | Teams the creator belongs to, and their role in each. |
| [**TeamsMembersDelete**](TeamsApi.md#teamsmembersdelete) | **DELETE** /teams/{teamId}/members/{memberUserId} | Remove a member from a team. |
| [**TeamsMembersUpdate**](TeamsApi.md#teamsmembersupdate) | **PATCH** /teams/{teamId}/members/{memberUserId} | Change a member’s role. |
| [**TeamsProfilesCreate**](TeamsApi.md#teamsprofilescreate) | **POST** /teams/{teamId}/profiles | Add a profile to a team, under a new username, as a draft page. |
| [**TeamsProfilesList**](TeamsApi.md#teamsprofileslist) | **GET** /teams/{teamId}/profiles | The extra profiles a team publishes. |
| [**TeamsUpdate**](TeamsApi.md#teamsupdate) | **PATCH** /teams/{teamId} | Rename a team. |

<a id="teamsbrandingget"></a>
# **TeamsBrandingGet**
> Object TeamsBrandingGet (string teamId)

A team’s brand kit: logo and colours.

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
    public class TeamsBrandingGetExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 

            try
            {
                // A team’s brand kit: logo and colours.
                Object result = apiInstance.TeamsBrandingGet(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsBrandingGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsBrandingGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // A team’s brand kit: logo and colours.
    ApiResponse<Object> response = apiInstance.TeamsBrandingGetWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsBrandingGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |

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

<a id="teamsbrandingupdate"></a>
# **TeamsBrandingUpdate**
> Object TeamsBrandingUpdate (string teamId, TeamsBrandingUpdateRequest teamsBrandingUpdateRequest, string? idempotencyKey = null)

Set the logo and colours. Colours replace the whole set; anything but #rgb or #rrggbb is dropped.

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
    public class TeamsBrandingUpdateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var teamsBrandingUpdateRequest = new TeamsBrandingUpdateRequest(); // TeamsBrandingUpdateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Set the logo and colours. Colours replace the whole set; anything but #rgb or #rrggbb is dropped.
                Object result = apiInstance.TeamsBrandingUpdate(teamId, teamsBrandingUpdateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsBrandingUpdate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsBrandingUpdateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set the logo and colours. Colours replace the whole set; anything but #rgb or #rrggbb is dropped.
    ApiResponse<Object> response = apiInstance.TeamsBrandingUpdateWithHttpInfo(teamId, teamsBrandingUpdateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsBrandingUpdateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **teamsBrandingUpdateRequest** | [**TeamsBrandingUpdateRequest**](TeamsBrandingUpdateRequest.md) |  |  |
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

<a id="teamscreate"></a>
# **TeamsCreate**
> Object TeamsCreate (TeamsCreateRequest teamsCreateRequest, string? idempotencyKey = null)

Create a team, owned by the creator (Business).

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
    public class TeamsCreateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamsCreateRequest = new TeamsCreateRequest(); // TeamsCreateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Create a team, owned by the creator (Business).
                Object result = apiInstance.TeamsCreate(teamsCreateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsCreate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsCreateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a team, owned by the creator (Business).
    ApiResponse<Object> response = apiInstance.TeamsCreateWithHttpInfo(teamsCreateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsCreateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamsCreateRequest** | [**TeamsCreateRequest**](TeamsCreateRequest.md) |  |  |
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

<a id="teamsdelete"></a>
# **TeamsDelete**
> Object TeamsDelete (string teamId, string? idempotencyKey = null)

Delete a team. Its profiles survive, detached from it.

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
    public class TeamsDeleteExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Delete a team. Its profiles survive, detached from it.
                Object result = apiInstance.TeamsDelete(teamId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a team. Its profiles survive, detached from it.
    ApiResponse<Object> response = apiInstance.TeamsDeleteWithHttpInfo(teamId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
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

<a id="teamsget"></a>
# **TeamsGet**
> Object TeamsGet (string teamId)

A team’s members and pending invites.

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
    public class TeamsGetExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 

            try
            {
                // A team’s members and pending invites.
                Object result = apiInstance.TeamsGet(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // A team’s members and pending invites.
    ApiResponse<Object> response = apiInstance.TeamsGetWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |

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

<a id="teamsinvitescreate"></a>
# **TeamsInvitesCreate**
> Object TeamsInvitesCreate (string teamId, TeamsInvitesCreateRequest teamsInvitesCreateRequest, string? idempotencyKey = null)

Invite someone to a team.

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
    public class TeamsInvitesCreateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var teamsInvitesCreateRequest = new TeamsInvitesCreateRequest(); // TeamsInvitesCreateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Invite someone to a team.
                Object result = apiInstance.TeamsInvitesCreate(teamId, teamsInvitesCreateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsInvitesCreate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsInvitesCreateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Invite someone to a team.
    ApiResponse<Object> response = apiInstance.TeamsInvitesCreateWithHttpInfo(teamId, teamsInvitesCreateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsInvitesCreateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **teamsInvitesCreateRequest** | [**TeamsInvitesCreateRequest**](TeamsInvitesCreateRequest.md) |  |  |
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

<a id="teamsinvitesdelete"></a>
# **TeamsInvitesDelete**
> Object TeamsInvitesDelete (string teamId, string inviteId, string? idempotencyKey = null)

Withdraw a pending invite.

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
    public class TeamsInvitesDeleteExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var inviteId = "inviteId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Withdraw a pending invite.
                Object result = apiInstance.TeamsInvitesDelete(teamId, inviteId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsInvitesDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsInvitesDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Withdraw a pending invite.
    ApiResponse<Object> response = apiInstance.TeamsInvitesDeleteWithHttpInfo(teamId, inviteId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsInvitesDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **inviteId** | **string** |  |  |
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

<a id="teamslist"></a>
# **TeamsList**
> PagesList200Response TeamsList ()

Teams the creator belongs to, and their role in each.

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
    public class TeamsListExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);

            try
            {
                // Teams the creator belongs to, and their role in each.
                PagesList200Response result = apiInstance.TeamsList();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsList: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsListWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Teams the creator belongs to, and their role in each.
    ApiResponse<PagesList200Response> response = apiInstance.TeamsListWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsListWithHttpInfo: " + e.Message);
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

<a id="teamsmembersdelete"></a>
# **TeamsMembersDelete**
> Object TeamsMembersDelete (string teamId, string memberUserId, string? idempotencyKey = null)

Remove a member from a team.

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
    public class TeamsMembersDeleteExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var memberUserId = "memberUserId_example";  // string | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Remove a member from a team.
                Object result = apiInstance.TeamsMembersDelete(teamId, memberUserId, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsMembersDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsMembersDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Remove a member from a team.
    ApiResponse<Object> response = apiInstance.TeamsMembersDeleteWithHttpInfo(teamId, memberUserId, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsMembersDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **memberUserId** | **string** |  |  |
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

<a id="teamsmembersupdate"></a>
# **TeamsMembersUpdate**
> Object TeamsMembersUpdate (string teamId, string memberUserId, TeamsMembersUpdateRequest teamsMembersUpdateRequest, string? idempotencyKey = null)

Change a member’s role.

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
    public class TeamsMembersUpdateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var memberUserId = "memberUserId_example";  // string | 
            var teamsMembersUpdateRequest = new TeamsMembersUpdateRequest(); // TeamsMembersUpdateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Change a member’s role.
                Object result = apiInstance.TeamsMembersUpdate(teamId, memberUserId, teamsMembersUpdateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsMembersUpdate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsMembersUpdateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Change a member’s role.
    ApiResponse<Object> response = apiInstance.TeamsMembersUpdateWithHttpInfo(teamId, memberUserId, teamsMembersUpdateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsMembersUpdateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **memberUserId** | **string** |  |  |
| **teamsMembersUpdateRequest** | [**TeamsMembersUpdateRequest**](TeamsMembersUpdateRequest.md) |  |  |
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

<a id="teamsprofilescreate"></a>
# **TeamsProfilesCreate**
> Object TeamsProfilesCreate (string teamId, TeamsProfilesCreateRequest teamsProfilesCreateRequest, string? idempotencyKey = null)

Add a profile to a team, under a new username, as a draft page.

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
    public class TeamsProfilesCreateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var teamsProfilesCreateRequest = new TeamsProfilesCreateRequest(); // TeamsProfilesCreateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Add a profile to a team, under a new username, as a draft page.
                Object result = apiInstance.TeamsProfilesCreate(teamId, teamsProfilesCreateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsProfilesCreate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsProfilesCreateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add a profile to a team, under a new username, as a draft page.
    ApiResponse<Object> response = apiInstance.TeamsProfilesCreateWithHttpInfo(teamId, teamsProfilesCreateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsProfilesCreateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **teamsProfilesCreateRequest** | [**TeamsProfilesCreateRequest**](TeamsProfilesCreateRequest.md) |  |  |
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

<a id="teamsprofileslist"></a>
# **TeamsProfilesList**
> PagesList200Response TeamsProfilesList (string teamId)

The extra profiles a team publishes.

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
    public class TeamsProfilesListExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 

            try
            {
                // The extra profiles a team publishes.
                PagesList200Response result = apiInstance.TeamsProfilesList(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsProfilesList: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsProfilesListWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // The extra profiles a team publishes.
    ApiResponse<PagesList200Response> response = apiInstance.TeamsProfilesListWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsProfilesListWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |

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

<a id="teamsupdate"></a>
# **TeamsUpdate**
> Object TeamsUpdate (string teamId, TeamsCreateRequest teamsCreateRequest, string? idempotencyKey = null)

Rename a team.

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
    public class TeamsUpdateExample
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
            var apiInstance = new TeamsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | 
            var teamsCreateRequest = new TeamsCreateRequest(); // TeamsCreateRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | A unique key per action (a UUID). A retry with the same key returns the first response (header `idempotent-replayed: true`) instead of running again; with a different request, a 409. Kept 24 hours. (optional) 

            try
            {
                // Rename a team.
                Object result = apiInstance.TeamsUpdate(teamId, teamsCreateRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TeamsApi.TeamsUpdate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TeamsUpdateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Rename a team.
    ApiResponse<Object> response = apiInstance.TeamsUpdateWithHttpInfo(teamId, teamsCreateRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TeamsApi.TeamsUpdateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** |  |  |
| **teamsCreateRequest** | [**TeamsCreateRequest**](TeamsCreateRequest.md) |  |  |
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

