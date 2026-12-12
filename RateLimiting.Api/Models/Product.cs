// --------------------------------------------------------------------------------------------------------------------
// <copyright  file="Product.cs">
// Copyright (c) Yogeshkumar Hadiya.  All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------
namespace RateLimiting.Api.Models;

public sealed record Product(
	int Id,
	string Name,
	string Category,
	decimal Price,
	int Stock);