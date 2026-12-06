using System.Collections.Generic;

using Core.Domain;

namespace Core.Abstractions;

public interface ICatalogExporter
{
    void Export(IEnumerable<Product> products, string path);
}
