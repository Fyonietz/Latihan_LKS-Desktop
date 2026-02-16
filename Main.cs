using Latihan_LKS_Desktop.Models;
using Latihan_LKS_Desktop.Views.Admin;
using Latihan_LKS_Desktop.Views.Pegawai;
using System.ComponentModel;

namespace Latihan_LKS_Desktop
{
    public partial class Main : Form
    {
        private readonly Services.Auth.AuthServices _authServices = new Services.Auth.AuthServices();
        private BindingList<Login> _login = new BindingList<Login>();
        private BindingSource _loginBinding = new BindingSource();
        Panel main_panel;
        Panel headerPanel;
        Panel contentPanel;
        TextBox input_name;
        TextBox input_password;
        public Main()
        {
            InitializeComponent();
            LoginForm();
        }
        private void LoginForm()
        {
            if (main_panel == null)
            {
                main_panel = new Panel { Dock = DockStyle.Fill };
                this.Controls.Add(main_panel);
            }
            else
            {
                main_panel.Controls.Clear();
            }
            TableLayoutPanel outer_panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                ColumnStyles = { new ColumnStyle(SizeType.Percent, 100F) },
                RowStyles = { new RowStyle(SizeType.Percent, 100F) }

            };
            TableLayoutPanel login_panel = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(20),
            };
            Label label_name = new Label { Text = "Name", AutoSize = true };
             input_name = new TextBox { Width = 200 };

            Label label_password = new Label { Text = "Password", AutoSize = true };
             input_password = new TextBox { UseSystemPasswordChar = true, Width = 200 };
            _loginBinding.DataSource = _login;
            input_name.DataBindings.Add("Text", _loginBinding, "Name", false, DataSourceUpdateMode.OnPropertyChanged);
            input_password.DataBindings.Add("Text", _loginBinding, "Password", false, DataSourceUpdateMode.OnPropertyChanged);
            Button login = new Button { Text = "Login", Width = 200, Height = 30, };
           
             login.Click += Login_OnClick;
     
            login_panel.Controls.Add(label_name);
            login_panel.Controls.Add(input_name);
            login_panel.Controls.Add(label_password);
            login_panel.Controls.Add(input_password);
            login_panel.Controls.Add(login);


            login_panel.Anchor = AnchorStyles.None;
            outer_panel.Controls.Add(login_panel, 0, 0);

            main_panel.Controls.Add(outer_panel);

        }

        private async void Login_OnClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input_name.Text) || string.IsNullOrEmpty(input_password.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            Login login = new Login
            {
                Name = input_name.Text,
                Password = input_password.Text
            };
            //Login login = new Login
            //{
            //    Name = "Admin",
            //    Password = "ggmu"
            //};
            _login.Add(login);
            var response = await _authServices.Login(login);

            if (response == null)
            {
                // Login failed or something went wrong
                LoginForm();
                return; // stop further processing
            }

            if (response.Role == "Admin")
            {
                ShowPage(new ViewAdminMain());
            }
            else if (response.Role == "Pegawai")
            {
                ShowPage(new ViewPegawaiMain());
            }
        }
        private void ShowPage(UserControl uc)
        {
            // Clear current content
            main_panel.Controls.Clear();

            // Create header with Logout button
            headerPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8) };
            var logout = new Button { Text = "Logout", Width = 80, Height = 28, Dock = DockStyle.Right };
            logout.Click += Logout_OnClick;
            headerPanel.Controls.Add(logout);

            // Create content panel and add the requested UserControl
            contentPanel = new Panel { Dock = DockStyle.Fill };
            uc.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(uc);

            // Add panels to main_panel: header on top, content fills rest
            main_panel.Controls.Add(contentPanel);
            main_panel.Controls.Add(headerPanel);
        }

        private void Logout_OnClick(object? sender, EventArgs e)
        {
            // Clear any session/state and return to login form
            _login.Clear();
            LoginForm();
        }
    }
}
