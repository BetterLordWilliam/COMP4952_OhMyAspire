var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddSqlServer("mssql")
                   .WithLifetime(ContainerLifetime.Persistent);

var mysqldb = mysql.AddDatabase("aspnetDB");

var mvc = builder.AddProject<Projects.AspMySQL>("mvc-app")
                .WithReference(mysqldb);

builder.Build().Run();
