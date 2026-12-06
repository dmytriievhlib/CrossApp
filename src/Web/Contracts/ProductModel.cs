using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web.Contracts;

public sealed class ProductModel
{
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть артикул.")]
    [StringLength(50, ErrorMessage = "Артикул не може перевищувати 50 символів.")]
    public string Sku { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть назву товару.")]
    [StringLength(150, ErrorMessage = "Назва не може перевищувати 150 символів.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть одиницю вимірювання.")]
    [StringLength(20, ErrorMessage = "Одиниця вимірювання не може перевищувати 20 символів.")]
    public string Unit { get; set; } = "";

    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною.")]
    public int Quantity { get; set; }

    [StringLength(500, ErrorMessage = "Примітка не може перевищувати 500 символів.")]
    public string? Note { get; set; }
}

public sealed class ProductsPage
{
    public List<global::Contracts.ProductDto> Items { get; set; } = [];

    public int Total { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}

public sealed record ApiResult(
    bool Ok,
    string? Message = null,
    Dictionary<string, string[]>? Errors = null);

public sealed class ProblemDetailsResponse
{
    public string? Type { get; set; }

    public string? Title { get; set; }

    public int? Status { get; set; }

    public string? Detail { get; set; }

    public string? Instance { get; set; }

    public Dictionary<string, string[]>? Errors { get; set; }
}
