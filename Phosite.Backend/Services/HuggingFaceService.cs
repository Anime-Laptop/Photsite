
using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace Phosite.Backend.Services;
using Microsoft.AspNetCore.Http;
using System.IO;
public class HuggingFaceService
{
    private readonly HttpClient _httpClient;

    public HuggingFaceService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        var apiKey = configuration["HuggingFace:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Hugging Face API key не найден."
            );
        }

        _httpClient.BaseAddress =
            new Uri("https://router.huggingface.co/v1/");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);
    }

public async Task<string> AskAsync(string question)
{
    var request = new
    {
        model = "Qwen/Qwen2.5-VL-3B-Instruct",
        messages = new[]
        {
            new
            {
                role = "user",
                content = question
            }
        },
        max_tokens = 300
    };

    var response = await _httpClient.PostAsJsonAsync(
        "chat/completions",
        request
    );

    var responseBody = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        throw new HttpRequestException(
            $"Hugging Face error: {response.StatusCode}. {responseBody}"
        );
    }

    return responseBody;
}

public async Task<string> AnalyzeImageAsync(IFormFile photo)
{
    // Читаем фотографию в память
    using var memoryStream = new MemoryStream();
    await photo.CopyToAsync(memoryStream);

    // Преобразуем фотографию в Base64
    var base64 = Convert.ToBase64String(
        memoryStream.ToArray()
    );

    // Создаём адрес изображения для API
    var imageUrl = $"data:{photo.ContentType};base64,{base64}";

    // Формируем запрос модели
    var request = new
    {
        model = "Qwen/Qwen3-VL-8B-Instruct",
        messages = new[]
        {
            new
            {
                role = "user",
                content = new object[]
                {
                    new
                    {
                        type = "text",
                        text = "Опиши фотографию на русском языке. Обрати внимание на композицию, освещение, качество снимка и идею"
                    },
                    new
                    {
                        type = "image_url",
                        image_url = new
                        {
                            url = imageUrl
                        }
                    }
                }
            }
        },
        max_tokens = 500
    };

    // Отправляем запрос
    var response = await _httpClient.PostAsJsonAsync(
        "chat/completions",
        request
    );

    var responseBody =
        await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        throw new HttpRequestException(
            $"Hugging Face error: {response.StatusCode}. {responseBody}"
        );
    }

    return responseBody;
}


}
