using Scalar.AspNetCore;
using TaskFlow.API;
using TaskFlow.API.Endpoints;
using TaskFlow.API.Middleware;
using TaskFlow.Application;
using TaskFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "TaskFlow API";
        document.Info.Version = "v1";
        document.Info.Description = "Clean Architecture REST API — .NET 10, CQRS, MediatR, EF Core 10, JWT";
        return Task.CompletedTask;
    });
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opts =>
    {
        opts.Title = "TaskFlow API";
        opts.Theme = ScalarTheme.Purple;
        opts.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TaskFlow.Infrastructure.Data.AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapAuthEndpoints();
app.MapTaskEndpoints();

app.Run();

public partial class Program { }
