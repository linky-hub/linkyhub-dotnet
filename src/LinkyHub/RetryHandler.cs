using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LinkyHub
{
    /// <summary>Retries 429 (after Retry-After) and 5xx (when repeating the request is safe).</summary>
    public sealed class RetryHandler : DelegatingHandler
    {
        private readonly int _maxRetries;

        public RetryHandler(int maxRetries) => _maxRetries = maxRetries;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            for (var attempt = 0; ; attempt++)
            {
                var response = await base.SendAsync(request, ct).ConfigureAwait(false);
                var wait = RetryDelay((int)response.StatusCode, request.Method.Method,
                    request.Headers.Contains("Idempotency-Key"),
                    response.Headers.RetryAfter?.Delta, attempt, _maxRetries);
                if (wait == null) return response;
                response.Dispose();
                await Task.Delay(wait.Value, ct).ConfigureAwait(false);
            }
        }

        /// <summary>How long to wait before retry <paramref name="attempt"/> (0-based), or null to give up.</summary>
        public static TimeSpan? RetryDelay(int status, string method, bool hasIdempotencyKey, TimeSpan? retryAfter, int attempt, int maxRetries)
        {
            if (attempt >= maxRetries) return null;
            var idempotent = method is "GET" or "HEAD" or "OPTIONS" or "PUT" or "DELETE";
            if (!(status == 429 || (status >= 500 && (idempotent || hasIdempotencyKey)))) return null;
            if (retryAfter is { } ra && ra >= TimeSpan.Zero) return ra > TimeSpan.FromSeconds(60) ? TimeSpan.FromSeconds(60) : ra;
            return TimeSpan.FromMilliseconds(Math.Min(500L << attempt, 8000L));
        }
    }
}
