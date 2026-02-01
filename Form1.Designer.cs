namespace menustripmelisa
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            hesaplamaToolStripMenuItem = new ToolStripMenuItem();
            tarayiciToolStripMenuItem = new ToolStripMenuItem();
            adminToolStripMenuItem = new ToolStripMenuItem();
            matematikToolStripMenuItem = new ToolStripMenuItem();
            diziToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { adminToolStripMenuItem, hesaplamaToolStripMenuItem, tarayiciToolStripMenuItem, matematikToolStripMenuItem, diziToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hesaplamaToolStripMenuItem
            // 
            hesaplamaToolStripMenuItem.Enabled = false;
            hesaplamaToolStripMenuItem.Name = "hesaplamaToolStripMenuItem";
            hesaplamaToolStripMenuItem.Size = new Size(98, 24);
            hesaplamaToolStripMenuItem.Text = "Hesaplama";
            hesaplamaToolStripMenuItem.Click += hesaplamaToolStripMenuItem_Click;
            // 
            // tarayiciToolStripMenuItem
            // 
            tarayiciToolStripMenuItem.Enabled = false;
            tarayiciToolStripMenuItem.Name = "tarayiciToolStripMenuItem";
            tarayiciToolStripMenuItem.Size = new Size(72, 24);
            tarayiciToolStripMenuItem.Text = "Tarayıcı";
            tarayiciToolStripMenuItem.Click += tarayıcıToolStripMenuItem_Click;
            // 
            // adminToolStripMenuItem
            // 
            adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            adminToolStripMenuItem.Size = new Size(67, 24);
            adminToolStripMenuItem.Text = "Admin";
            adminToolStripMenuItem.Click += adminToolStripMenuItem_Click;
            // 
            // matematikToolStripMenuItem
            // 
            matematikToolStripMenuItem.Enabled = false;
            matematikToolStripMenuItem.Name = "matematikToolStripMenuItem";
            matematikToolStripMenuItem.Size = new Size(94, 24);
            matematikToolStripMenuItem.Text = "Matematik";
            matematikToolStripMenuItem.Click += matematikToolStripMenuItem_Click;
            // 
            // diziToolStripMenuItem
            // 
            diziToolStripMenuItem.Enabled = false;
            diziToolStripMenuItem.Name = "diziToolStripMenuItem";
            diziToolStripMenuItem.Size = new Size(49, 24);
            diziToolStripMenuItem.Text = "Dizi";
            diziToolStripMenuItem.Click += diziToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem adminToolStripMenuItem;
        public ToolStripMenuItem hesaplamaToolStripMenuItem;
        public ToolStripMenuItem tarayiciToolStripMenuItem;
        public ToolStripMenuItem matematikToolStripMenuItem;
        public ToolStripMenuItem diziToolStripMenuItem;
    }
}
