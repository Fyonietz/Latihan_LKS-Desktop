using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace Latihan_LKS_Desktop.Models
{
    public class Order:INotifyPropertyChanged
    {
        private int _id;
        private int _pelanggan_id;
        private string _pelanggan_nama;
        private decimal _weight;
        private string _status;
        public int Id 
        {
            get => _id; 
            set { _id = value;OnPropertyChanged(nameof(Id)); } 
        }
        public int Pelanggan_Id 
        {
            get => _pelanggan_id;
            set { _pelanggan_id = value; OnPropertyChanged(nameof(Pelanggan_Id)); }
        }
        public decimal Weight 
        { 
            get => _weight;
            set { _weight = value; OnPropertyChanged(nameof(Weight)); }  
        }
        public string Status 
        { 
            get => _status; 
            set { _status = value;OnPropertyChanged(nameof(Status)); } 
        }

        [JsonPropertyName("pelanggan_name")]
        public string PelangganName 
        { 
            get => _pelanggan_nama;
            set { _pelanggan_nama = value; OnPropertyChanged(nameof(PelangganName)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
