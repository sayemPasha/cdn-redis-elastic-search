using ContentDeliveryApi.Models;
using ContentDeliveryApi.Services;

namespace ContentDeliveryApi.GraphQL
{
    public class Mutation
    {
        public async Task<Content> CreateContent([Service] ContentService service, Content input)
            => await service.CreateContentAsync(input);
    }
}