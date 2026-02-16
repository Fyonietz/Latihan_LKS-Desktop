using Latihan_LKS_Desktop.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Views.Pegawai
{
    public class ViewPegawaiOrders : UserControl
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbStatus;

        private readonly Services.Pegawai.PegawaiOrderServices _services =
            new Services.Pegawai.PegawaiOrderServices();

        private List<Order> _originalData = new List<Order>();
        private BindingSource _bindingSource = new BindingSource();

        public ViewPegawaiOrders()
        {
            InitializeUI();
            this.Load += async (s, e) => await LoadData();
        }

        private void InitializeUI()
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

            txtSearch = new TextBox { Width = 150 };
            txtSearch.PlaceholderText = "Search Pelanggan...";
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            cmbStatus = new ComboBox
            {
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new string[] { "All", "Pending", "Working", "Done" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();
            Button refresh = new Button
            {
                Text="Refresh"
            };
            refresh.Click += async (s, e) =>
            {
                await LoadData();
            };
            filterPanel.Controls.Add(new Label { Text = "Search:" });
            filterPanel.Controls.Add(txtSearch);
            filterPanel.Controls.Add(new Label { Text = "Status:" });
            filterPanel.Controls.Add(cmbStatus);
            filterPanel.Controls.Add(refresh);
            // ===== GRID =====
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Item Id", DataPropertyName = "Id", Name = "Id" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pelanggan Id", DataPropertyName = "Pelanggan_Id" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nama Pelanggan", DataPropertyName = "PelangganName" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Weight", DataPropertyName = "Weight" });

            var statusCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Status",
                DataPropertyName = "Status",
                Name = "Status",
                DataSource = new string[] { "Pending", "Working", "Done" }
            };

            grid.Columns.Add(statusCol);

            grid.DataSource = _bindingSource;

            // Commit combo box changes immediately and handle status updates
            grid.CurrentCellDirtyStateChanged += async (s, e) =>
            {
                if (grid.IsCurrentCellDirty && grid.CurrentCell is DataGridViewComboBoxCell)
                {
                    // Commit the change so CellValueChanged fires
                    grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            grid.CellValueChanged += async (s, e) =>
            {
                if (e.RowIndex < 0) return;

                var col = grid.Columns[e.ColumnIndex];
                if (col.Name == "Status")
                {
                    // Get the bound Order object for this row
                    if (grid.Rows[e.RowIndex].DataBoundItem is Order order)
                    {
                        var newStatus = order.Status;
                        try
                        {
                            await _services.Update_Order_Status(order.Id, newStatus);
                            MessageBox.Show("Status updated successfully.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            // reload to restore previous state
                            await LoadData();
                        }
                    }
                }
            };

            layout.Controls.Add(filterPanel);
            layout.Controls.Add(grid);

            this.Controls.Add(layout);
        }

        private async Task LoadData()
        {
            _originalData = await _services.Get_Orders();
            _bindingSource.DataSource = _originalData;
        }

        private void ApplyFilter()
        {
            var filtered = _originalData.AsQueryable();

         
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                filtered = filtered.Where(o =>
                    o.PelangganName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase));
            }

            
            if (cmbStatus.SelectedItem.ToString() != "All")
            {
                filtered = filtered.Where(o =>
                    o.Status == cmbStatus.SelectedItem.ToString());
            }

            _bindingSource.DataSource = filtered.ToList();
        }
    }

}
