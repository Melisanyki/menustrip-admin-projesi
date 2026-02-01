using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace menustripmelisa
{
    public partial class FormDizi : Form
    {
        public FormDizi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                // kullandığım dizi
                int[] sayilar = { 10, 5, 88, 24, 61, 3 };


                int enBuyuk = sayilar.Max();
                int enKucuk = sayilar.Min();

                label1.Text = "En Büyük Sayı: " + enBuyuk;
                label2.Text = "En Küçük Sayı: " + enKucuk;
            }
        }

        private void FormDizi_Load(object sender, EventArgs e)
        {

        }
    }
}
