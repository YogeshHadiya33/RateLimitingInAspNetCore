// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="ProductsController.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimiting.Api.RateLimiting;
using RateLimiting.Api.Services;
using System.Security.Claims;

namespace RateLimiting.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IProductCatalogService catalogService) : ControllerBase
{
	[HttpGet]
	[EnableRateLimiting(RateLimitPolicies.ProductList)]
	public IActionResult GetAll()
	{
		return Ok(catalogService.GetAll());
	}

	[HttpGet("search")]
	[EnableRateLimiting(RateLimitPolicies.ProductSearch)]
	public IActionResult Search([FromQuery] string? q)
	{
		return Ok(catalogService.Search(q));
	}

	[HttpGet("public-feed")]
	[EnableRateLimiting(RateLimitPolicies.PerIp)]
	public IActionResult GetPublicFeed()
	{
		var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
		return Ok(new
		{
			clientIp,
			items = catalogService.GetAll().Take(3)
		});
	}

	[HttpGet("personalized")]
	[EnableRateLimiting(RateLimitPolicies.PerUserOrIp)]
	public IActionResult GetPersonalizedFeed()
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
		var isAuthenticated = !string.IsNullOrWhiteSpace(userId);

		var items = isAuthenticated
			? catalogService.GetRecommendationsForUser(userId!)
			: catalogService.GetAll().Take(2).ToList();

		return Ok(new
		{
			partition = isAuthenticated ? $"user:{userId}" : $"anon:{HttpContext.Connection.RemoteIpAddress}",
			authenticated = isAuthenticated,
			items
		});
	}

	[HttpGet("health")]
	[DisableRateLimiting]
	public IActionResult Health()
	{
		return Ok(new
		{
			status = "Healthy"
		});
	}
}