var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.WebApiLab_Api>("webapilab-api");

builder.Build().Run();
