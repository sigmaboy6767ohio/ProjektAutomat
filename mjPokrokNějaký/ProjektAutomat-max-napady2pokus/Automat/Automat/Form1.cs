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
        //sfdgsdgsdf
        private RadioButton[] vyberovaTlacitka;

        public AUtomat()
        {
            InitializeComponent();

            vyberovaTlacitka = new RadioButton[]
            {
                kruhovyRadioButton1,kruhovyRadioButton2,kruhovyRadioButton3,kruhovyRadioButton4,kruhovyRadioButton5,kruhovyRadioButton6,
                kruhovyRadioButton7,kruhovyRadioButton8,kruhovyRadioButton9,kruhovyRadioButton10,
            };
            for (int i = 0; i < vyberovaTlacitka.Length; i++)
            {
                vyberovaTlacitka[i].Tag = 5 + (i + 1) * 10;
            }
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

        private void displejTB_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void Tlacitko_CheckedChanged(object sender, EventArgs e)
        {
            foreach (var item in vyberov)
            {
                
            }
        }
    }
}
