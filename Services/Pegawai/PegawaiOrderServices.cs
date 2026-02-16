using Latihan_LKS_Desktop.Client;
using Latihan_LKS_Desktop.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Services.Pegawai
{
    public class PegawaiOrderServices
    {
        private readonly HttpClient _http;
        public PegawaiOrderServices()
        {
            _http = ApiClient.Instance;
        }

        public async Task<List<Order>> Get_Orders()
        {
            try
            {
                var res = await _http.GetFromJsonAsync<List<Order>>($"{ApiRoutes.Orders}");
                return res ?? new List<Order>();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return new List<Order>();
            }
        }

        public async Task Update_Order_Status(int orderId, string status)
        {
            try
            {
                var payload = new { Status = status };
                var res = await _http.PutAsJsonAsync($"{ApiRoutes.Orders}/{orderId}/status", payload);
                if (!res.IsSuccessStatusCode)
                {
                    var text = await res.Content.ReadAsStringAsync();
                    throw new Exception($"Failed to update status: {res.StatusCode} - {text}");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                throw;
            }
        }
    }
}
