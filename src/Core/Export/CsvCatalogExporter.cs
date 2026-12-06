
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

using Core.Abstractions;
using Core.Domain;

namespace Core.Export;

public sealed class CsvCatalogExporter : ICatalogExporter
{
    public void Export(IEnumerable<Product> products, string path)
    {
        StringBuilder builder = new();

        builder.AppendLine("Id;Sku;Name;Unit;Quantity");

        foreach (Product product in products)
        {
            builder.Append(Csv(product.Id)).Append(';');
            builder.Append(Csv(product.Sku)).Append(';');
            builder.Append(Csv(product.Name)).Append(';');
            builder.Append(Csv(product.Unit)).Append(';');
            builder.Append(product.Quantity.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        File.WriteAllText(path, builder.ToString(), Encoding.UTF8);
    }

    private static string Csv(string? value)
    {
        value ??= string.Empty;

        if (value.Contains('"') ||
            value.Contains(';') ||
            value.Contains('\n') ||
            value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
