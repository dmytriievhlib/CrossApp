using System;
using System.Collections.Generic;

using Core.Domain;
using Core.Dto;
using Core.Mapping;

namespace Core.Import;

public static class ProductEntityImporter
{
    public static EntityImportResult<Product> FromImportResult(
        ImportResult<CatalogProductData> result)
    {
        var products = new List<Product>();
        var errors = new List<string>(result.Errors);

        for (int i = 0; i < result.Items.Count; i++)
        {
            CatalogProductData data = result.Items[i];

            try
            {
                Product product = ProductMapper.ToProduct(data);
                products.Add(product);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                errors.Add(
                    $"Елемент {i + 1} ({data.Id}): {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                errors.Add(
                    $"Елемент {i + 1} ({data.Id}): {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                errors.Add(
                    $"Елемент {i + 1} ({data.Id}): {ex.Message}");
            }
        }

        return new EntityImportResult<Product>(products, errors);
    }
}
