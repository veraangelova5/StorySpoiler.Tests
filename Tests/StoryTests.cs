
using NUnit.Framework;
using RestSharp;
using StorySpoiler.Tests.DTOs;
using System.Net;
using System.Text.Json;

namespace StorySpoilerApiTests.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class StoryTests : BaseTest
    {
        public static string StoryId = string.Empty;

        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        // 1.3 CREATE STORY

        [Test, Order(1)]
        public async Task CreateStory()
        {
            var story = new StoryDTO
            {
                Title = "My Test Story",
                Description = "This is my first test story.",
                Url = ""
            };

            var request = new RestRequest(
                "/Story/Create", Method.Post);

            request.AddJsonBody(story);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            var result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions);

            Assert.That(result, Is.Not.Null);

            Assert.That(result!.StoryId,
                Is.Not.Null.And.Not.Empty);

            Assert.That(result.Msg,
                Is.EqualTo("Successfully created!"));

            StoryId = result.StoryId;
        }

        // 1.4 EDIT STORY

        [Test, Order(2)]
        public async Task EditStory()
        {
            Assert.That(StoryId, Is.Not.Empty);

            var story = new StoryDTO
            {
                Title = "Edited Test Story",
                Description = "Updated test story description.",
                Url = ""
            };

            var request = new RestRequest(
                $"/Story/Edit/{StoryId}", Method.Put);

            request.AddJsonBody(story);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            var result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions);

            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Msg,
                Is.EqualTo("Successfully edited"));
        }

        // 1.5 GET ALL STORIES

        [Test, Order(3)]
        public async Task GetAllStories()
        {
            var request = new RestRequest(
                "/Story/All", Method.Get);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            using var document =
                JsonDocument.Parse(response.Content!);

            Assert.That(
                document.RootElement.ValueKind,
                Is.EqualTo(JsonValueKind.Array));

            Assert.That(
                document.RootElement.GetArrayLength(),
                Is.GreaterThan(0));
        }

        // 1.6 DELETE CREATED STORY

        [Test, Order(4)]
        public async Task DeleteStory()
        {
            Assert.That(StoryId, Is.Not.Empty);

            var request = new RestRequest(
                $"/Story/Delete/{StoryId}", Method.Delete);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            var result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions);

            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Msg,
                Is.EqualTo("Deleted successfully!"));
        }

        // 1.7 CREATE STORY WITHOUT REQUIRED FIELDS

        [Test, Order(5)]
        public async Task CreateStoryWithoutRequiredFields()
        {
            var request = new RestRequest(
                "/Story/Create", Method.Post);

            request.AddJsonBody(new { });

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

        // 1.8 EDIT NON-EXISTING STORY

        [Test, Order(6)]
        public async Task EditNonExistingStory()
        {
            var story = new StoryDTO
            {
                Title = "Non Existing Story",
                Description = "This story does not exist.",
                Url = ""
            };

            var request = new RestRequest(
                "/Story/Edit/non-existing-story-id",
                Method.Put);

            request.AddJsonBody(story);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            var result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions);

            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Msg,
                Does.Contain("No spoilers"));
        }

        // 1.9 DELETE NON-EXISTING STORY

        [Test, Order(7)]
        public async Task DeleteNonExistingStory()
        {
            var request = new RestRequest(
                "/Story/Delete/non-existing-story-id",
                Method.Delete);

            var response = await Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Content,
                Is.Not.Null.And.Not.Empty);

            var result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions);

            Assert.That(result, Is.Not.Null);

            Assert.That(result!.Msg,
                Is.EqualTo("Unable to delete this story spoiler!"));
        }
    }
}
