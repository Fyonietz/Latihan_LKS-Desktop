using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Views.Pegawai
{
    public partial class ViewPegawaiMain : UserControl
    {
        public ViewPegawaiMain()
        {
            InitializeComponent();
            TabControl t_control = new TabControl
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(t_control);
            TabPage view = new TabPage
            {
                Dock = DockStyle.Fill,
                Text = "Order List"
            };
            TabPage view_pelanggan = new TabPage
            {
                Dock = DockStyle.Fill,
                Text = "Pelanggan List"
            };
            t_control.Controls.Add(view);
            t_control.Controls.Add(view_pelanggan);
            var uc_view = new ViewPegawaiOrders() {Dock = DockStyle.Fill};
            var uc_view_pelanggan = new ViewPegawaiPelanggan()
            {
                Dock = DockStyle.Fill
            };
            view_pelanggan.Controls.Add(uc_view_pelanggan);
            view.Controls.Add(uc_view);
        }
    }
}
