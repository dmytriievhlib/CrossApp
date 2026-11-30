using Api.Exceptions;
using Api.Validation;
using Core.Abstractions;
using Core.Domain;
using Contracts;
using Core.Services;
using Core.Storage;
using FluentValidation;
using Scalar.AspNetCore;
using Infrastructure;
using System;
var builder = WebApplication.CreateBuilder(args);
// Налаштування CORS для Blazor Web та інших браузерних клієнтів.
var webOrigin = builder.Configuration["Cors:WebOrigin"]
    ?? throw new InvalidOperationException(
        "Не задано налаштування Cors:WebOrigin.");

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
// ProblemDetails для стандартизованих повідомлень про помилки.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
// OpenAPI.
builder.Services.AddOpenApi();

// Реєстрація сховища та сервісу.
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Environment.ContentRootPath);
builder.Services.AddScoped<CatalogService>();

// Реєстрація FluentValidation.
builder.Services.AddScoped<
    IValidator<SaveProductRequest>,
    SaveProductRequestValidator>();

var app = builder.Build();

// Обробка непередбачених помилок.
app.UseExceptionHandler();

// Застосування політики CORS.
app.UseCors("WebClient");

// OpenAPI та Scalar доступні в Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Перевірка працездатності API.
app.MapGet("/", () => Results.Ok(new
{
    Application = "CrossApp API",
    Status = "Running"
}));

// GET /api/products — отримати товари з пошуком, сортуванням і пагінацією.
app.MapGet("/api/products", (
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortOrder,
    CatalogService service) =>
{
    if (page < 1)
        return Results.BadRequest(new
        {
            Error = "Номер сторінки має бути більшим за 0."
        });

    if (pageSize < 1 || pageSize > 100)
        return Results.BadRequest(new
        {
            Error = "Розмір сторінки має бути від 1 до 100."
        });

    IEnumerable<Product> products = service.All();

    // Пошук за назвою або SKU.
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

    // Сортування на боці API.
    sortBy = (sortBy ?? "name").ToLowerInvariant();
    sortOrder = (sortOrder ?? "asc").ToLowerInvariant();

    if (sortOrder != "asc" && sortOrder != "desc")
        return Results.BadRequest(new
        {
            Error = "Напрямок сортування має бути asc або desc."
        });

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

        _ => null!
    };

    if (products is null)
        return Results.BadRequest(new
        {
            Error = "Дозволені поля сортування: name, sku, quantity."
        });

    int total = products.Count();

    var items = products
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(product => product.ToDto())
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
.WithSummary("Отримати сторінку товарів із пошуком і сортуванням");

// GET /api/products/{id} — отримати товар за ID.
app.MapGet("/api/products/{id}", (
    string id,
    CatalogService service) =>
{
    Product? product = service.Find(id);

    return product is null
        ? Results.NotFound()
        : Results.Ok(product.ToDto());
})
.WithName("GetProductById")
.WithSummary("Отримати товар за ідентифікатором");

// POST /api/products — створити товар.
app.MapPost("/api/products", (
    SaveProductRequest request,
    CatalogService service) =>
{
    Product product = service.Add(
        request.Sku,
        request.Name,
        request.Unit,
        request.Quantity);

    ProductDto dto = product.ToDto();

    return Results.Created(
        $"/api/products/{dto.Id}",
        dto);
})
.WithName("CreateProduct")
.WithSummary("Створити товар")
.AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

// PUT /api/products/{id} — оновити товар.
app.MapPut("/api/products/{id}", (
    string id,
    SaveProductRequest request,
    ICatalogStore store) =>
{
    Product? existing = store.GetById(id);

    if (existing is null)
        return Results.NotFound();

    Product updated = Product.Create(
        id,
        request.Sku,
        request.Name,
        request.Unit,
        request.Quantity);

    store.Update(updated);

    return Results.Ok(updated.ToDto());
})
.WithName("UpdateProduct")
.WithSummary("Оновити товар")
.AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

// DELETE /api/products/{id} — видалити товар.
app.MapDelete("/api/products/{id}", (
    string id,
    CatalogService service) =>
{
    bool removed = service.Remove(id);

    return removed
        ? Results.NoContent()
        : Results.NotFound();
})
.WithName("DeleteProduct")
.WithSummary("Видалити товар");

app.Run();

// Дозволяє використовувати WebApplicationFactory в інтеграційних тестах.
public partial class Program;
