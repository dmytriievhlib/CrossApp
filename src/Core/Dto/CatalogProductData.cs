
namespace Core.Dto;

public sealed record CatalogProductData(
    string Id,
    string Sku,
    string Name,
    string Unit,
    int Quantity,
    string? Note = null);
