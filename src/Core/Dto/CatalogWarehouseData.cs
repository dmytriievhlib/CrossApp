namespace Core.Dto;

public sealed record CatalogWarehouseData(
    string Id,
    string Name,
    string Address,
    int Capacity);
