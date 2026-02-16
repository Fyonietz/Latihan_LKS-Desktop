using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Latihan_LKS_Desktop.Client;
using Latihan_LKS_Desktop.Models;
using System.Windows.Forms; // Add this if MessageBox is not recognized

namespace Latihan_LKS_Desktop.Services.Admin
{

    public class AdminPegawaiServices
    {
        private readonly HttpClient _http;
        public AdminPegawaiServices()
        {
            _http = Client.ApiClient.Instance;
        }

        public async Task<List<Latihan_LKS_Desktop.Models.Pegawai>> Get_Pegawai()
        {
            try
            {
                var res = await _http.GetFromJsonAsync<List<Latihan_LKS_Desktop.Models.Pegawai>>($"{ApiRoutes.Pegawai}");
                return res ?? new List<Latihan_LKS_Desktop.Models.Pegawai>();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return null;
            }
        }
        public async Task Create_Pegawai(Latihan_LKS_Desktop.Models.Pegawai pegawai, string password)
        {
            try
            {
                var req = new
                {
                    Pegawai = pegawai,
                    Password = password
                };
                var jsonString = JsonSerializer.Serialize(req, new JsonSerializerOptions
                {
                    WriteIndented = true // makes it readable
                });

                // show in message box or debug output
                MessageBox.Show(jsonString);
                var res_pegawai = await _http.PostAsJsonAsync($"{ApiRoutes.Pegawai}", req);
                if (res_pegawai.IsSuccessStatusCode)
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show($"Error:{res_pegawai.ReasonPhrase}");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public async Task Delete_Pegawai(int id)
        {
            try
            {
                var res = await _http.DeleteAsync($"{ApiRoutes.Pegawai}/{id}");

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Pegawai deleted successfully!");
                }
                else
                {
                    MessageBox.Show($"Failed to delete Pegawai: {res.ReasonPhrase}");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public async Task Update_Pegawai(int id, Models.Pegawai pegawai)
        {
            try
            {
                var res = await _http.PutAsJsonAsync($"{ApiRoutes.Pegawai}/{id}", pegawai);

                if (!res.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to update Pegawai: {res.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}