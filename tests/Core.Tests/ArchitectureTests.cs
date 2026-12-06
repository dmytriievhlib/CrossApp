using System;
using System.Linq;
using Core.Domain;
using Xunit;

namespace Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Core_ShouldNotDependOnInfrastructureFrameworks()
    {
        var references = typeof(Product).Assembly.GetReferencedAssemblies();

        string[] forbiddenPrefixes =
        [
            "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore",
            "Microsoft.Extensions.Http",
            "System.Net.Http"
        ];

        var forbiddenReferences = references
            .Where(reference => forbiddenPrefixes.Any(prefix =>
                reference.Name?.StartsWith(prefix, StringComparison.Ordinal) == true))
            .Select(reference => reference.Name)
            .ToArray();

        Assert.Empty(forbiddenReferences);
    }
}
