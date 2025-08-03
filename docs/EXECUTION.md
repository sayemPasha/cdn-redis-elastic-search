Create project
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

Install Nuget packages
```sh
dotnet add package HotChocolate.AspNetCore --version 13.9.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.4
dotnet add package NEST --version 7.17.5
dotnet add package StackExchange.Redis --version 2.7.33
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.4
dotnet add package xunit --version 2.5.3
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.4
```

