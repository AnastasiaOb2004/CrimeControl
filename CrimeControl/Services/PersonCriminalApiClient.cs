using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using CrimeControl.Models;

namespace CrimeControl.Services {
    public class PersonCriminalApiClient : IPersonCriminalApiClient {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7165/api/PersonCriminal"; // API URL

        public PersonCriminalApiClient() {
            _httpClient = new HttpClient();
        }

        public async Task<List<PersonCriminal>?> GetAllAsync() {
            try {
                return await _httpClient.GetFromJsonAsync<List<PersonCriminal>>(BaseUrl);
            } catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        public async Task<PersonCriminal?> GetByIdAsync(int id) {
            return await _httpClient.GetFromJsonAsync<PersonCriminal>($"{BaseUrl}/{id}");
        }

        public async Task<int?> AddAsync(PersonCriminal person) {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, person);
            if (response.IsSuccessStatusCode) {
                var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
                return result?["id"];
            }

            return null;
        }

        public async Task<bool> UpdateAsync(int id, PersonCriminal person) {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", person);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
