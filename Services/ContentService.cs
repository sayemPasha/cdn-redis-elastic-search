using Nest;
using StackExchange.Redis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ContentDeliveryApi.Data;
using ContentDeliveryApi.Models;



namespace ContentDeliveryApi.Services
{
    public class ContentService
    {
        private readonly AppDbContext _dbContext;
        private readonly IElasticClient _elasticClient;
        private readonly IDatabase _redis;

        public ContentService(AppDbContext dbContext, IElasticClient elasticClient, IConnectionMultiplexer redis)
        {
            _dbContext = dbContext;
            _elasticClient = elasticClient;
            _redis = redis.GetDatabase();
        }

        public async Task<Content> GetContentAsync(Guid id)
        {
            string cacheKey = $"content:{id}";
            string cached = await _redis.StringGetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
                return System.Text.Json.JsonSerializer.Deserialize<Content>(cached);

            var content = await _dbContext.Content.FindAsync(id);
            if (content != null)
                await _redis.StringSetAsync(cacheKey, System.Text.Json.JsonSerializer.Serialize(content), TimeSpan.FromMinutes(5));

            return content;
        }

        public async Task<Content> CreateContentAsync(Content input)
        {
            var content = new Content
            {
                Id = Guid.NewGuid(),
                Title = input.Title,
                Body = input.Body,
                Tags = input.Tags,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.Content.Add(content);
            await _dbContext.SaveChangesAsync();

            await _elasticClient.IndexDocumentAsync(content);
            await _redis.KeyDeleteAsync("content:all");
            return content;
        }

        public async Task<IReadOnlyCollection<Content>> SearchContentAsync(string query)
        {
            var response = await _elasticClient.SearchAsync<Content>(s => s
                .Index("content-index")
                .Query(q => q
                    .MultiMatch(m => m
                        .Fields(f => f.Field(p => p.Title).Field(p => p.Body))
                        .Query(query)
                    )
                )
            );
            return response.Documents;
        }

        public async Task<List<Content>> GetAllContentAsync()
        {
            string cacheKey = "content:all";
            string cached = await _redis.StringGetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
                return System.Text.Json.JsonSerializer.Deserialize<List<Content>>(cached);

            var contents = await _dbContext.Content.ToListAsync();
            if (contents.Any())
                await _redis.StringSetAsync(cacheKey, System.Text.Json.JsonSerializer.Serialize(contents), TimeSpan.FromMinutes(5));

            return contents;
        }

        // public async Task<List<Content>> GetAllContentAsync()
        // {
        //     return await _dbContext.Content.ToListAsync();
        // }
    }
}