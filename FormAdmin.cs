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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "1234")
            {
                MessageBox.Show("Giriş Başarılı!");
                Form1 anaForm = (Form1)Application.OpenForms["Form1"];

                if (anaForm != null)
                {
                    anaForm.hesaplamaToolStripMenuItem.Enabled = true;
                    anaForm.tarayiciToolStripMenuItem.Enabled = true;
                    anaForm.matematikToolStripMenuItem.Enabled = true;
                    anaForm.diziToolStripMenuItem.Enabled = true;
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
            }
        }
    }
}
