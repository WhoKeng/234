using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Test
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
            TraPhiLabel.Text = "0";
            KhongTraPhiLabel.Text = "0";
            TienThuDuocLabel.Text = "0";
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult temp = MessageBox.Show("Exit?", "Confirm?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (temp == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void mainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 'n' || e.KeyChar == 'N')
            {
                TraPhiLabel.Text = $"{int.Parse(TraPhiLabel.Text) + 1}";
                TienThuDuocLabel.Text = $"{double.Parse(TienThuDuocLabel.Text) + 0.5}";
            }

            if(e.KeyChar == 'p' || e.KeyChar == 'P')
            {
                KhongTraPhiLabel.Text = $"{int.Parse(KhongTraPhiLabel.Text) + 1}";
            }    
        }    
    }
}
