using System;
using System.Net.Http;
using LinkyHub.Client;

namespace LinkyHub
{
    /// <summary>Options for <see cref="LinkyHubClient"/>.</summary>
    public sealed class LinkyHubOptions
    {
        /// <summary>A personal API key (Dashboard, Developers, API keys).</summary>
        public string? ApiKey { get; set; }

        /// <summary>An OAuth access token from Atlas. Used when <see cref="ApiKey"/> is not set.</summary>
        public string? AccessToken { get; set; }

        /// <summary>Defaults to https://linkyhub.net/api/v3.</summary>
        public string BaseUrl { get; set; } = LinkyHubClient.DefaultBaseUrl;

        /// <summary>Retries on 429 and 5xx; 0 turns retries off. Default 3.</summary>
        public int MaxRetries { get; set; } = 3;

        /// <summary>Optional inner handler, e.g. for tests or a proxy.</summary>
        public HttpMessageHandler? InnerHandler { get; set; }
    }

    /// <summary>
    /// Entry point to the Linky Hub API: <c>new LinkyHubClient(new LinkyHubOptions { ApiKey = key }).Api&lt;LinksApi&gt;()</c>.
    /// </summary>
    public sealed class LinkyHubClient : IDisposable
    {
        public const string DefaultBaseUrl = "https://linkyhub.net/api/v3";

        private readonly HttpClient _http;

        /// <summary>The generated client configuration (base path, headers).</summary>
        public Configuration Configuration { get; }

        public LinkyHubClient(LinkyHubOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            var token = options.ApiKey ?? options.AccessToken
                ?? throw new ArgumentException("ApiKey or AccessToken is required", nameof(options));
            var retry = new RetryHandler(options.MaxRetries) { InnerHandler = options.InnerHandler ?? new HttpClientHandler() };
            _http = new HttpClient(retry);
            Configuration = new Configuration
            {
                BasePath = options.BaseUrl.TrimEnd('/'),
                AccessToken = token,
                UserAgent = "linkyhub-dotnet",
            };
        }

        /// <summary>Creates any generated API class on this client, e.g. <c>Api&lt;OrdersApi&gt;()</c>.</summary>
        public T Api<T>() where T : IApiAccessor =>
            (T)Activator.CreateInstance(typeof(T), _http, Configuration, null)!;

        public void Dispose() => _http.Dispose();
    }
}
