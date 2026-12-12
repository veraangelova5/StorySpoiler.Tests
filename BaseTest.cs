
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace StorySpoilerApiTests
{
    public class BaseTest
    {
        protected static RestClient Client;
        protected static string Token = string.Empty;

        [OneTimeSetUp]
        public async Task SetUp()
        {
            var options = new RestClientOptions(
                "http://144.91.123.158:100/api");

            using var authClient = new RestClient(options);

            var request = new RestRequest(
                "/User/Authentication", Method.Post);

            request.AddJsonBody(new
            {
                userName = "Vera1234",
                password = "123456"
            });

            var response =
                await authClient.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            using var document =
                JsonDocument.Parse(response.Content!);

            Token = document.RootElement
                .GetProperty("accessToken")
                .GetString() ?? string.Empty;

            Assert.That(Token,
                Is.Not.Null.And.Not.Empty);

            Client = new RestClient(
                new RestClientOptions(
                    "http://144.91.123.158:100/api")
                {
                    Authenticator =
                        new JwtAuthenticator(Token)
                });
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            Client?.Dispose();
        }
    }
}
