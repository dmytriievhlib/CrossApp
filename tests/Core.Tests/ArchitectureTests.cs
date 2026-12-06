using System;
using System.Linq;
using System.Reflection;

using Core.Domain;

using Xunit;

namespace Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Core_ShouldNotDependOnInfrastructureFrameworks()
    {
        AssemblyName[] references = typeof(Product).Assembly.GetReferencedAssemblies();

        string[] forbiddenPrefixes =
        [
            "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore",
            "Microsoft.Extensions.Http",
            "System.Net.Http"
        ];

        string?[] forbiddenReferences = references
            .Where(reference => forbiddenPrefixes.Any(prefix =>
                reference.Name?.StartsWith(prefix, StringComparison.Ordinal) == true))
            .Select(reference => reference.Name)
            .ToArray();

        Assert.Empty(forbiddenReferences);
    }
}
