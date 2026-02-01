using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace menustripmelisa
{
    public partial class FormMatematik : Form
    {
        public FormMatematik()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double derece = Convert.ToDouble(textBox1.Text);
            double radyan = derece * (Math.PI / 180);
            MessageBox.Show("Sinüs Sonucu: " + Math.Sin(radyan));
        }

        private void FormMatematik_Load(object sender, EventArgs e)
        {

        }
    }
}
