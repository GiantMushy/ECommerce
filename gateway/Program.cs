using Microsoft.AspNetCore.Authentication.JwtBearer;
using Gateway.Services;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

// Add HttpClient for Auth0 token service
builder.Services.AddHttpClient<Auth0TokenService>();
builder.Services.AddSingleton<Auth0TokenService>();

// Add Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://authorization-la3.eu.auth0.com/";
        options.Audience = "https://ecom-api.dev.is";
    });

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add YARP Reverse Proxy with M2M token forwarding
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(builderContext =>
    {
        builderContext.AddRequestTransform(async transformContext =>
        {
            // Get M2M token from Auth0
            var tokenService = transformContext.HttpContext.RequestServices
                .GetRequiredService<Auth0TokenService>();
            
            var token = await tokenService.GetAccessTokenAsync();
            
            // Add M2M token to downstream request
            transformContext.ProxyRequest.Headers.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        });
    });

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();

app.Run();
