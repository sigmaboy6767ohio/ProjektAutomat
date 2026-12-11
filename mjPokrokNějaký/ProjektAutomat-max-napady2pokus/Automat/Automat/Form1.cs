using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Automat
{
    public partial class AUtomat : Form
    {
        public AUtomat()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }





        //dávkovač cukruuuuuuuuuu.................
        private void bPlus_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(tbCukr.Text) < 5)
            {
                int cukr = Convert.ToInt32(tbCukr.Text) + 1;
                tbCukr.Text = cukr.ToString();
            }
        }

        private void bMinus_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(tbCukr.Text) > 0)
            {
                int cukr = Convert.ToInt32(tbCukr.Text) - 1;
                tbCukr.Text = cukr.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void OdebratBTN_Click(object sender, EventArgs e)
        {
            displejTB.Text = "Káva byla odebrána, děkujeme za nákup.";
            await Task.Delay(4000);
            Application.Restart();

        }

        private void roundedButton4_Click(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton7_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton9_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton10_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void kruhovyRadioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AUtomat_Load(object sender, EventArgs e)
        {

        }

        private void Turek_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void customLabel1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
