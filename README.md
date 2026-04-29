# Hacker News API

A RESTful API built with ASP.NET Core 9 that retrieves and caches the best stories from Hacker News, sorted by score.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## How to Run

### Using Visual Studio 2022

1. Open `HackerNews.sln`
2. Press `F5` or click "Run"
3. API starts at `https://localhost:5001`

### Using .NET CLI

cd HackerNews dotnet restore dotnet run

## API Usage

### Endpoint

GET /api/stories/best/{n}

Returns the top N stories (1-500) from Hacker News, sorted by score descending.

### Example

curl https://localhost:5001/api/stories/best/10

### Response Format

 { "title": "A uBlock Origin update was rejected from the Chrome Web Store", "uri": "https://github.com/uBlockOrigin/uBlock-issues/issues/745", "postedBy": "ismaildonmez", "time": "2019-10-12T13:43:01+00:00", "score": 1716, "commentCount": 572 } ]

## Architecture

### Caching Strategy

- **Story IDs**: Cached for 5 minutes
- **Story Details**: Cached for 15 minutes
- Parallel processing for multiple story fetches
- In-memory caching with `IMemoryCache`

### Components

- `StoriesController` - REST endpoint
- `HackerNewsService` - Business logic and API integration
- `HackerNewsStory` - Response model
- `HackerNewsItem` - External API model

## Assumptions and Enhancements

### Current Implementation

- Uses in-memory caching suitable for single-instance deployment
- Handles concurrent requests efficiently
- Validates input parameters (n between 1-500)
- Graceful error handling with appropriate HTTP status codes

### Potential Enhancements

**Infrastructure:**
- Replace `IMemoryCache` with distributed cache (Redis) for multi-instance scalability
- Add Docker support for containerized deployment
- Implement health checks for monitoring

**Reliability:**
- Add retry policies and circuit breakers using Polly
- Implement rate limiting to protect the service
- Add request throttling for external API calls

**Testing:**
- Unit tests with mocked dependencies
- Integration tests using WebApplicationFactory
- Load testing to validate performance under high traffic

**Observability:**
- Structured logging with Serilog
- Custom metrics (cache hit ratio, response times)
- Distributed tracing with correlation IDs

**Features:**
- API versioning for backward compatibility
- Response compression (Brotli/Gzip)
- Background cache warming with `IHostedService`
- Enhanced Swagger documentation with examples
