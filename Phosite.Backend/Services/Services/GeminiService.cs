using Phosite.Backend.Models;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Phosite.Backend.Services;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API key не найден."
            );

        _httpClient.BaseAddress = new Uri(
            "https://generativelanguage.googleapis.com/"
        );
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };
    

    public async Task<PhotoAnalysisResult> AnalyzeImageAsync(IFormFile photo)
    {
        using var memoryStream = new MemoryStream();
        await photo.CopyToAsync(memoryStream);

        var base64 = Convert.ToBase64String(
            memoryStream.ToArray()
        );

        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new
{
    text = """
        Ты — профессиональный фотограф, визуальный аналитик и художественный критик ты неввероятно скептичен и строг. Анализируй фотографию глубоко, объективно и с пониманием художественного замысла.

        Проведи анализ на русском языке по следующим 7 показателям:

        1. Focus — фокус, резкость, глубина резкости, характер размытия.
        2. Exposure — экспозиция, свет, тональность, светлые и тёмные области.
        3. Geometry — геометрия кадра, линии, формы, симметрия и визуальная структура.
        4. Perspective — перспектива, глубина, точка съёмки, пространственные отношения.
        5. Composition — расположение объектов, визуальный баланс, визуальный вес, направление взгляда и использование пространства.
        6. Atmosphere — настроение, эмоциональное воздействие, атмосфера и выразительность.
        7. Concept — идея, художественный замысел, смысл и оригинальность визуального решения.

        Для каждого показателя:
        - Поставь оценку от 0 до 100.
        - Напиши содержательный комментарий, объясняющий оценку.
        - Отметь сильные стороны.
        - При наличии укажи возможные улучшения.

        Также предоставь общую оценку фотографии от 0 до 100 и итоговое заключение.

        Правила анализа:
        - Оценивай фотографию как единое художественное произведение, а не набор технических параметров.
        - Учитывай возможный художественный замысел и намерения фотографа.
        - Не считай тёмную экспозицию, размытие, необычную перспективу, наклон, нарушение композиционных правил или отсутствие симметрии автоматически недостатками.
        - Различай намеренные художественные решения и возможные технические проблемы.
        - Не навязывай стандартные правила фотографии, если их нарушение работает на изображение.
        - Не придумывай детали, которых нет на фотографии.
        - Будь честным и аргументируй оценки.
        - Не завышай баллы просто ради позитивного отзыва.
        - Не снижай баллы за решения, которые осмысленно усиливают фотографию.
        - Если невозможно уверенно оценить какой-либо параметр, укажи это в комментарии.
        - Рекомендации должны быть конкретными и полезными, а не шаблонными.
        """,
},
                        new
                        {
                            inline_data = new
                            {
                                mime_type = photo.ContentType,
                                data = base64
                            }
                        }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json"
            }
        };

        using var requestMessage = new HttpRequestMessage(
            HttpMethod.Post,
            "v1beta/models/gemini-3.5-flash-lite:generateContent"
        );

        requestMessage.Headers.Add(
            "x-goog-api-key",
            _apiKey
        );

        requestMessage.Content = JsonContent.Create(request);

        var response = await _httpClient.SendAsync(requestMessage);

        var responseBody =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini error: {response.StatusCode}. {responseBody}"
            );
        }

        using var json = JsonDocument.Parse(responseBody);

        var analysisText = json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(analysisText))
        {
            throw new InvalidOperationException(
                "Gemini не вернул текст анализа."
            );
        }

        var result = JsonSerializer.Deserialize<PhotoAnalysisResult>(
            analysisText,
            JsonOptions
        );

        return result ?? throw new InvalidOperationException(
            "Не удалось преобразовать JSON анализа."
        );
    }
}
