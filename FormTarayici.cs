using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

namespace menustripmelisa
{
    public partial class FormTarayici : Form
    {
        WebBrowser web = new WebBrowser();

        public FormTarayici()
        {
            InitializeComponent();

            web.Dock = DockStyle.Fill;
            this.Controls.Add(web);

            web.Navigate("https://www.google.com");
        }

        private void FormTarayici_Load(object sender, EventArgs e)
        {
        }
    }
}