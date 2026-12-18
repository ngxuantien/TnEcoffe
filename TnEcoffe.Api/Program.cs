using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using TnEcoffe.Api.Common;
using TnEcoffe.Api.Filters;
using TnEcoffe.Api.Middlewares;
using TnEcoffe.Api.Services;
using TnEcoffe.Application;
using TnEcoffe.Application.Abstractions;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Infrastructure;
using TnEcoffe.Infrastructure.Persistence.Seed;
using TnEcoffe.Infrastructure.Security;

const string FrontendCors = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(o => o.Filters.Add<ValidationFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower)))
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value is { Errors.Count: > 0 })
            .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(
            BaseResponse.Fail(ErrorCodes.Validation, "Dữ liệu gửi lên không hợp lệ.", errors));
    });

builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUserService>();

builder.Services.AddCors(o => o.AddPolicy(FrontendCors, p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

builder.Services.AddPublicRateLimits();
builder.Services.AddJwtAuthentication();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

await app.Services.LogSetupCodeIfNeededAsync();

app.UseCors(FrontendCors);
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Dữ liệu mẫu cho dev: chỉ chạy khi DB chưa có danh mục nào
    await app.Services.SeedDevDataAsync();
    await app.Services.SeedDevContentAsync();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();