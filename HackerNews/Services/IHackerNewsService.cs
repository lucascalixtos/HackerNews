using HackerNews.Models;

namespace HackerNews.Services
{
    public interface IHackerNewsService
    {
        Task<IEnumerable<HackerNewsStory>> GetBestStoriesAsync(int count);
    }
}