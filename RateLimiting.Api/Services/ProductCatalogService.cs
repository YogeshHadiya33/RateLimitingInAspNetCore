// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="ProductCatalogService.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
using RateLimiting.Api.Models;

namespace RateLimiting.Api.Services;

public interface IProductCatalogService
{
	IReadOnlyList<Product> GetAll();
	IReadOnlyList<Product> Search(string? query);
	IReadOnlyList<Product> GetRecommendationsForUser(string userId);
}

public sealed class ProductCatalogService : IProductCatalogService
{
	private static readonly IReadOnlyList<Product> Products =
	[
		new(1, "Mechanical Keyboard", "Peripherals", 129.99m, 42),
		new(2, "Wireless Ergonomic Mouse", "Peripherals", 79.50m, 18),
		new(3, "27-Inch 4K Monitor", "Displays", 399.00m, 9),
		new(4, "USB-C Docking Station", "Accessories", 149.00m, 25),
		new(5, "Noise-Canceling Headset", "Audio", 219.00m, 6),
		new(6, "Laptop Stand", "Accessories", 45.00m, 55),
		new(7, "NVMe External SSD 1TB", "Storage", 109.99m, 14),
		new(8, "Webcam 1080p", "Peripherals", 69.00m, 3)
	];

	public IReadOnlyList<Product> GetAll() => Products;

	public IReadOnlyList<Product> Search(string? query)
	{
		if (string.IsNullOrWhiteSpace(query))
		{
			return Products;
		}

		return Products
			.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
			            || p.Category.Contains(query, StringComparison.OrdinalIgnoreCase))
			.ToList();
	}

	public IReadOnlyList<Product> GetRecommendationsForUser(string userId)
	{
		// Deterministic slice per user so callers see personalized output
		var skip = Math.Abs(userId.GetHashCode()) % 3;
		return Products.Skip(skip).Take(4).ToList();
	}
}