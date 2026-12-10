# Linky Hub .NET SDK

Official .NET client for the [Linky Hub API](https://linkyhub.net/api/v3) (v3). .NET 8+.

The API classes in `LinkyHub.Api` and the models in `LinkyHub.Model` are generated from the
[OpenAPI spec](https://github.com/linky-hub/linkyhub-openapi). `LinkyHubClient` is a small
hand-written entry point that adds auth, a base URL override and retries.

## Install

```bash
dotnet add package LinkyHub
```

## Quick start

```csharp
using LinkyHub;
using LinkyHub.Api;
using LinkyHub.Model;

using var hub = new LinkyHubClient(new LinkyHubOptions
{
    ApiKey = Environment.GetEnvironmentVariable("LINKYHUB_API_KEY"), // a personal API key
});

// Who am I?
var me = await hub.Api<ProfileApi>().ProfileGetAsync();
Console.WriteLine(me.Data.Username);

// Short links
var links = hub.Api<LinksApi>();
var list = await links.LinksListAsync();
await links.LinksCreateAsync(new LinksCreateRequest(destination: "https://example.com"));
```

Every operation in the spec is a method on the API class for its tag (`OrdersApi`, `ProductsApi`, ...),
named after its `operationId` (`orders.list` becomes `OrdersList` / `OrdersListAsync`). See [docs/](docs).

### Acting for a creator (OAuth)

Apps get access tokens from Atlas (OAuth 2.1 with PKCE). Pass the creator's token instead of an API key:

```csharp
using var hub = new LinkyHubClient(new LinkyHubOptions { AccessToken = accessToken });
```

### Options

| Option | Default | |
| --- | --- | --- |
| `BaseUrl` | `https://linkyhub.net/api/v3` | |
| `MaxRetries` | `3` | `0` turns retries off |
| `InnerHandler` | `HttpClientHandler` | for proxies or tests |

Retries: `429` is retried after `Retry-After`; `5xx` is retried with exponential backoff for
`GET`, `HEAD`, `PUT`, `DELETE` and for any request carrying an `Idempotency-Key` header.

### Errors

A non-2xx answer throws `LinkyHub.Client.ApiException`. `ErrorCode` is the HTTP status and
`ErrorContent` holds `{"error": "...", "message": "..."}`; branch on `error`
(`insufficient_scope`, `not_found`, `rate_limited`, ...).

## Webhooks

Verify webhook deliveries with [linkyhub-webhooks-dotnet](https://github.com/linky-hub/linkyhub-webhooks-dotnet).

## Regenerating

```bash
./scripts/regenerate.sh   # needs Node and a JDK; fetches the latest spec, regenerates Api/, Client/, Model/ and docs/
dotnet test
```

## License

MIT
