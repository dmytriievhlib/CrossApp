using Contracts;

using Core.Domain;

public static class ProductApiMapper
{
    public static ProductDto ToDto(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDto(
            product.Id,
            product.Sku,
            product.Name,
            product.Unit,
            product.Quantity);
    }
}
