// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="InventoryReport.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
namespace RateLimiting.Api.Models;

public sealed record InventoryReport(
	Guid ReportId,
	DateTime GeneratedAtUtc,
	int TotalProducts,
	int LowStockCount,
	decimal TotalInventoryValue);