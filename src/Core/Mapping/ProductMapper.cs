
using Core.Domain;
using Core.Dto;
using System;

namespace Core.Mapping;

public static class ProductMapper
{
    public static CatalogProductData ToData(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new CatalogProductData(
            product.Id,
            product.Sku,
            product.Name,
            product.Unit,
            product.Quantity);
    }

    public static Product ToProduct(CatalogProductData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        return Product.Create(
            data.Id,
            data.Sku,
            data.Name,
            data.Unit,
            data.Quantity);
    }
}
