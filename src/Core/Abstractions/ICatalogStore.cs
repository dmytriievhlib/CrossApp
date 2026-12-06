using System.Collections.Generic;

using Core.Domain;

namespace Core.Abstractions;

public interface ICatalogStore
{
    public IReadOnlyList<Product> List();

    public Product? GetById(string id);

    public void Add(Product item);

    public void Update(Product item);

    public bool Remove(string id);
}
