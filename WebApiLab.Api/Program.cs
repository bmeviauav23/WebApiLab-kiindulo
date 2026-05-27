using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

using System.Text.Json.Serialization;

using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Services;
using WebApiLab.Dal;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    //.AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve)
    ;

builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
    {
        if (context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error is EntityNotFoundException ex)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            context.ProblemDetails.Title = "Invalid ID";
            context.ProblemDetails.Status = StatusCodes.Status404NotFound;
            context.ProblemDetails.Detail = $"No product with ID {ex.Id}";
        }
    }
);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(c => c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddAutoMapper(c => { }, typeof(MappingProfile).Assembly);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(c => c.DocumentPath = "/openapi/v1.json");
}

app.UseAuthorization();

app.MapControllers();

app.Run();
