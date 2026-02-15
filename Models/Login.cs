using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Latihan_LKS_Desktop.Models
{
    public class Login:INotifyPropertyChanged
    {
        private string _name;
        private string _password;

        public string Name 
        {
            get => _name;
            set { _name = value;OnPropertyChanged(nameof(Name)); }
        }
        public string Password {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
