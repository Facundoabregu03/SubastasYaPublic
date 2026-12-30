using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;
using SubastasYa.Components;
using SubastasYa.Services.Wallet;
using SubastasYa.Services.Category;
using SubastasYa.Services.Common;
using SubastasYa.Services.Bid;
using SubastasYa.Services.Auction;
using SubastasYa.Services.User;
using SubastasYa.Services.Notifications;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Exporter;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenTelemetry()
    .ConfigureResource(
        resource =>
        {
            resource.AddService(
                serviceName: "SubastasYa.Frontend",
                serviceVersion: "1.0.0");
        }).WithTracing(tracing =>
        {
            tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(options =>
            {
                options.Endpoint= new Uri("http://otel-collector:4318/v1/traces");
                options.Protocol= OtlpExportProtocol.HttpProtobuf;
            });
        });
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AuthHttpService>();
builder.Services.AddScoped<AuctionHubService>();
builder.Services.AddScoped<NotificationsService>();
builder.Services.AddScoped<NotificationsHubService>();
builder.Services.AddScoped<NotificationStateService>();
builder.Services.AddMudServices();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuctionService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<WalletService>();


builder.Services.AddScoped<UriHelper>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BidService>();
builder.Services.AddHttpClient("Api", cl =>
{
    cl.BaseAddress=new Uri(builder.Configuration["ApiUrl"]!);
}).AddHttpMessageHandler<AuthHttpService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(op => { op.LoginPath="/login"; op.AccessDeniedPath="/login"; });
builder.Services.AddScoped(sp=>sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
