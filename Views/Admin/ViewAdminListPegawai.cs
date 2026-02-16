using Latihan_LKS_Desktop.Services.Admin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Views.Admin
{
    public partial class ViewAdminListPegawai : UserControl
    {
        private readonly AdminPegawaiServices _services = new AdminPegawaiServices();
        private DataGridView list;

        public ViewAdminListPegawai()
        {
            InitializeComponent();
            InitializeUI();
            this.Load += async (s, e) => await LoadData();
        }
        private void InitializeUI()
        {
            list = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            list.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id",Name = "Id" });
            list.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name",Name="Name" });
            list.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Age", DataPropertyName = "Age",Name="Age" });
            list.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Gender", DataPropertyName = "Gender",Name="Gender" });

            list.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Update",
                Text = "Edit",
                UseColumnTextForButtonValue = true
            });

            list.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true
            });

            list.CellContentClick += List_CellContentClick;

            this.Controls.Add(list);
        }
        public async Task LoadData()
        {
            list.DataSource = await _services.Get_Pegawai();
        }

        private async void List_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (list.Columns[e.ColumnIndex].Name == "Update")
            {
                EditPopUp(e.RowIndex); // pass row index
            }
            else if (list.Columns[e.ColumnIndex].Name == "Delete")
            {
                int id = Convert.ToInt32(list.Rows[e.RowIndex].Cells["Id"].Value);
                var result = MessageBox.Show("Are you sure you want to delete this Pegawai?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    await _services.Delete_Pegawai(id);
                    await LoadData();
                }
            }
        }


        private void EditPopUp(int rowIndex)
        {
            var row = list.Rows[rowIndex];

            // Get the Pegawai data from the row
            int id = Convert.ToInt32(row.Cells["Id"].Value);  // assuming Name="Id"
            string name = row.Cells["Name"].Value.ToString();
            int age = Convert.ToInt32(row.Cells["Age"].Value);
            string gender = row.Cells["Gender"].Value.ToString();

            // Create a new form
            Form editForm = new Form
            {
                Size = new Size(300, 250),
                StartPosition = FormStartPosition.CenterParent,
                Text = "Edit Pegawai"
            };

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 2,
                Padding = new Padding(10),
                AutoSize = true
            };

            // Name
            panel.Controls.Add(new Label { Text = "Name", Dock = DockStyle.Fill });
            TextBox nameTextBox = new TextBox { Text = name, Dock = DockStyle.Fill };
            panel.Controls.Add(nameTextBox);

            // Age
            panel.Controls.Add(new Label { Text = "Age", Dock = DockStyle.Fill });
            NumericUpDown ageNumeric = new NumericUpDown { Value = age, Dock = DockStyle.Fill, Minimum = 0, Maximum = 100 };
            panel.Controls.Add(ageNumeric);

            // Gender
            panel.Controls.Add(new Label { Text = "Gender", Dock = DockStyle.Fill });
            ComboBox genderCombo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            genderCombo.Items.AddRange(new string[] { "Man", "Woman" });
            genderCombo.SelectedItem = gender;
            panel.Controls.Add(genderCombo);

            // Save button
            Button saveButton = new Button { Text = "Save", Dock = DockStyle.Fill };
            panel.Controls.Add(saveButton);

            // Cancel button
            Button cancelButton = new Button { Text = "Cancel", Dock = DockStyle.Fill };
            panel.Controls.Add(cancelButton);

            editForm.Controls.Add(panel);

            // Event handlers
            cancelButton.Click += (s, e) => editForm.Close();

            saveButton.Click += async (s, e) =>
            {
                try
                {
                    Models.Pegawai updated = new Models.Pegawai
                    {
                        Name = nameTextBox.Text,
                        Age = decimal.ToInt32(ageNumeric.Value),
                        Gender = genderCombo.SelectedItem.ToString()
                    };

                    await _services.Update_Pegawai(id, updated); // pass id + Pegawai
                    await LoadData(); // refresh grid
                    MessageBox.Show("Pegawai updated successfully!");
                    editForm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };


            editForm.ShowDialog();
        }


    }
}
