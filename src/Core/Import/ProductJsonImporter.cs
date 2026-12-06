using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

using Core.Dto;

namespace Core.Import;

public static class ProductJsonImporter
{
    public static ImportResult<CatalogProductData> Load(string path)
    {
        var items = new List<CatalogProductData>();
        var errors = new List<string>();

        try
        {
            string json = File.ReadAllText(path, Encoding.UTF8);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<CatalogProductData>? products =
                JsonSerializer.Deserialize<List<CatalogProductData>>(json, options);

            if (products is null)
            {
                errors.Add("JSON не містить списку товарів.");
                return new ImportResult<CatalogProductData>(items, errors);
            }

            items.AddRange(products);
        }
        catch (JsonException ex)
        {
            errors.Add($"Помилка JSON: {ex.Message}");
        }
        catch (IOException ex)
        {
            errors.Add($"Помилка читання файлу: {ex.Message}");
        }

        return new ImportResult<CatalogProductData>(items, errors);
    }
}
