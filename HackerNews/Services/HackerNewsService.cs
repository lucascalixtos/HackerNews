using HackerNews.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace HackerNews.Services
{
    public class HackerNewsService : IHackerNewsService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HackerNewsService> _logger;
        private const string BestStoriesUrl = "https://hacker-news.firebaseio.com/v0/beststories.json";
        private const string ItemUrl = "https://hacker-news.firebaseio.com/v0/item/{0}.json";
        private const string BestStoriesCacheKey = "BestStoryIds";
        private static readonly TimeSpan StoryIdsCacheDuration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan StoryDetailsCacheDuration = TimeSpan.FromMinutes(15);

        public HackerNewsService(HttpClient httpClient, IMemoryCache cache, ILogger<HackerNewsService> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IEnumerable<HackerNewsStory>> GetBestStoriesAsync(int count)
        {
            if (count <= 0)
            {
                return Enumerable.Empty<HackerNewsStory>();
            }

            try
            {
                var storyIds = await GetBestStoryIdsAsync();
                var topStoryIds = storyIds.Take(count).ToList();
                var storyTasks = topStoryIds.Select(id => GetStoryDetailsAsync(id));
                var stories = await Task.WhenAll(storyTasks);

                return stories
                    .Where(s => s != null)
                    .OrderByDescending(s => s!.Score)
                    .Cast<HackerNewsStory>()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching best stories from Hacker News");
                throw;
            }
        }

        private async Task<List<int>> GetBestStoryIdsAsync()
        {
            if (_cache.TryGetValue(BestStoriesCacheKey, out List<int>? cachedIds) && cachedIds != null)
            {
                _logger.LogInformation("Story IDs retrieved from cache");
                return cachedIds;
            }

            _logger.LogInformation("Fetching story IDs from Hacker News API");
            var response = await _httpClient.GetAsync(BestStoriesUrl);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var storyIds = JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();

            _cache.Set(BestStoriesCacheKey, storyIds, StoryIdsCacheDuration);

            return storyIds;
        }

        private async Task<HackerNewsStory?> GetStoryDetailsAsync(int storyId)
        {
            var cacheKey = $"Story_{storyId}";

            if (_cache.TryGetValue(cacheKey, out HackerNewsStory? cachedStory) && cachedStory != null)
            {
                return cachedStory;
            }

            try
            {
                var url = string.Format(ItemUrl, storyId);
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var item = JsonSerializer.Deserialize<HackerNewsItem>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (item == null)
                {
                    return null;
                }

                var story = new HackerNewsStory
                {
                    Title = item.Title ?? string.Empty,
                    Uri = item.Url ?? string.Empty,
                    PostedBy = item.By ?? string.Empty,
                    Time = DateTimeOffset.FromUnixTimeSeconds(item.Time).UtcDateTime,
                    Score = item.Score,
                    CommentCount = item.Kids?.Length ?? 0
                };

                _cache.Set(cacheKey, story, StoryDetailsCacheDuration);

                return story;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching story details for story {StoryId}", storyId);
                return null;
            }
        }
    }
}