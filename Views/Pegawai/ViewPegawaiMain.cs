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
            TextBox sample = new TextBox
                {
                    Text = "Pegawai Pages"
                };
            this.Controls.Add(sample);
        }
    }
}
