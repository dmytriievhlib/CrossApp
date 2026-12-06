
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

using Api.Exceptions;
using Api.Validation;

using Contracts;

using Core.Abstractions;
using Core.Domain;
using Core.Services;

using FluentValidation;

using Infrastructure;

using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// РЇРІРЅРµ РЅР°Р»Р°С€С‚СѓРІР°РЅРЅСЏ JSON Сѓ С„РѕСЂРјР°С‚С– camelCase.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy =
        JsonNamingPolicy.CamelCase;
});

// РќР°Р»Р°С€С‚СѓРІР°РЅРЅСЏ CORS РґР»СЏ Blazor Web С‚Р° С–РЅС€РёС… Р±СЂР°СѓР·РµСЂРЅРёС… РєР»С–С”РЅС‚С–РІ.
string webOrigin = builder.Configuration["Cors:WebOrigin"]
    ?? throw new InvalidOperationException(
        "РќРµ Р·Р°РґР°РЅРѕ РЅР°Р»Р°С€С‚СѓРІР°РЅРЅСЏ Cors:WebOrigin.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        policy
            .WithOrigins(webOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ProblemDetails РґР»СЏ СЃС‚Р°РЅРґР°СЂС‚РёР·РѕРІР°РЅРёС… РїРѕРІС–РґРѕРјР»РµРЅСЊ РїСЂРѕ РїРѕРјРёР»РєРё.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

// OpenAPI.
builder.Services.AddOpenApi();

// Р РµС”СЃС‚СЂР°С†С–СЏ СЃС…РѕРІРёС‰Р° С‚Р° СЃРµСЂРІС–СЃСѓ.
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Environment.ContentRootPath);

builder.Services.AddScoped<CatalogService>();

// Р РµС”СЃС‚СЂР°С†С–СЏ FluentValidation.
builder.Services.AddScoped<
    IValidator<SaveProductRequest>,
    SaveProductRequestValidator>();

WebApplication app = builder.Build();

// РћР±СЂРѕР±РєР° РЅРµРїРµСЂРµРґР±Р°С‡РµРЅРёС… РїРѕРјРёР»РѕРє.
app.UseExceptionHandler();

// РћР±СЂРѕР±РєР° РІС–РґРїРѕРІС–РґРµР№ Р·С– СЃС‚Р°С‚СѓСЃР°РјРё РїРѕРјРёР»РѕРє Р±РµР· С‚С–Р»Р°.
app.UseStatusCodePages();

// Р—Р°СЃС‚РѕСЃСѓРІР°РЅРЅСЏ РїРѕР»С–С‚РёРєРё CORS.
app.UseCors("WebClient");

// OpenAPI С‚Р° Scalar РґРѕСЃС‚СѓРїРЅС– РІ Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// РџРµСЂРµРІС–СЂРєР° РїСЂР°С†РµР·РґР°С‚РЅРѕСЃС‚С– API.
app.MapGet("/", () => Results.Ok(new
{
    Application = "CrossApp API",
    Status = "Running"
}));

// GET /api/products вЂ” РѕС‚СЂРёРјР°С‚Рё С‚РѕРІР°СЂРё Р· РїРѕС€СѓРєРѕРј, СЃРѕСЂС‚СѓРІР°РЅРЅСЏРј С– РїР°РіС–РЅР°С†С–С”СЋ.
app.MapGet("/api/v1/products", (
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortOrder,
    CatalogService service) =>
{
    if (page < 1)
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["page"] = ["РќРѕРјРµСЂ СЃС‚РѕСЂС–РЅРєРё РјР°С” Р±СѓС‚Рё Р±С–Р»СЊС€РёРј Р·Р° 0."]
            });
    }

    if (pageSize < 1 || pageSize > 100)
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["pageSize"] = ["Р РѕР·РјС–СЂ СЃС‚РѕСЂС–РЅРєРё РјР°С” Р±СѓС‚Рё РІС–Рґ 1 РґРѕ 100."]
            });
    }

    IEnumerable<Product> products = service.All();

    // РџРѕС€СѓРє Р·Р° РЅР°Р·РІРѕСЋ Р°Р±Рѕ SKU.
    if (!string.IsNullOrWhiteSpace(search))
    {
        products = products.Where(product =>
            product.Name.Contains(
                search,
                StringComparison.OrdinalIgnoreCase) ||
            product.Sku.Contains(
                search,
                StringComparison.OrdinalIgnoreCase));
    }

    // РЎРѕСЂС‚СѓРІР°РЅРЅСЏ РЅР° Р±РѕС†С– API.
    sortBy = (sortBy ?? "name").ToLowerInvariant();
    sortOrder = (sortOrder ?? "asc").ToLowerInvariant();

    if (sortOrder != "asc" && sortOrder != "desc")
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["sortOrder"] =
                [
                    "РќР°РїСЂСЏРјРѕРє СЃРѕСЂС‚СѓРІР°РЅРЅСЏ РјР°С” Р±СѓС‚Рё asc Р°Р±Рѕ desc."
                ]
            });
    }

    if (sortBy != "name" &&
        sortBy != "sku" &&
        sortBy != "quantity")
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["sortBy"] =
                [
                    "Р”РѕР·РІРѕР»РµРЅС– РїРѕР»СЏ СЃРѕСЂС‚СѓРІР°РЅРЅСЏ: name, sku, quantity."
                ]
            });
    }

    products = sortBy switch
    {
        "name" => sortOrder == "asc"
            ? products.OrderBy(p => p.Name)
            : products.OrderByDescending(p => p.Name),

        "sku" => sortOrder == "asc"
            ? products.OrderBy(p => p.Sku)
            : products.OrderByDescending(p => p.Sku),

        "quantity" => sortOrder == "asc"
            ? products.OrderBy(p => p.Quantity)
            : products.OrderByDescending(p => p.Quantity),

        _ => products
    };

    int total = products.Count();

    var items = products
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(product => ProductApiMapper.ToDto(product))
        .ToList();

    return Results.Ok(new
    {
        Items = items,
        Total = total,
        Page = page,
        PageSize = pageSize
    });
})
.WithName("GetProducts")
.WithSummary("РћС‚СЂРёРјР°С‚Рё СЃС‚РѕСЂС–РЅРєСѓ С‚РѕРІР°СЂС–РІ С–Р· РїРѕС€СѓРєРѕРј С– СЃРѕСЂС‚СѓРІР°РЅРЅСЏРј");

// GET /api/products/{id} вЂ” РѕС‚СЂРёРјР°С‚Рё С‚РѕРІР°СЂ Р·Р° ID.
app.MapGet("/api/v1/products/{id}", (
    string id,
    CatalogService service) =>
{
    Product? product = service.Find(id);

    return product is null
        ? Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "РўРѕРІР°СЂ РЅРµ Р·РЅР°Р№РґРµРЅРѕ",
            detail: $"РўРѕРІР°СЂ Р· С–РґРµРЅС‚РёС„С–РєР°С‚РѕСЂРѕРј '{id}' РЅРµ С–СЃРЅСѓС”.")
        : Results.Ok(ProductApiMapper.ToDto(product));
})
.WithName("GetProductById")
.WithSummary("РћС‚СЂРёРјР°С‚Рё С‚РѕРІР°СЂ Р·Р° С–РґРµРЅС‚РёС„С–РєР°С‚РѕСЂРѕРј");

// POST /api/products вЂ” СЃС‚РІРѕСЂРёС‚Рё С‚РѕРІР°СЂ.
app.MapPost("/api/v1/products", (
    SaveProductRequest request,
    CatalogService service) =>
{
    Product product = service.Add(
        request.Sku,
        request.Name,
        request.Unit,
        request.Quantity);

    ProductDto dto = ProductApiMapper.ToDto(product);

    return Results.Created(
        $"/api/v1/products/{dto.Id}",
        dto);
})
.WithName("CreateProduct")
.WithSummary("РЎС‚РІРѕСЂРёС‚Рё С‚РѕРІР°СЂ")
.AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

// PUT /api/products/{id} вЂ” РѕРЅРѕРІРёС‚Рё С‚РѕРІР°СЂ.
app.MapPut("/api/v1/products/{id}", (
    string id,
    SaveProductRequest request,
    ICatalogStore store) =>
{
    Product? existing = store.GetById(id);

    if (existing is null)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "РўРѕРІР°СЂ РЅРµ Р·РЅР°Р№РґРµРЅРѕ",
            detail: $"РўРѕРІР°СЂ Р· С–РґРµРЅС‚РёС„С–РєР°С‚РѕСЂРѕРј '{id}' РЅРµ С–СЃРЅСѓС”.");
    }

    var updated = Product.Create(
        id,
        request.Sku,
        request.Name,
        request.Unit,
        request.Quantity);

    store.Update(updated);

    return Results.Ok(ProductApiMapper.ToDto(updated));
})
.WithName("UpdateProduct")
.WithSummary("РћРЅРѕРІРёС‚Рё С‚РѕРІР°СЂ")
.AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

// DELETE /api/products/{id} вЂ” РІРёРґР°Р»РёС‚Рё С‚РѕРІР°СЂ.
app.MapDelete("/api/v1/products/{id}", (
    string id,
    CatalogService service) =>
{
    bool removed = service.Remove(id);

    return removed
        ? Results.NoContent()
        : Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "РўРѕРІР°СЂ РЅРµ Р·РЅР°Р№РґРµРЅРѕ",
            detail: $"РўРѕРІР°СЂ Р· С–РґРµРЅС‚РёС„С–РєР°С‚РѕСЂРѕРј '{id}' РЅРµ С–СЃРЅСѓС”.");
})
.WithName("DeleteProduct")
.WithSummary("Р’РёРґР°Р»РёС‚Рё С‚РѕРІР°СЂ");

app.Run();

// Р”РѕР·РІРѕР»СЏС” РІРёРєРѕСЂРёСЃС‚РѕРІСѓРІР°С‚Рё WebApplicationFactory РІ С–РЅС‚РµРіСЂР°С†С–Р№РЅРёС… С‚РµСЃС‚Р°С….
public partial class Program;
