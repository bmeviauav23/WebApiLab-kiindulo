using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WebApiLab.Api.ErrorHandling;
using WebApiLab.Bll.Dtos;
using WebApiLab.Bll.Exceptions;
using WebApiLab.Bll.Interfaces;
using WebApiLab.Bll.Services;
using WebApiLab.Dal;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApiDocument();
builder.Services.AddDbContext<AppDbContext>(o =>
{
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddAutoMapper(a =>
{
    a.AddProfile<MappingProfile>();
});

builder.Services.AddProblemDetails(o =>
{
    o.CustomizeProblemDetails = ctx =>
    {
        if (ctx.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error is EntityNotFoundException ex)
        {
            ctx.HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            ctx.ProblemDetails.Title = "Invalid ID";
            ctx.ProblemDetails.Status = StatusCodes.Status404NotFound;
            ctx.ProblemDetails.Detail = $"No product found with {ex.Id}";
        }
        else if (ctx.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error is DbUpdateConcurrencyException concurrencyEx)
        {
            var concurrencyProblem = new ConcurrencyProblemDetails(concurrencyEx);
            ctx.HttpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            // ctx.ProblemDetails cseréje (nem mutálása) nem jut el a válaszba, ezért a meglévő példányt bővítjük
            ctx.ProblemDetails.Title = "Concurrency conflict";
            ctx.ProblemDetails.Status = StatusCodes.Status409Conflict;
            ctx.ProblemDetails.Extensions["conflicts"] = concurrencyProblem.Conflicts;
        }
    };
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

// integrációs tesztek számára publikus belépési pont
public partial class Program { }
