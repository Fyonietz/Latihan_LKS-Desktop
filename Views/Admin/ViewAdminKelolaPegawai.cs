using Latihan_LKS_Desktop.Services.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Latihan_LKS_Desktop.Views.Admin
{
    public partial class ViewAdminKelolaPegawai : UserControl
    {
        private readonly AdminPegawaiServices _services = new AdminPegawaiServices();

        public event EventHandler PegawaiCreated;

        TextBox Name;
        NumericUpDown Age;
        TextBox Password;
        ComboBox Gender;
        public ViewAdminKelolaPegawai()
        {
            InitializeComponent();
            UiInit();
        }
        public void UiInit()
        {
            Panel main_panel = new Panel {
                Dock= DockStyle.Fill
            };
            this.Controls.Add(main_panel);

            TableLayoutPanel outer_panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                ColumnStyles = { new ColumnStyle(SizeType.Percent, 100F) },
                RowStyles = { new RowStyle(SizeType.Percent, 100F) }
            };
            main_panel.Controls.Add(outer_panel);

            TableLayoutPanel inner_panel = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(20),
            };

            outer_panel.Controls.Add(inner_panel);
            Label name_label = new Label
            {
                Text = "Name",
            };
            inner_panel.Controls.Add(name_label);
            Name = new TextBox {
                Width = 200
            };
            inner_panel.Controls.Add(Name);
            Label password_label = new Label
            {
                Text = "Password",
            };
            inner_panel.Controls.Add(password_label);
            Password = new TextBox
            {
                Width = 200
            };
            inner_panel.Controls.Add(Password);
            Label age_label = new Label
            {
                Text = "Age",
            };
            inner_panel.Controls.Add(age_label);
            Age = new NumericUpDown
            {
                Width = 200
            };
            inner_panel.Controls.Add(Age);
            Label gender_label = new Label
            {
                Text = "Gender",
            };
            inner_panel.Controls.Add(gender_label);
            Gender = new ComboBox
            {
                Width = 200
            };
            Gender.Items.AddRange(new string[]
            {
                "Man",
                "Woman"
            });
            Gender.DropDownStyle = ComboBoxStyle.DropDownList;
            inner_panel.Controls.Add(Gender);
            Button Create = new Button {
                Text="Create",
                Width = 200
            };
            Create.Click += Create_Click;
            inner_panel.Controls.Add(Create);
        }

        private async void Create_Click(object sender, EventArgs e)
        {
            try
            {
                Models.Pegawai pegawai = new Models.Pegawai
                {
                    Name = Name.Text,
                    Age = decimal.ToInt32(Age.Value),
                    Gender = Gender.SelectedItem.ToString(),

                };
                await _services.Create_Pegawai(pegawai, Password.Text);

                // notify subscribers (e.g. list view) to refresh
                PegawaiCreated?.Invoke(this, EventArgs.Empty);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
