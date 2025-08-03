using ContentDeliveryApi.Services;
using ContentDeliveryApi.Models;


namespace ContentDeliveryApi.GraphQL
{
    public class Query
    {
        public async Task<Content> GetContent([Service] ContentService service, Guid id)
            => await service.GetContentAsync(id);

        public async Task<List<Content>> GetAllContent([Service] ContentService service)
            => await service.GetAllContentAsync();

        public async Task<List<Content>> SearchContent([Service] ContentService service, string query)
            => (await service.SearchContentAsync(query)).ToList();
    }
}