

using Application.Abstractions;
using Application.Users.Commands.LoginSSO;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace Infrastracture.Authentication
{
    public class OktaProvider : IOktaProvider
    {
        private readonly IOptions<OktaOptions> _options;


        public OktaProvider(IOptions<OktaOptions> options)
        {
            _options = options;
        }

        public async Task<OktaResponse> GetToken(string username, string password)
        {
            OktaResponse token = new OktaResponse();
            HttpClient client = new();
            string client_id = _options.Value.ClientId;
            string client_secret = _options.Value.ClientSecret;
            byte[] clientCredentials = System.Text.Encoding.UTF8.GetBytes(($"{client_id}:{client_secret}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", System.Convert.ToBase64String(clientCredentials));

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Dictionary<string, string> postMessage = new()
            {
                { "grant_type", "password" },
                { "username", username },
                { "password", password },
                { "scope", "openid  offline_access" }
            };
            HttpRequestMessage request = new(HttpMethod.Post, $"{_options.Value.OktaDomain}/oauth2/default/v1/token")
            {
                Content = new FormUrlEncodedContent(postMessage)
            };
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                JsonSerializerSettings jsonSerializerSetting = new();
                string json = await response.Content.ReadAsStringAsync();
                token = JsonConvert.DeserializeObject<OktaResponse>(json, jsonSerializerSetting);
                token.ExpiresAt = DateTime.UtcNow.AddSeconds(token.ExpiresIn);
            }
            else
            {
                string error = await response.Content?.ReadAsStringAsync();
                throw new ApplicationException(error);
            }

            return token;
        }
        public async Task<OktaResponse> RefreshToken(string refreshToken)
        {
            OktaResponse? token = new OktaResponse();
            HttpClient client = new();
            string client_id = _options.Value.ClientId;
            string client_secret = _options.Value.ClientSecret;
            byte[] clientCredentials = System.Text.Encoding.UTF8.GetBytes($"{client_id}:{client_secret}");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", System.Convert.ToBase64String(clientCredentials));

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Dictionary<string, string> postMessage = new()
    {
        { "grant_type", "refresh_token" },
        { "refresh_token", refreshToken }
    };
            HttpRequestMessage request = new(HttpMethod.Post, $"{_options.Value.OktaDomain}/oauth2/default/v1/token")
            {
                Content = new FormUrlEncodedContent(postMessage)
            };
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                JsonSerializerSettings jsonSerializerSetting = new();
                string json = await response.Content.ReadAsStringAsync();
                token = JsonConvert.DeserializeObject<OktaResponse>(json, jsonSerializerSetting);
                token.ExpiresAt = DateTime.UtcNow.AddSeconds(token.ExpiresIn);

            }
            else
            {
                string error = await response.Content?.ReadAsStringAsync();
                throw new ApplicationException(error);
            }


            return token;
        }
        public string GetUsernameFromEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }

            int atIndex = email.IndexOf('@');
            if (atIndex == -1)
            {
                throw new ArgumentException("Invalid email format.", nameof(email));
            }

            return email.Substring(0, atIndex);
        }

    }
}
