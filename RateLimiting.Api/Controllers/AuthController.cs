// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="AuthController.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimiting.Api.Models;
using RateLimiting.Api.RateLimiting;
using RateLimiting.Api.Services;

namespace RateLimiting.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IJwtTokenService tokenService) : ControllerBase
{
	private static readonly Dictionary<string, (string Password, string UserId)> DemoUsers =
		new(StringComparer.OrdinalIgnoreCase)
		{
			["alice@example.com"] = ("Password123!", "user-101"),
			["bob@example.com"] = ("Password123!", "user-102")
		};

	[HttpPost("login")]
	[EnableRateLimiting(RateLimitPolicies.AuthLogin)]
	public IActionResult Login([FromBody] LoginRequest request)
	{
		if (!DemoUsers.TryGetValue(request.Email, out var user) || user.Password != request.Password)
		{
			return Unauthorized(new
			{
				message = "Invalid email or password."
			});
		}

		return Ok(tokenService.CreateToken(user.UserId, request.Email));
	}
}