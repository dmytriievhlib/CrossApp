using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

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
        string url = $"api/v1/products?page={page}&pageSize={pageSize}"
            + $"&sortBy={Uri.EscapeDataString(sortBy)}"
            + $"&sortOrder={Uri.EscapeDataString(sortOrder)}";

        if (!string.IsNullOrWhiteSpace(search))
            url += $"&search={Uri.EscapeDataString(search)}";

        using HttpResponseMessage response = await http.GetAsync(url, ct);

        if (!response.IsSuccessStatusCode)
        {
            ProblemDetailsResult problem = await ReadProblemAsync(response, ct);
            throw new HttpRequestException(
                problem.Message,
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<ProductsPage>(
            cancellationToken: ct) ?? new ProductsPage();
    }

    public async Task<ProductModel?> FindAsync(
        string id,
        CancellationToken ct = default)
    {
        using HttpResponseMessage response = await http.GetAsync(
            $"api/v1/products/{Uri.EscapeDataString(id)}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
        {
            ProblemDetailsResult problem = await ReadProblemAsync(response, ct);
            throw new HttpRequestException(
                problem.Message,
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<ProductModel>(
            cancellationToken: ct);
    }

    public Task<ApiResult> CreateAsync(
        ProductModel model,
        CancellationToken ct = default)
    {
        return SendAsync(
            HttpMethod.Post,
            "api/v1/products",
            model,
            ct);
    }

    public Task<ApiResult> UpdateAsync(
        ProductModel model,
        CancellationToken ct = default)
    {
        return SendAsync(
            HttpMethod.Put,
            $"api/v1/products/{Uri.EscapeDataString(model.Id)}",
            model,
            ct);
    }

    public async Task<ApiResult> DeleteAsync(
        string id,
        CancellationToken ct = default)
    {
        try
        {
            using HttpResponseMessage response = await http.DeleteAsync(
                $"api/v1/products/{Uri.EscapeDataString(id)}", ct);

            if (response.IsSuccessStatusCode)
                return new ApiResult(true);

            ProblemDetailsResult problem = await ReadProblemAsync(response, ct);

            return new ApiResult(
                false,
                problem.Message,
                problem.Errors);
        }
        catch (HttpRequestException)
        {
            return new ApiResult(
                false,
                "API РЅРµРґРѕСЃС‚СѓРїРЅРёР№. РџРµСЂРµРІС–СЂС‚Рµ, С‡Рё Р·Р°РїСѓС‰РµРЅРѕ src/Api.");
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

            using HttpResponseMessage response = await http.SendAsync(request, ct);

            if (response.IsSuccessStatusCode)
                return new ApiResult(true);

            ProblemDetailsResult problem = await ReadProblemAsync(response, ct);

            return new ApiResult(
                false,
                problem.Message,
                problem.Errors);
        }
        catch (HttpRequestException)
        {
            return new ApiResult(
                false,
                "API РЅРµРґРѕСЃС‚СѓРїРЅРёР№. РџРµСЂРµРІС–СЂС‚Рµ, С‡Рё Р·Р°РїСѓС‰РµРЅРѕ src/Api.");
        }
    }

    private static async Task<ProblemDetailsResult> ReadProblemAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        ProblemDetailsResponse? problem = await response.Content
            .ReadFromJsonAsync<ProblemDetailsResponse>(
                cancellationToken: ct);

        string? message = problem?.Detail;

        if (string.IsNullOrWhiteSpace(message))
            message = problem?.Title;

        if (string.IsNullOrWhiteSpace(message))
            message = $"РџРѕРјРёР»РєР° API: {(int)response.StatusCode}.";

        return new ProblemDetailsResult(
            message,
            problem?.Errors);
    }

    private sealed record ProblemDetailsResult(
        string Message,
        System.Collections.Generic.Dictionary<string, string[]>? Errors);
}
