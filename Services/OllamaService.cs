using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ChatBox.Services
{
    /// <summary>
    /// Dịch vụ gửi prompt đến API Ollama (HTTP backend)
    /// </summary>
    public class Ollama
    {
        private readonly HttpClient _http = new();

        public string Endpoint { get; set; } = "https://lela-inframarginal-shortsightedly.ngrok-free.dev";

        public string Model { get; set; } = "gpt-oss:20b";

        public async Task<string> GenerateAsync(string prompt, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(Endpoint))
                throw new InvalidOperationException("Endpoint chưa được thiết lập.");

            if (string.IsNullOrWhiteSpace(Model))
                throw new InvalidOperationException("Model chưa được thiết lập.");

            string url = $"{Endpoint.TrimEnd('/')}/api/generate";

            var payload = JsonSerializer.Serialize(new
            {
                model = Model,
                prompt = prompt,
                stream = false
            });

            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(url, content, ct);

            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("response", out var r))
                return r.GetString() ?? string.Empty;

            return json;
        }

        /// <summary>
        /// Phiên bản stream (hiển thị chữ chạy theo thời gian thực) — bạn có thể dùng sau này.
        /// </summary>
        public async IAsyncEnumerable<string> GenerateStreamAsync(string prompt, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
        {
            string url = $"{Endpoint.TrimEnd('/')}/api/generate";

            var payload = JsonSerializer.Serialize(new
            {
                model = Model,
                prompt = prompt,
                stream = true
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };

            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                using var jsonDoc = JsonDocument.Parse(line);
                if (jsonDoc.RootElement.TryGetProperty("response", out var part))
                    yield return part.GetString() ?? string.Empty;
            }
        }
    }
}
