using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;

public abstract class BaseApiCaller
{
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly IConfiguration _configuration;

    protected BaseApiCaller(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    protected async Task<TResponse?> sendRequestAsync<TRequest, TResponse>(
        HttpMethod method,
        string url,
        TRequest? data = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("CppaDropAdminApiClient");

            var accessToken = _configuration["Api:AccessToken"];
            if (!string.IsNullOrEmpty(accessToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            var requestMessage = new HttpRequestMessage(method, url)
            {
                Content = data != null
                    ? new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json")
                    : null
            };

            var response = await client.SendAsync(requestMessage);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {error}");
                return default;
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Deserialization failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Request failed: {ex.Message}");
        }

        return default;
    }


    protected async Task<byte[]> sendDownloadRequestAsync(
       HttpMethod method,
       string url
      )
    {
        try
        {
            var client = _httpClientFactory.CreateClient("CppaDropAdminApiClient");

            var accessToken = _configuration["Api:AccessToken"];
            if (!string.IsNullOrEmpty(accessToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }


            var stream = await client.GetStreamAsync(url);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();
            return bytes;

        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Deserialization failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Request failed: {ex.Message}");
        }

        return null;
    }




}



