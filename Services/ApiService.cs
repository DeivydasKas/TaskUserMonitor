using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TaskUserMonitor.Models;

namespace TaskUserMonitor.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://dummyjson.com/");

            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        }

        public async Task<List<Todo>> GetTodosAsync()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("todos");
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            var deserialized = JsonSerializer.Deserialize<TodoResponse>(json, _jsonSerializerOptions);
            return deserialized?.todos ?? new List<Todo>();
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"users/{userId}");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            var user = JsonSerializer.Deserialize<User>(json, _jsonSerializerOptions);
            return user;
        }

        public async Task<Todo?> AddTodoAsync(Todo todo)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("todos/add", todo);

                if(response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Todo>();
                }
                MessageBox.Show($"Error: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                return null;
            }
        }

        public async Task<Todo?> UpdateTodoAsync(Todo todo)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"todos/{todo.Id}", todo);

               

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Todo>();
                }
                MessageBox.Show($"error: {response.StatusCode}");
                return null;
   
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                return null;
            }
        }


    }
}
