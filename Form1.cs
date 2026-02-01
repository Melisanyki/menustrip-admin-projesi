namespace menustripmelisa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void hesaplamaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHesap frm = new FormHesap();
            frm.Show();
        }

        private void tarayýcýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTarayici frm = new FormTarayici();
            frm.Show();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAdmin frm = new FormAdmin();
            frm.Show();
        }

        private void matematikToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMatematik frm = new FormMatematik();
            frm.Show();
        }

        private void diziToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDizi frm = new FormDizi();
            frm.Show();
        }

        private void toplamaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
