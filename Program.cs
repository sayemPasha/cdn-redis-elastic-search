using ContentDeliveryApi.Data;
using ContentDeliveryApi.Services;
using Microsoft.EntityFrameworkCore;
using Nest;
using StackExchange.Redis;
using ContentDeliveryApi.GraphQL;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add DbContext for PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect("localhost:6379"));

// Add Elasticsearch
builder.Services.AddSingleton<IElasticClient>(new ElasticClient(new Uri("http://localhost:9200")));

// Add ContentService
builder.Services.AddScoped<ContentService>();

// Add GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();
app.UseCors("AllowAll");
app.MapGraphQL();
app.Run();