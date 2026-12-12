// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="ReportsController.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimiting.Api.RateLimiting;
using RateLimiting.Api.Services;

namespace RateLimiting.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReportsController(IReportService reportService) : ControllerBase
{
	[HttpGet("inventory")]
	[EnableRateLimiting(RateLimitPolicies.ReportGeneration)]
	public async Task<IActionResult> GenerateInventoryReport(CancellationToken cancellationToken)
	{
		var report = await reportService.GenerateInventoryReportAsync(cancellationToken);
		return Ok(report);
	}
}