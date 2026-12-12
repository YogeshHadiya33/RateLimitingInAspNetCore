// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="AuthModels.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
namespace RateLimiting.Api.Models;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(
	string Token,
	string UserId,
	string Email,
	DateTime ExpiresAtUtc);