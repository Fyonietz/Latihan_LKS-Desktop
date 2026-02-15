using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;

namespace Latihan_LKS_Desktop.Client
{
    public static class ApiClient
    {
        private static HttpClient _httpClient;
        static ApiClient(){
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:3000/api/v2/") };

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }
        public static HttpClient Instance => _httpClient;
    }
}
