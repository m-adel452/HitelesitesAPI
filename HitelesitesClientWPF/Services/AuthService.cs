using HitelesitesClientWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HitelesitesClientWPF.Services
{
    public class AuthService
    {
        private HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> GetTokenAsync(string username, string password)
        {
            var tokenEndpoint = "connect/token";

            // 1. Az x-www-form-urlencoded kulcs-érték párok összeállítása
            var formData = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", "kliens_megnevezese"),
                new KeyValuePair<string, string>("client_secret", "legalább_32_karakter_hosszú_nehezen meghatározható_titkos_kulcs_kell_ide!!!"),
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", password)
            };


            // 2. Tartalom becsomagolása FormUrlEncodedContent-be
            // Ez automatikusan beállítja a 'Content-Type: application/x-www-form-urlencoded' fejlécet is
            using var content = new FormUrlEncodedContent(formData);

            // 3. POST kérés elküldése
            HttpResponseMessage response = await _httpClient.PostAsync(tokenEndpoint, content);

            // Válasz törzsének kiolvasása szövegként
            string responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                // 4. JSON válasz feldolgozása és a token visszaadása
                var tokenResult = JsonSerializer.Deserialize<TokenResponse>(responseBody);
                return tokenResult?.AccessToken;
            }
            else
            {
                // Hibakezelés (pl. rossz jelszó esetén 400 Bad Request érkezik az IdentityServertől)
                throw new Exception($"Sikertelen bejelentkezés ({response.StatusCode}): {responseBody}");
            }
        }

    }
}