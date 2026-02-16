using Latihan_LKS_Desktop.Models;
using Latihan_LKS_Desktop.Services.Admin;
using Latihan_LKS_Desktop.Services.Pegawai;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Views.Pegawai
{
    public partial class ViewPegawaiPelanggan : UserControl
    {
        private readonly PegawaiPelangganServices _services = new PegawaiPelangganServices();
        private List<Pelanggan> _origin_data = new List<Pelanggan>();
        private BindingSource _bindingSource = new BindingSource();
        DataGridView grid;
        TableLayoutPanel layout;
        FlowLayoutPanel filter_panel;
        TextBox txtSearch;
        Button refresh;
        public ViewPegawaiPelanggan()
        {
            InitializeComponent();
            InitUi();
            this.Load += async (s, e) => await LoadData();
        }

        public  void InitUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };

            // ===== FILTER PANEL =====
            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 40
            };
            Label lbl = new Label { Text = "Search" };
            txtSearch = new TextBox { Width = 150 };
            txtSearch.PlaceholderText = "Search Pelanggan...";
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            refresh = new Button { Width = 150 };
            refresh.Text = "Refresh";
            refresh.Click += async (s, e) =>
            {
                await LoadData();
            };
            filterPanel.Controls.Add(lbl);
            filterPanel.Controls.Add(txtSearch);
            filterPanel.Controls.Add(refresh);
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Name = "Id" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", Name = "Name" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Telp", DataPropertyName = "Call_Number", Name = "Telp" });
            grid.DataSource = _bindingSource;
            layout.Controls.Add(filterPanel);
            layout.Controls.Add(grid);

            this.Controls.Add(layout);
        }

        public async Task LoadData()
        {
            _origin_data = await _services.Get_Pelanggan();
            _bindingSource.DataSource = _origin_data;
        }
        public async Task ApplyFilter()
        {
            var filtered = _origin_data.AsQueryable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                filtered = filtered.Where(o => o.Name.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase));
            }
            _bindingSource.DataSource = filtered.ToList();
        }
    }
}
