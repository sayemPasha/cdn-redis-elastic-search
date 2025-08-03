## Step 1: Initialize .NET project
1. Create project
```sh
dotnet new webapi -n ContentDeliveryApi
cd ContentDeliveryApi
```

 Initialize git
```sh
git init
git add .
git commit -m "Initial project setup"
```

2. Install Nuget packages
```sh
dotnet add package HotChocolate.AspNetCore --version 13.9.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.4
dotnet add package NEST --version 7.17.5
dotnet add package StackExchange.Redis --version 2.7.33
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.4
dotnet add package xunit --version 2.5.3
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.4
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.4

```

3. Setup project structure
- Create folders (Models, Services, GraphQL, Data)
- Add a content model in Models/Content.cs
```cs
using System;
using System.ComponentModel.DataAnnotations;

namespace ContentDeliveryApi.Models
{
    public class Content
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Body { get; set; }
        public string[] Tags { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
```

## Step 2: Configure PostgreSQL

1. Run Postgres db server locally using docker `docker compose up -d`
```yml
version: '3.8'
services:
  postgres:
    image: postgres:15
    environment:
      POSTGRES_DB: content_delivery
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: your_password
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 10s
      timeout: 5s
      retries: 5
volumes:
  postgres_data:

```
Test connection
```
psql -h localhost -p 5432 -U postgres -d content_delivery
```
2. Configure entity framework core in `Data/AppDbContext.cs`
```cs
using Microsoft.EntityFrameworkCore;
using ContentDeliveryApi.Models;

namespace ContentDeliveryApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Content> Content { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
```

3. Update `appsettings.json` with the PostgreSQL connection string:
```cs
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=content_delivery;Username=postgres;Password=password"
  }
}
```

4. Add ef core to the `Program.cs`
```cs
using ContentDeliveryApi.Data;
using Microsoft.EntityFrameworkCore;
//... existing code 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

5. Run migration
Install ef core tools
```sh
dotnet tool install --global dotnet-ef
```

Create and apply migration
```sh
dotnet ef migrations add InitialCreate
dotnet ef database update
```

To check whether the migration is successful 
You will see `Migrations` folder in root director

If you don't see one, then run 
```sh
psql -h localhost -U postgres -p 5432 -d content_delivery -c "\d \"Content\""
```

If you get:
Did not find any relation named "Content".
then the migration didn't go as planned

6. Seed database
Run following sql script to seed the database
```sh
psql -h localhost -U postgres -d content_delivery -f Data/seed-content.sql
```

```sql
-- Seed script for Content table in content_delivery database
-- Assumes table structure: Id (uuid), Title (varchar), Body (text), Tags (varchar[]), CreatedAt (timestamp with time zone)

INSERT INTO public."Content" ("Id", "Title", "Body", "Tags", "CreatedAt")
VALUES
  (gen_random_uuid(), 'Welcome to Our Blog', 'This is the first post on our new content platform.', ARRAY['welcome', 'intro', 'blog'], '2025-08-03 16:00:00+00'),
  (gen_random_uuid(), 'GraphQL API Overview', 'Learn about the power of GraphQL for content delivery.', ARRAY['graphql', 'api', 'tech'], '2025-08-03 16:15:00+00'),
  (gen_random_uuid(), 'Elasticsearch Tips', 'Best practices for integrating Elasticsearch with your API.', ARRAY['elasticsearch', 'search', 'tech'], '2025-08-03 16:30:00+00'),
  (gen_random_uuid(), 'Scaling with Redis', 'How Redis caching improves performance in APIs.', ARRAY['redis', 'caching', 'performance'], '2025-08-03 16:45:00+00'),
  (gen_random_uuid(), 'Headless CMS Guide', 'A guide to building a headless CMS with .NET.', ARRAY['cms', 'headless', 'dotnet'], '2025-08-03 17:00:00+00');
```

7. explore database
```sh
-- This will work
psql -h localhost -U postgres -p 5432 -d content_delivery -c "\d \"Content\""

-- this will not work
psql -h localhost -U postgres -p 5432 -d content_delivery -c \d Content
```
8. Delete rows from databse
```sh
psql -h localhost -U postgres -p 5432 -d content_delivery -c "DELETE FROM public.\"Content\";"
```

# Step 3: Configure Elasitc search (locally)

1. Run the command (keep the Docker running)
```sh
curl -fsSL https://elastic.co/start-local | sh
```
Verify it’s running at http://localhost:9200.

2. Configure the Elasticsearch client in `program.cs`:

```cs
using Nest;
builder.Services.AddSingleton<IElasticClient>(new ElasticClient(new Uri("http://localhost:9200")));
```

3. Add `Services/ContentService.cs` to create an index
and sync content 

```cs
public async Task InitializeIndexAsync()
{
    var indexResponse = await _elasticClient.Indices.CreateAsync("content-index", c => c
        .Map<Content>(m => m
            .AutoMap()
            .Properties(p => p
                .Text(t => t.Name(n => n.Title))
                .Text(t => t.Name(n => n.Body))
                .Keyword(k => k.Name(n => n.Tags))
            )
        )
    );
}
```

## Step 4: Configure redis

1. Run following 
```sh
docker run -d --name redis -p 6379:6379 redis:8.0
```
2. Verify it’s running at http://localhost:6379.

3. Configure the Redis client in Program.cs
```cs
using StackExchange.Redis;
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect("localhost:6379"));
```
4. Integrate caching
Update `Service/ContentService.cs` to use redis for caching
```cs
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



## Step 5: Set Up GraphQL API
1. Add GraphQL middleware in `Program.cs`:
```cs
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();
app.MapGraphQL();
```
2. Create `GraphQL/Query.cs`:

```cs
using ContentDeliveryApi.Services;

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
```

3. Create `GraphQL/Mutation.cs`
```cs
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
```
## Step 6: Running the project
1. Run
```sh
dotnet build
dotnet run
```

Now, from bruno/postman -> GraphQL
and POST following url: localhost:5143/graphql
and the POST body

```graphql
query {
  allContent {
    id
    title
    body
    tags
    createdAt
  }
}
```

For specific content:
```graphql
query {
  content(id: "97a3722d-c6dd-4f67-9f50-de73d30d8986") {
    id
    title
    body
    tags
    createdAt
  }
}
```

2. To test redis caching

```sh
redis-cli -h localhost -p 6379 GET content:all
```
