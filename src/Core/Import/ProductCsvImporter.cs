
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Core.Dto;

namespace Core.Import;

public static class ProductCsvImporter
{
    private const char Separator = ';';

    public static ImportResult<CatalogProductData> Load(
        string path,
        Action<string>? reportSkippedRow = null)
    {
        var items = new List<CatalogProductData>();
        var errors = new List<string>();

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            int number = i + 1;
            string line = lines[i];

            if (string.IsNullOrWhiteSpace(line) ||
                line.StartsWith('#'))
            {
                continue;
            }

            if (number == 1 &&
                line.StartsWith("Id", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            switch (ParseLine(line))
            {
                case ParseOk ok:
                    items.Add(ok.Value);
                    break;

                case ParseFailed failed:
                    string message = $"Рядок {number}: {failed.Reason}";

                    errors.Add(message);
                    reportSkippedRow?.Invoke(message);
                    break;
            }
        }

        return new ImportResult<CatalogProductData>(items, errors);
    }

    private static ParseOutcome ParseLine(string line)
    {
        string[] parts = line.Split(
            Separator,
            StringSplitOptions.TrimEntries);

        return parts switch
        {
            { Length: < 5 } =>
                new ParseFailed(
                    $"Очікується 5 колонок, отримано {parts.Length}"),

                    [_, "", _, _, _] or [_, _, "", _, _] =>
                        new ParseFailed("SKU або назва порожні"),

                        [_, _, _, _, var qty]
                    when !int.TryParse(qty, out int q) || q < 0 =>
                    new ParseFailed(
                        $"Кількість '{qty}' не є невід'ємним числом"),

                        [var id, var sku, var name, var unit, var qty] =>
                        new ParseOk(
                            new CatalogProductData(
                                id,
                                sku,
                                name,
                                unit,
                                int.Parse(qty))),

            _ =>
                new ParseFailed(
                    $"Занадто багато колонок: {parts.Length}")
        };
    }

    private abstract record ParseOutcome;

    private sealed record ParseOk(CatalogProductData Value)
        : ParseOutcome;

    private sealed record ParseFailed(string Reason)
        : ParseOutcome;
}
