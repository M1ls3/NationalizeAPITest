using Microsoft.ApplicationInsights.Extensibility;
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TestProject1
{
    public class NationalityResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public List<CountryPrediction> Country { get; set; } = new();

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
    public class CountryPrediction
    {
        [JsonPropertyName("country_id")]
        public string CountryId { get; set; } = string.Empty;

        [JsonPropertyName("probability")]
        public double Probability { get; set; }
    }
    public class NationalizeApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public NationalizeApiClient(string apiKey)
        {
            _apiKey = apiKey;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.nationalize.io")
            };
        }

        public async Task<HttpResponseMessage> GetNationalityAsync(string name)
        {
            string encodedName = Uri.EscapeDataString(name);

            string url = $"?name={encodedName}&apikey={_apiKey}";

            return await _httpClient.GetAsync(url);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}