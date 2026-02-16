using Latihan_LKS_Desktop.Client;
using Latihan_LKS_Desktop.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Latihan_LKS_Desktop.Services.Pegawai
{
    public class PegawaiPelangganServices
    {
        private readonly HttpClient _http;
        public PegawaiPelangganServices()
        {
            _http = ApiClient.Instance;
        }

        public async Task<List<Pelanggan>> Get_Pelanggan()
        {
            try
            {
                var res = await _http.GetFromJsonAsync<List<Pelanggan>>($"{ApiRoutes.Pelanggan}");
                return res ?? new List<Pelanggan>();
            }catch(Exception e)
            {
                return new List<Pelanggan>();
            }
        }
    }
}
