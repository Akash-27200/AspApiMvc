using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductMvc.Models;
using Microsoft.Extensions.Configuration;

public class ProductService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl;

    public ProductService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiBaseUrl = configuration["ApiBaseUrl"];
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Product>>($"{_apiBaseUrl}/products");
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Product>($"{_apiBaseUrl}/products/{id}");
    }

    public async Task<bool> AddAsync(Product product)
    {
        var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/products", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/products/{product.Id}", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/products/{id}");
        return response.IsSuccessStatusCode;
    }
}
