using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using MomentumCRM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MomentumCRM.Services
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
    }

    // Sends requests to MomentumCRM.api and turns the answer into an ApiResponse
    public class ApiClient
    {
        // Empty fields are left out, so the API uses its own defaults for them
        private static readonly JsonSerializerSettings SendSettings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };

        private readonly HttpClient _http;

        public ApiClient(string baseUrl)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        // Set after login, cleared on logout
        public void SetToken(string token)
        {
            _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
        }

        public Task<ApiResponse<T>> GetAsync<T>(string url)
        {
            return SendAsync<T>(HttpMethod.Get, url, null);
        }

        public Task<ApiResponse<T>> PostAsync<T>(string url, object body)
        {
            return SendAsync<T>(HttpMethod.Post, url, body);
        }

        public Task<ApiResponse<object>> PutAsync(string url, object body)
        {
            return SendAsync<object>(HttpMethod.Put, url, body);
        }

        public Task<ApiResponse<object>> DeleteAsync(string url)
        {
            return SendAsync<object>(HttpMethod.Delete, url, null);
        }

        private async Task<ApiResponse<T>> SendAsync<T>(HttpMethod method, string url, object body)
        {
            try
            {
                using (var request = new HttpRequestMessage(method, url))
                {
                    if (body != null)
                        request.Content = new StringContent(JsonConvert.SerializeObject(body, SendSettings), Encoding.UTF8, "application/json");

                    using (var response = await _http.SendAsync(request))
                    {
                        string text = await response.Content.ReadAsStringAsync();

                        if (response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(text))
                                return new ApiResponse<T> { Success = true };

                            return new ApiResponse<T> { Success = true, Data = JsonConvert.DeserializeObject<T>(text) };
                        }

                        return new ApiResponse<T> { Error = ReadError(response.StatusCode, text) };
                    }
                }
            }
            catch (HttpRequestException)
            {
                return new ApiResponse<T> { Error = "Cannot reach the server. Is MomentumCRM.api running?" };
            }
            catch (TaskCanceledException)
            {
                return new ApiResponse<T> { Error = "The server took too long to respond." };
            }
            catch (JsonException)
            {
                return new ApiResponse<T> { Error = "The server sent an unexpected response." };
            }
        }

        private static string ReadError(HttpStatusCode status, string text)
        {
            if (status == HttpStatusCode.Unauthorized) return "Your session has expired. Please log in again.";
            if (status == HttpStatusCode.Forbidden) return "You are not allowed to do that.";
            if (status == HttpStatusCode.NotFound) return "That record no longer exists. Refresh the list.";

            if (status == HttpStatusCode.BadRequest || status == HttpStatusCode.Conflict)
            {
                // Our controllers answer { "errors": ["message", ...] }.
                // ASP.NET's own validation answers { "errors": { "Field": ["message"] } }.
                try
                {
                    var root = JObject.Parse(text);
                    JToken errors = root.GetValue("errors", StringComparison.OrdinalIgnoreCase);
                    var messages = new List<string>();

                    var list = errors as JArray;
                    var fields = errors as JObject;
                    if (list != null)
                    {
                        foreach (JToken message in list) messages.Add((string)message);
                    }
                    else if (fields != null)
                    {
                        foreach (JProperty field in fields.Properties())
                        {
                            var fieldMessages = field.Value as JArray;
                            if (fieldMessages == null) continue;
                            foreach (JToken message in fieldMessages) messages.Add((string)message);
                        }
                    }

                    if (messages.Count > 0) return string.Join(Environment.NewLine, messages);
                }
                catch (JsonException) { }

                return "The request was not valid.";
            }

            return "Server error (" + (int)status + ").";
        }
    }
}