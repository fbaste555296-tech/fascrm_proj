using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace fas_final
{
    public class SubscriptionTierRestrictedException : Exception
    {
        public SubscriptionTierRestrictedException(string message) : base(message) { }
    }

    public sealed class ApiClient
    {
        private readonly HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5015/") };
        private readonly JavaScriptSerializer json = new JavaScriptSerializer();

        public string Token { get; private set; }
        public string AuthenticatedTier { get; private set; }

        public async Task<bool> LoginAsync(string username, string password)
        {
            Exception connectionError = null;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    var response = await SendAsync(HttpMethod.Post, "auth/login", new { email = username, password = password }, false);
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorBody = await response.Content.ReadAsStringAsync();
                        if (errorBody.Contains("Login Restricted:"))
                        {
                            string msg = errorBody;
                            try
                            {
                                var errDict = json.Deserialize<Dictionary<string, object>>(errorBody);
                                if (errDict != null && errDict.ContainsKey("message"))
                                    msg = errDict["message"].ToString();
                            }
                            catch { }
                            throw new SubscriptionTierRestrictedException(msg);
                        }
                        throw new InvalidOperationException("Sign-in request failed (HTTP " + (int)response.StatusCode + "): " + errorBody);
                    }
                    var body = json.Deserialize<Dictionary<string, object>>(await response.Content.ReadAsStringAsync());
                    Token = body.ContainsKey("token") ? body["token"].ToString() : null;
                    AuthenticatedTier = body.ContainsKey("subscriptionTier") ? Convert.ToString(body["subscriptionTier"]) : null;
                    return !string.IsNullOrWhiteSpace(Token);
                }
                catch (SubscriptionTierRestrictedException)
                {
                    throw;
                }
                catch (HttpRequestException ex)
                {
                    connectionError = ex;
                    if (attempt < 1) await Task.Delay(500);
                    else break;
                }
                catch (TaskCanceledException ex)
                {
                    connectionError = ex;
                    if (attempt < 1) await Task.Delay(500);
                    else break;
                }
            }
            throw new InvalidOperationException("Cannot connect to the API at " + client.BaseAddress + ". The API did not become ready. Check its /health status and database connection.", connectionError);
        }

        public async Task<List<Dictionary<string, object>>> GetRowsAsync(string route)
        {
            var response = await SendAsync(HttpMethod.Get, route, null, true);
            var body = await response.Content.ReadAsStringAsync();
            var rows = new List<Dictionary<string, object>>();
            if (body.TrimStart().StartsWith("{")) rows.Add(json.Deserialize<Dictionary<string, object>>(body));
            else rows = json.Deserialize<List<Dictionary<string, object>>>(body) ?? new List<Dictionary<string, object>>();
            foreach (var row in rows) NormalizeKeys(row);
            return rows;
        }

        public async Task<Dictionary<string, object>> GetObjectAsync(string route)
        {
            var response = await SendAsync(HttpMethod.Get, route, null, true);
            var result = json.Deserialize<Dictionary<string, object>>(await response.Content.ReadAsStringAsync());
            NormalizeKeys(result);
            return result;
        }

        public async Task<string> SaveAsync(HttpMethod method, string route, object value)
        {
            var response = await SendAsync(method, route, value, true);
            return await response.Content.ReadAsStringAsync();
        }

        public Task<string> DeleteAsync(string route) { return SaveAsync(HttpMethod.Delete, route, null); }

        public void ClearToken() { Token = null; AuthenticatedTier = null; }

        private static void NormalizeKeys(Dictionary<string, object> values)
        {
            if (values == null) return;
            var original = new List<KeyValuePair<string, object>>(values);
            values.Clear();
            foreach (var pair in original)
                values[char.ToLowerInvariant(pair.Key[0]) + pair.Key.Substring(1)] = pair.Value;
        }

        private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string route, object value, bool authenticated)
        {
            var request = new HttpRequestMessage(method, route);
            if (value != null)
                request.Content = new StringContent(json.Serialize(NormalizeForJson(value)), Encoding.UTF8, "application/json");
            if (authenticated && !string.IsNullOrWhiteSpace(Token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            if (Models.SessionContext.IsLocalDbMode)
                request.Headers.Add("X-Database-Mode", "Local");
            var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                if (authenticated || method != HttpMethod.Post)
                    throw new InvalidOperationException("API request failed (" + (int)response.StatusCode + "): " + body);
            }
            return response;
        }

        private static object NormalizeForJson(object value)
        {
            if (value == null) return null;
            if (value is DateTime date)
                return date.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture);
            if (value is DateTimeOffset offset)
                return offset.ToString("O", CultureInfo.InvariantCulture);
            if (value is string || value.GetType().IsValueType)
                return value;

            if (value is IDictionary<string, object> dictionary)
            {
                var normalized = new Dictionary<string, object>();
                foreach (var pair in dictionary)
                    normalized[pair.Key] = NormalizeForJson(pair.Value);
                return normalized;
            }

            if (value is System.Collections.IEnumerable sequence && !(value is string))
            {
                var normalized = new List<object>();
                foreach (var item in sequence)
                    normalized.Add(NormalizeForJson(item));
                return normalized;
            }

            var properties = value.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            if (properties.Length == 0) return value;
            var result = new Dictionary<string, object>();
            foreach (var property in properties)
                if (property.CanRead && property.GetIndexParameters().Length == 0)
                    result[property.Name] = NormalizeForJson(property.GetValue(value, null));
            return result;
        }
    }
}
