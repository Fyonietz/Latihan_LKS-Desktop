using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace Latihan_LKS_Desktop.Models
{
    public class Pelanggan:INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _call_number;


        [JsonPropertyName("id")]
        public int Id
        { get=>_id; set { _id = value; OnPropertyChanged(nameof(Id)); } }
        [JsonPropertyName("name")]
        public string Name { get=>_name; set { _name = value;OnPropertyChanged(nameof(Name)); } }
        [JsonPropertyName("call_number")]
        public string Call_Number { get => _call_number; set { _call_number = value;OnPropertyChanged(nameof(Call_Number)); } }



        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
