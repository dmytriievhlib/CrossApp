
using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Threading;
using Web.Contracts;

namespace Web.Services;

public sealed class ProductsApiClient(HttpClient http)
{
    public async Task<ProductsPage> ListAsync(
    int page = 1,
    int pageSize = 10,
    string? search = null,
    string sortBy = "name",
    string sortOrder = "asc",
    CancellationToken ct = default)
    {
        var url = $"api/products?page={page}&pageSize={pageSize}"
            + $"&sortBy={Uri.EscapeDataString(sortBy)}"
            + $"&sortOrder={Uri.EscapeDataString(sortOrder)}";

        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"&search={Uri.EscapeDataString(search)}";
        }

        return await http.GetFromJsonAsync<ProductsPage>(url, ct)
            ?? new ProductsPage();
    }

    public async Task<ProductModel?> FindAsync(
        string id,
        CancellationToken ct = default)
    {
        using var response = await http.GetAsync(
            $"api/products/{Uri.EscapeDataString(id)}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductModel>(
            cancellationToken: ct);
    }

    public Task<ApiResult> CreateAsync(
        ProductModel model,
        CancellationToken ct = default)
    {
        return SendAsync(
            HttpMethod.Post,
            "api/products",
            model,
            ct);
    }

    public Task<ApiResult> UpdateAsync(
        ProductModel model,
        CancellationToken ct = default)
    {
        return SendAsync(
            HttpMethod.Put,
            $"api/products/{Uri.EscapeDataString(model.Id)}",
            model,
            ct);
    }

    public async Task<ApiResult> DeleteAsync(
        string id,
        CancellationToken ct = default)
    {
        try
        {
            using var response = await http.DeleteAsync(
                $"api/products/{Uri.EscapeDataString(id)}", ct);

            if (response.IsSuccessStatusCode)
                return new ApiResult(true);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return new ApiResult(false, "Товар не знайдено.");

            return new ApiResult(
                false,
                $"Помилка сервера: {(int)response.StatusCode}.");
        }
        catch (HttpRequestException)
        {
            return new ApiResult(
                false,
                "API недоступний. Перевірте, чи запущено src/Api.");
        }
    }

    private async Task<ApiResult> SendAsync(
        HttpMethod method,
        string url,
        ProductModel model,
        CancellationToken ct)
    {
        try
        {
            var requestBody = new
            {
                model.Sku,
                model.Name,
                model.Unit,
                model.Quantity
            };

            using var request = new HttpRequestMessage(method, url)
            {
                Content = JsonContent.Create(requestBody)
            };

            using var response = await http.SendAsync(request, ct);

            if (response.IsSuccessStatusCode)
                return new ApiResult(true);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ApiResult(
                    false,
                    "Товар не знайдено. Можливо, його вже видалили.");
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return new ApiResult(
                    false,
                    "Конфлікт даних. Можливо, такий SKU вже існує.");
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var problem =
                    await response.Content.ReadFromJsonAsync
                        <ValidationProblemResponse>(ct);

                return new ApiResult(
                    false,
                    problem?.Title ?? "Дані не пройшли перевірку.",
                    problem?.Errors);
            }

            return new ApiResult(
                false,
                $"Помилка сервера: {(int)response.StatusCode}.");
        }
        catch (HttpRequestException)
        {
            return new ApiResult(
                false,
                "API недоступний. Перевірте, чи запущено src/Api.");
        }
    }
}
