// using Nest;
// using StackExchange.Redis;
// using Microsoft.EntityFrameworkCore;
// using system;
// using System.Linq;
// using System.Threading.Tasks;

// namespace ContentDeliveryApi.Services
// {
//     public class ContentService
//     {
//         private readonly AppDbContext _dbContext;
//         private readonly IElasticClient _elasticClient;
//         private readonly IDatabase _redis;

//         public ContentService(
//             AppDbContext appDbContext,
//             IElasticClient elasticClient,
//             IConnectionMultiplexer redis
//         )
//         {
//             _dbContext = _dbContext;
//             _elasticClient = elasticClient;
//             _redis = redis.GetDatabase();

//         }

//         public async Task<ContentDeliveryApi> GetContentAsync(Guid id)
//         {
//             string cacheKey = $"content:{id}";
//             string cached = await _ redis.StringGetAsync(cacheKey);
//             if (!string.IsNullOrEmpty(cached)) {
//                 return System.Text.Json.JsonSerializer.Deserialize<ContentDeliveryApi>(cached);
//             }

//             var content = await _dbContext.Content.FindAsync(id);
//             if (content != null) {
//                 await _redis.StringSetAsync(cacheKey, System.Text.Json.JsonSerializer(content), TimeSpan.FromMinutes(5));
//                 return content;
//             }

//         }

//         public async Task<ContentDeliveryApi> CreateContentAsync(ContentDeliveryApi input)
//         {
//             var content = new Content
//             {
//                 Id = Guid.NewGuid(),
//                 Title = input.Title,
//                 Body = input.Body,
//                 Tags = input.tags,
//                 CreatedAt = DateTime.UtcNow
//             };

//             _dbContext.Content.Add(content);
//             await _dbContext.SaveChangesAsync();
//             await _elasticClient.IndexDocumentAsync(content);
//             return content;
//         }

//         public async Task<IReadOnlyCollection<ContentDeliveryApi>> SearchContentAsync(string query)
//         {
//             var response = await _elasticClient.SearchAsync<ContentDeliveryApi>(s => s
//                 .Index("content-index")
//                 .Query(q => q
//                     .MultiMatch(m => m
//                         .Fields(f => f.Field(p => p.Title).Field(p => p.Body))
//                         .Query(query)
//                     )
//                 )
//             );
//             return response.Documents;
//         }
//     }
// }