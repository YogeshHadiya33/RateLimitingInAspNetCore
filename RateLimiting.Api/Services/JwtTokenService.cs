// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="JwtTokenService.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RateLimiting.Api.Models;
using RateLimiting.Api.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RateLimiting.Api.Services;

public interface IJwtTokenService
{
	LoginResponse CreateToken(string userId, string email);
}

public sealed class JwtTokenService(
	IOptions<JwtOptions> jwtOptions,
	TimeProvider timeProvider) : IJwtTokenService
{
	private readonly JwtOptions _options = jwtOptions.Value;

	public LoginResponse CreateToken(string userId, string email)
	{
		var now = timeProvider.GetUtcNow().UtcDateTime;
		var expiresAt = now.AddMinutes(_options.ExpirationMinutes);

		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, userId),
			new Claim(ClaimTypes.Email, email)
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
		var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			_options.Issuer,
			_options.Audience,
			claims,
			now,
			expiresAt,
			credentials);

		return new LoginResponse(
			new JwtSecurityTokenHandler().WriteToken(token),
			userId,
			email,
			expiresAt);
	}
}