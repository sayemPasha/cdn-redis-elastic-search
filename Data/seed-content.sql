-- Seed script for Content table in content_delivery database
-- Assumes table structure: Id (uuid), Title (varchar), Body (text), Tags (varchar[]), CreatedAt (timestamp with time zone)

INSERT INTO public."Content" ("Id", "Title", "Body", "Tags", "CreatedAt")
VALUES
  (gen_random_uuid(), 'Welcome to Our Blog', 'This is the first post on our new content platform.', ARRAY['welcome', 'intro', 'blog'], '2025-08-03 16:00:00+00'),
  (gen_random_uuid(), 'GraphQL API Overview', 'Learn about the power of GraphQL for content delivery.', ARRAY['graphql', 'api', 'tech'], '2025-08-03 16:15:00+00'),
  (gen_random_uuid(), 'Elasticsearch Tips', 'Best practices for integrating Elasticsearch with your API.', ARRAY['elasticsearch', 'search', 'tech'], '2025-08-03 16:30:00+00'),
  (gen_random_uuid(), 'Scaling with Redis', 'How Redis caching improves performance in APIs.', ARRAY['redis', 'caching', 'performance'], '2025-08-03 16:45:00+00'),
  (gen_random_uuid(), 'Headless CMS Guide', 'A guide to building a headless CMS with .NET.', ARRAY['cms', 'headless', 'dotnet'], '2025-08-03 17:00:00+00');