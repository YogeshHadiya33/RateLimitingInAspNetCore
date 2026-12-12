// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="Program.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using RateLimiting.Api.Extensions;
using RateLimiting.Api.Options;
using RateLimiting.Api.Services;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(
	builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtOptions = builder.Configuration
	.GetSection(JwtOptions.SectionName)
	.Get<JwtOptions>() ?? new JwtOptions();

builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = jwtOptions.Issuer,
			ValidAudience = jwtOptions.Audience,
			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(jwtOptions.SigningKey))
		};
	});

builder.Services.AddAuthorization();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IProductCatalogService, ProductCatalogService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

builder.Services.AddApiRateLimiting();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure forwarded headers for deployments behind a reverse proxy or load balancer.
// Only trust known proxies/networks; clearing KnownProxies/KnownIPNetworks allows IP spoofing.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
	options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
	app.UseHttpsRedirection();
}

// Authentication must run before RateLimiter so user claims are available for per-user partitioning.
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();