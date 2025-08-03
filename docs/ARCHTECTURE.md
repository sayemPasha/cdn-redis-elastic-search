### System Architecture for GraphQL API for Content Delivery

Below is a detailed system architecture for the GraphQL API for content delivery, built on ASP.NET Core with integrations for PostgreSQL, Elasticsearch, and Redis, as outlined in the project. The architecture follows a microservices-inspired design, emphasizing scalability, performance, and maintainability. A diagram is included to visualize the components and their interactions.

---

### Architecture Overview
The system is designed as a **GraphQL gateway** that serves as the primary entry point for client applications (e.g., web, mobile). It interacts with a **PostgreSQL database** for persistent storage, an **Elasticsearch cluster** for full-text search, and a **Redis cache** for performance optimization. The application is deployed in a cloud environment with **CI/CD pipelines** for automated delivery. The architecture supports horizontal scaling and high availability.

#### Key Components
1. **Client Applications**:
   - Web and mobile apps querying the GraphQL API.
   - Use cases: Fetch content by ID, list all content, search content by keywords.

2. **GraphQL Gateway (ASP.NET Core)**:
   - Built with .NET 8 and HotChocolate for GraphQL.
   - Handles incoming GraphQL queries and mutations.
   - Resolves data by fetching from PostgreSQL, Elasticsearch, or Redis.
   - Implements business logic, validation, and error handling.

3. **PostgreSQL Database**:
   - Stores primary content data (e.g., `Content` table with fields: `Id`, `Title`, `Body`, `Tags`, `CreatedAt`).
   - Used for CRUD operations and structured data queries.

4. **Elasticsearch Cluster**:
   - Indexes content for full-text search and advanced querying.
   - Supports sub-millisecond response times for search queries.
   - Syncs with PostgreSQL on content create/update/delete.

5. **Redis Cache**:
   - Stores frequently accessed data (e.g., content by ID or all content).
   - Reduces database load with a TTL of 5 minutes.
   - Invalidates cache on content mutations.

6. **CI/CD Pipeline**:
   - Uses GitHub Actions (or similar) for automated build, test, and deployment.
   - Deploys to a cloud platform (e.g., AWS ECS, Azure App Service).
   - Ensures minimal downtime with rolling updates.

7. **Load Balancer**:
   - Distributes traffic across multiple instances of the GraphQL gateway for scalability.
   - Configured for high availability (not fully implemented in 3-day MVP).

#### Data Flow
1. Clients send GraphQL queries/mutations to the GraphQL gateway.
2. The gateway checks Redis for cached data:
   - If found, returns cached response.
   - If not, proceeds to query PostgreSQL or Elasticsearch.
3. For content retrieval (e.g., `getContent`, `getAllContent`), the gateway queries PostgreSQL and caches results in Redis.
4. For search queries (e.g., `searchContent`), the gateway queries Elasticsearch.
5. Mutations (e.g., `createContent`, `updateContent`) update PostgreSQL, sync to Elasticsearch, and invalidate relevant Redis cache entries.
6. CI/CD pipelines handle code changes, running tests and deploying updates.

#### Scalability and Performance
- **Horizontal Scaling**: Multiple instances of the GraphQL gateway can be deployed behind a load balancer.
- **Caching**: Redis reduces database load for frequent queries.
- **Search Optimization**: Elasticsearch handles complex searches efficiently.
- **High Availability**: PostgreSQL and Elasticsearch can be configured with replication; Redis supports clustering.

---

### Architecture Diagram
The diagram below illustrates the system components and their interactions.

```mermaid
graph TD
    A[Client Apps<br>Web, Mobile] -->|GraphQL Queries/Mutations| B[Load Balancer]
    B --> C[GraphQL Gateway<br>ASP.NET Core]
    C -->|CRUD Operations| D[PostgreSQL<br>Database]
    C -->|Cache Read/Write| E[Redis<br>Cache]
    C -->|Search Queries| F[Elasticsearch<br>Cluster]
    D -->|Sync Content| F
    G[CI/CD Pipeline<br>GitHub Actions] -->|Deploy Updates| C
```

---

### Implementation Notes
- **GraphQL Gateway**: Uses HotChocolate for schema definition and resolvers. Configured with middleware for query complexity limits and authentication (e.g., API key or JWT).
- **PostgreSQL**: Uses Entity Framework Core for ORM, with migrations for schema management.
- **Elasticsearch**: Configured with a single index (`content-index`) and mappings optimized for full-text search.
- **Redis**: Configured with a single database instance; keys are prefixed (e.g., `content:{id}`) for organization.
- **CI/CD**: GitHub Actions workflow includes build, test, and deploy steps, with environment-specific configurations (e.g., dev, prod).
- **Security**: Input validation and sanitization prevent injection attacks; CORS and authentication secure the API.
- **Future Enhancements**: Add monitoring (e.g., Prometheus, Grafana), logging (e.g., Serilog), and advanced Elasticsearch features (e.g., aggregations).

This architecture ensures a robust, scalable, and high-performance GraphQL API for content delivery, with clear component interactions as depicted in the diagram.