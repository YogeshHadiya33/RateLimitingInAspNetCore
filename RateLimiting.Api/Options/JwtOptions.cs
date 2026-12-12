// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="JwtOptions.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
namespace RateLimiting.Api.Options;

public sealed class JwtOptions
{
	public const string SectionName = "Jwt";

	public string Issuer { get; set; } = string.Empty;
	public string Audience { get; set; } = string.Empty;
	public string SigningKey { get; set; } = string.Empty;
	public int ExpirationMinutes { get; set; } = 60;
}