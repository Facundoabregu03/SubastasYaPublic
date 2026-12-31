using API.Hubs;
using API.Middleware;
using API.Services;
using Application;
using Application.Common.Behaviors;
using Application.Interfaces;
using FluentValidation;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Settings;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
    {
        resource.AddService(
            serviceName: "SubastasYa.API",
            serviceVersion: "1.0.0");
    }).WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSqlClientInstrumentation()
        .AddConsoleExporter()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://otel-collector:4318/v1/traces");
            options.Protocol= OtlpExportProtocol.HttpProtobuf;
        });
    }).WithMetrics(metrics =>
    {
        metrics.
        AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://otel-collector:4318/v1/metrics");
            options.Protocol= OtlpExportProtocol.HttpProtobuf;
        });
    });

// Add services to the container.
builder.Services.AddSignalR();
builder.Services.AddScoped<INotifierRealTime, SignalRNotifier>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidatorsFromAssembly(typeof(Application.DependencyInjection).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
     options =>
     {
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,

             ValidIssuer = builder.Configuration["Jwt:Issuer"],
             ValidAudience = builder.Configuration["Jwt:Audience"],
             IssuerSigningKey = new SymmetricSecurityKey
             (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])!)
         };
         options.Events = new JwtBearerEvents
         {
             OnMessageReceived = context =>
             {
                 var accessToken = context.Request.Query["access_token"];

                 var path = context.HttpContext.Request.Path;

                 if (!string.IsNullOrEmpty(accessToken) &&
                     (path.StartsWithSegments("/hubs/subasta") || path.StartsWithSegments("/hubs/notificaciones")))
                 {
                     context.Token = accessToken;

                 }
                 return Task.CompletedTask;
             }
         };
     }
);
builder.Services.AddInfrastructure();
builder.Services.AddApplication();
var webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(webRootPath);
builder.Environment.WebRootPath = webRootPath;
builder.Services.AddCors(options =>
{
    options.AddPolicy("Web", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>(name: "database", tags: new[] { "ready" });

builder.Services.AddEmailServices(useBrevo: !builder.Environment.IsDevelopment());
var app = builder.Build();

app.Lifetime.ApplicationStarted.Register (() =>
{
   app.Logger.LogInformation("Aplicacion iniciada correctamente"); 
});
app.Lifetime.ApplicationStopped.Register(() =>
{
   app.Logger.LogInformation("Aplicacion iniciando proceso de apagado"); 
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate =_ => false
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

using (var scope = app.Services.CreateAsyncScope())
{
    var retry = 10;

    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    while (retry > 0)
    {
        try
        {
            await dbContext.Database.MigrateAsync();
            app.Logger.LogInformation("Migracion de Base de Datos aplicada correctamente");
            break;
        }
        catch (Exception ex)
        {
            retry--;

            app.Logger.LogWarning(
               ex,
               "No se pudo conectar a Sql Server. Intentos restantes: {Retries}", retry);

            if (retry == 0)
                throw;

            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
    await DbSeeder.SeedAsync(dbContext, scope.ServiceProvider.GetRequiredService<IPasswordService>());
    app.Logger.LogInformation("Seeding de Datos aplicada a la Base de Datos correctamente");

}
// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(webRootPath)
});
app.UseMiddleware<GlobalExceptionMiddleware>();


app.UseCors("Web");

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AuctionHub>("/hubs/subasta");
app.MapHub<NotificationHub>("/hubs/notificaciones");
app.Run();
