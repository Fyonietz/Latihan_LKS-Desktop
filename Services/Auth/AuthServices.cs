using Latihan_LKS_Desktop.Client;
using Latihan_LKS_Desktop.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Latihan_LKS_Desktop.Services.Auth
{
    public class AuthServices
    {
        private readonly HttpClient _http;
        public AuthServices()
        {
            _http = Client.ApiClient.Instance;
        }
        public async Task<Logged> Login(Login login)
        {
            try
            {
               var res = await _http.PostAsJsonAsync($"{ApiRoutes.Auth}/login", login);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Login Success Redirect...");
                    var content = await res.Content.ReadAsStringAsync();
                    var json_response = JsonSerializer.Deserialize<Logged>(content,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    return json_response;
                }
                else
                {
                    MessageBox.Show("Login Failed!\nUsername or Password Is Incorrect");
                    return null;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
    }
}
