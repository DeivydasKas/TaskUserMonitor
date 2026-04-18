using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;
using System.Windows.Forms.Design.Behavior;
using System.Text.Json;

namespace TaskUserMonitor.Services
{
    public class HttpPlayGroundService
    {
        private readonly HttpClient _httpClient;

        public HttpPlayGroundService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://dummyjson.com/")
            };
        }

        public void SetBearerToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        public void SetApiKey(string apiKey)
        {
            if (_httpClient.DefaultRequestHeaders.Contains("x-api-key"))
            {
                _httpClient.DefaultRequestHeaders.Remove("x-api_key");
            }
            _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }
        public async Task<string> SendGetAsync(string url)
        {
            var response = await _httpClient.GetAsync(url);
           
                var body = await response.Content.ReadAsStringAsync();

            return $"Status: {(int)response.StatusCode} {response.StatusCode}, \n\n {body}";
        }
        public async Task<string> SendPostAsync<T>(string url, T data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var body = await response.Content.ReadAsStringAsync();

            return $"Status: {(int)response.StatusCode}, {response.StatusCode},\n\n {body}";
        }

        public async Task<string> SendPutAsync<T>(string url, T data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(url, content);
            var body = await response.Content.ReadAsStringAsync();

            return $"Status: {(int)response.StatusCode}, {response.StatusCode} \n\n {body}";
        }

        public async Task<string> SendPatchAsync(string url, object data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            return $"Status: {(int)response.StatusCode}, {response.StatusCode}, \n\n {body}";
        }
    }
}
