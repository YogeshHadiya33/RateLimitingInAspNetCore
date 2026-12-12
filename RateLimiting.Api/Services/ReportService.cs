// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="ReportService.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using RateLimiting.Api.Models;

namespace RateLimiting.Api.Services;

public interface IReportService
{
	Task<InventoryReport> GenerateInventoryReportAsync(CancellationToken cancellationToken);
}

public sealed class ReportService(
	IProductCatalogService catalogService,
	TimeProvider timeProvider) : IReportService
{
	public async Task<InventoryReport> GenerateInventoryReportAsync(CancellationToken cancellationToken)
	{
		// Simulate an expensive report aggregation / export step
		await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

		var products = catalogService.GetAll();
		var lowStockCount = products.Count(p => p.Stock < 10);
		var totalValue = products.Sum(p => p.Price * p.Stock);

		return new InventoryReport(
			Guid.NewGuid(),
			timeProvider.GetUtcNow().UtcDateTime,
			products.Count,
			lowStockCount,
			totalValue);
	}
}