// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="RateLimitPolicies.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
namespace RateLimiting.Api.RateLimiting;

public static class RateLimitPolicies
{
	public const string ProductList = "product-list";
	public const string ProductSearch = "product-search";
	public const string AuthLogin = "auth-login";
	public const string ReportGeneration = "report-generation";
	public const string PerIp = "per-ip";
	public const string PerUserOrIp = "per-user-or-ip";
}