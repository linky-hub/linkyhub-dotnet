using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LinkyHub.Api;
using Xunit;

namespace LinkyHub.Tests
{
    public class ClientTests
    {
        private sealed class Stub : HttpMessageHandler
        {
            public readonly List<HttpRequestMessage> Requests = new();
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                Requests.Add(request);
                var res = Requests.Count == 1
                    ? new HttpResponseMessage((HttpStatusCode)429) { Content = new StringContent("{\"error\":\"rate_limited\",\"message\":\"x\"}") }
                    : new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("{\"data\":{\"id\":\"user_1\",\"username\":\"ana\",\"displayName\":null,\"avatarUrl\":null,\"url\":null},\"id\":\"user_1\"}", Encoding.UTF8, "application/json"),
                    };
                if (Requests.Count == 1) res.Headers.Add("Retry-After", "0");
                return Task.FromResult(res);
            }
        }

        [Fact]
        public async Task SendsTokenAndRetries429()
        {
            var stub = new Stub();
            using var hub = new LinkyHubClient(new LinkyHubOptions { ApiKey = "lh_test", BaseUrl = "https://api.test/api/v3/", InnerHandler = stub });
            var me = await hub.Api<ProfileApi>().ProfileGetAsync();
            Assert.Equal("user_1", me.Data.Id);
            Assert.Equal(2, stub.Requests.Count);
            Assert.Equal("https://api.test/api/v3/me", stub.Requests[1].RequestUri!.ToString());
            Assert.Equal("Bearer lh_test", stub.Requests[1].Headers.Authorization!.ToString());
        }

        [Fact]
        public void RetryDelayRules()
        {
            Assert.Equal(TimeSpan.FromSeconds(2), RetryHandler.RetryDelay(429, "POST", false, TimeSpan.FromSeconds(2), 0, 3));
            Assert.Equal(TimeSpan.FromSeconds(1), RetryHandler.RetryDelay(503, "GET", false, null, 1, 3));
            Assert.Null(RetryHandler.RetryDelay(503, "POST", false, null, 0, 3));
            Assert.NotNull(RetryHandler.RetryDelay(503, "POST", true, null, 0, 3));
            Assert.Null(RetryHandler.RetryDelay(429, "GET", false, null, 3, 3));
            Assert.Null(RetryHandler.RetryDelay(404, "GET", false, null, 0, 3));
            Assert.Equal(TimeSpan.FromSeconds(60), RetryHandler.RetryDelay(429, "GET", false, TimeSpan.FromHours(1), 0, 3));
        }
    }
}
