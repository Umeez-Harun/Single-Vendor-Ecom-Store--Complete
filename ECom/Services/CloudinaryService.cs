using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ServiceContracts;
using ServiceContracts.DTOs.ImageDTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        public CloudinaryService(IConfiguration configuration, IHttpClientFactory httpClient)
        {
            _configuration = configuration;
            _httpClientFactory = httpClient;
        }
        public async Task<CloudinaryResponse> UploadImage(IFormFile image)
        {
            string cloudName = _configuration["Cloudflare:cloud-name"]!;
            string url = $"https://api.cloudinary.com/v1_1/{cloudName}/image/upload";

            MultipartFormDataContent content = new MultipartFormDataContent();
            StreamContent imageContent = new StreamContent(image.OpenReadStream());
            content.Add(imageContent, "file", image.FileName);

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string api_key = _configuration["Cloudflare:api_key"]!;
            string secret_key = _configuration["Cloudflare:secret_key"]!;
            string transformation = "c_limit,w_1200,h_1200,q_auto:good,f_auto";
            string signatureBase = $"timestamp={timestamp}&transformation={transformation}";

            string signature = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(signatureBase + secret_key))).ToLower();

            content.Add(new StringContent(api_key), "api_key");
            content.Add(new StringContent(timestamp.ToString()), "timestamp");
            content.Add(new StringContent(signature), "signature");
            content.Add(new StringContent(transformation), "transformation");

            HttpClient client = _httpClientFactory.CreateClient();
            HttpResponseMessage responseMessage = await client.PostAsync(url, content);

            responseMessage.EnsureSuccessStatusCode();
            string json = await responseMessage.Content.ReadAsStringAsync();
            CloudinaryResponse? response = JsonSerializer.Deserialize<CloudinaryResponse>(json);

            if(response == null)
            {
                throw new Exception("Invalid response received from Cloudinary.");
            }
            return response;
        }

        public async Task<bool> DeleteImage(string publicID)
        {
            string cloudName = _configuration["Cloudflare:cloud-name"]!;
            string url = $"https://api.cloudinary.com/v1_1/{cloudName}/image/destroy";

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string api_key = _configuration["Cloudflare:api_key"]!;
            string secret_key = _configuration["Cloudflare:secret_key"]!;

            string signatureBase = $"public_id={publicID}&timestamp={timestamp}";
            string signature = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(signatureBase + secret_key))).ToLower();

            MultipartFormDataContent content = new MultipartFormDataContent();

            content.Add(new StringContent(publicID), "public_id");
            content.Add(new StringContent(api_key), "api_key");
            content.Add(new StringContent(timestamp.ToString()), "timestamp");
            content.Add(new StringContent(signature), "signature");

            HttpClient client = _httpClientFactory.CreateClient();
            HttpResponseMessage responseMessage = await client.PostAsync(url, content);

            responseMessage.EnsureSuccessStatusCode();

            string json = await responseMessage.Content.ReadAsStringAsync();

            JsonElement result = JsonSerializer.Deserialize<JsonElement>(json);

            string? r = result.GetProperty("result").GetString();
            return r == "ok" || r == "not found";
        }
    }
}
