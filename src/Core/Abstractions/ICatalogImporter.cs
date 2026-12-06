using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Core.Domain;

namespace Core.Abstractions;

public interface ICatalogImporter
{
    public IAsyncEnumerable<Product> StreamAsync(
        string path,
        IProgress<int>? progress = null,
        CancellationToken ct = default);

    public Task<IReadOnlyList<Product>> LoadAsync(
        string path,
        CancellationToken ct = default);
}
