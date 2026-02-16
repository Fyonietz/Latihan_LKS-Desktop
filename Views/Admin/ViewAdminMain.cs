using Latihan_LKS_Desktop.Services.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Latihan_LKS_Desktop.Views.Admin
{
   
    public partial class ViewAdminMain : UserControl
    {
        private readonly AdminPegawaiServices _services = new AdminPegawaiServices();
        public ViewAdminMain()
        {
            InitializeComponent();
            TabMenu();
        }
        private async void TabMenu()
        {
            Panel main_panel = new Panel
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(main_panel);
            TabControl t_control = new TabControl
            {
                
                Dock = DockStyle.Fill
            };
            main_panel.Controls.Add(t_control);
            TabPage List_Pegawai = new TabPage {
                Padding = new Padding(20),
                Text="Daftar Pegawai",
            };
            var listView = new ViewAdminListPegawai() { Dock = DockStyle.Fill };
            List_Pegawai.Controls.Add(listView);
            TabPage Kelola_Pegawai = new TabPage
            {
                Text = "Kelola Pegawai"
            };
            var kelolaView = new ViewAdminKelolaPegawai() { Dock = DockStyle.Fill };
            Kelola_Pegawai.Controls.Add(kelolaView);
            // subscribe to created event to refresh the list
            kelolaView.PegawaiCreated += async (s, e) => await listView.LoadData();
            t_control.TabPages.Add(List_Pegawai);
            t_control.TabPages.Add(Kelola_Pegawai);

            // initial load
            await listView.LoadData();

            
        }
        
    }
}
