// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="RateLimitingExtensions.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.AspNetCore.RateLimiting;
using RateLimiting.Api.RateLimiting;
using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace RateLimiting.Api.Extensions;

public static class RateLimitingExtensions
{
	public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
	{
		services.AddRateLimiter(options =>
		{
			// Return 429 Too Many Requests instead of the default 503 Service Unavailable
			options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

			// Product listing: Fixed Window for generous read traffic
			options.AddFixedWindowLimiter(RateLimitPolicies.ProductList, limiterOptions =>
			{
				limiterOptions.PermitLimit = 10;
				limiterOptions.Window = TimeSpan.FromSeconds(30);
				limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
				limiterOptions.QueueLimit = 0;
			});

			// Product search: Sliding Window to smooth out boundary bursts
			options.AddSlidingWindowLimiter(RateLimitPolicies.ProductSearch, limiterOptions =>
			{
				limiterOptions.PermitLimit = 6;
				limiterOptions.Window = TimeSpan.FromSeconds(30);
				limiterOptions.SegmentsPerWindow = 3;
				limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
				limiterOptions.QueueLimit = 0;
			});

			// Login attempts: Token Bucket for small bursts with steady replenishment
			options.AddTokenBucketLimiter(RateLimitPolicies.AuthLogin, limiterOptions =>
			{
				limiterOptions.TokenLimit = 3;
				limiterOptions.TokensPerPeriod = 1;
				limiterOptions.ReplenishmentPeriod = TimeSpan.FromSeconds(20);
				limiterOptions.AutoReplenishment = true;
				limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
				limiterOptions.QueueLimit = 0;
			});

			// Report generation: Concurrency limiter to cap simultaneous heavy jobs
			options.AddConcurrencyLimiter(RateLimitPolicies.ReportGeneration, limiterOptions =>
			{
				limiterOptions.PermitLimit = 2;
				limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
				limiterOptions.QueueLimit = 2;
			});

			// Partitioned by client IP address
			options.AddPolicy(RateLimitPolicies.PerIp, httpContext =>
			{
				var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

				return RateLimitPartition.GetFixedWindowLimiter(
					$"ip:{clientIp}",
					_ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = 5,
						Window = TimeSpan.FromSeconds(20),
						QueueLimit = 0
					});
			});

			// Partitioned by authenticated user ID, falling back to client IP
			options.AddPolicy(RateLimitPolicies.PerUserOrIp, httpContext =>
			{
				var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

				if (!string.IsNullOrWhiteSpace(userId))
				{
					return RateLimitPartition.GetFixedWindowLimiter(
						$"user:{userId}",
						_ => new FixedWindowRateLimiterOptions
						{
							PermitLimit = 10,
							Window = TimeSpan.FromSeconds(20),
							QueueLimit = 0
						});
				}

				var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

				return RateLimitPartition.GetFixedWindowLimiter(
					$"anon:{clientIp}",
					_ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = 3,
						Window = TimeSpan.FromSeconds(20),
						QueueLimit = 0
					});
			});

			// Custom HTTP 429 response with Retry-After header when available
			options.OnRejected = async (context, cancellationToken) =>
			{
				context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

				double? retryAfterSeconds = null;
				if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
				{
					retryAfterSeconds = Math.Ceiling(retryAfter.TotalSeconds);
					context.HttpContext.Response.Headers.RetryAfter =
						retryAfterSeconds.Value.ToString(CultureInfo.InvariantCulture);
				}

				var message = retryAfterSeconds.HasValue
					? $"Too many requests. Please retry after {retryAfterSeconds.Value} seconds."
					: "Too many concurrent requests. Please try again shortly.";

				await context.HttpContext.Response.WriteAsJsonAsync(new
				{
					status = StatusCodes.Status429TooManyRequests,
					error = "Rate limit exceeded",
					message,
					retryAfterSeconds,
					path = context.HttpContext.Request.Path.Value
				}, cancellationToken);
			};
		});

		return services;
	}
}