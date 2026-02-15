using System.Net.Http.Headers;
using System.Text.Json;

namespace Dictator;

public class WhisperClient
{
    private readonly HttpClient _httpClient;
    private readonly string _language;

    private const string TranscriptionUrl = "https://api.openai.com/v1/audio/transcriptions";

    public WhisperClient(string apiKey, string language)
    {
        _language = language;
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string> TranscribeAsync(byte[] wavBytes)
    {
        using var content = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent(wavBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        content.Add(fileContent, "file", "recording.wav");
        content.Add(new StringContent("whisper-1"), "model");
        content.Add(new StringContent(_language), "language");

        var response = await _httpClient.PostAsync(TranscriptionUrl, content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Whisper API returned {(int)response.StatusCode}: {responseBody}");
        }

        using var doc = JsonDocument.Parse(responseBody);
        return doc.RootElement.GetProperty("text").GetString() ?? "";
    }
}
