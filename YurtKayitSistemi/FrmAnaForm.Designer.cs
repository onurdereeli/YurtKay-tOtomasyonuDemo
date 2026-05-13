namespace YurtKayitSistemi
{
    partial class FrmAnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            öğrenciEkleToolStripMenuItem = new ToolStripMenuItem();
            öğrenciEkleToolStripMenuItem1 = new ToolStripMenuItem();
            öğrenciSilToolStripMenuItem = new ToolStripMenuItem();
            öğrenciDüzenleToolStripMenuItem = new ToolStripMenuItem();
            bölümlerToolStripMenuItem = new ToolStripMenuItem();
            bölümEkleToolStripMenuItem = new ToolStripMenuItem();
            bölümdüzenleToolStripMenuItem = new ToolStripMenuItem();
            ödemelerToolStripMenuItem = new ToolStripMenuItem();
            ödemeAlToolStripMenuItem = new ToolStripMenuItem();
            giderlerToolStripMenuItem = new ToolStripMenuItem();
            giderEkleToolStripMenuItem = new ToolStripMenuItem();
            giderListesiToolStripMenuItem = new ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new ToolStripMenuItem();
            yöneticiToolStripMenuItem = new ToolStripMenuItem();
            şifreToolStripMenuItem = new ToolStripMenuItem();
            personelDüzenleToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { öğrenciEkleToolStripMenuItem, bölümlerToolStripMenuItem, ödemelerToolStripMenuItem, giderlerToolStripMenuItem, istatistiklerToolStripMenuItem, yöneticiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(983, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // öğrenciEkleToolStripMenuItem
            // 
            öğrenciEkleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { öğrenciEkleToolStripMenuItem1, öğrenciSilToolStripMenuItem, öğrenciDüzenleToolStripMenuItem });
            öğrenciEkleToolStripMenuItem.Name = "öğrenciEkleToolStripMenuItem";
            öğrenciEkleToolStripMenuItem.Size = new Size(92, 24);
            öğrenciEkleToolStripMenuItem.Text = "Öğrenciler";
            öğrenciEkleToolStripMenuItem.Click += öğrenciEkleToolStripMenuItem_Click;
            // 
            // öğrenciEkleToolStripMenuItem1
            // 
            öğrenciEkleToolStripMenuItem1.Name = "öğrenciEkleToolStripMenuItem1";
            öğrenciEkleToolStripMenuItem1.Size = new Size(224, 26);
            öğrenciEkleToolStripMenuItem1.Text = "Öğrenci Ekle";
            öğrenciEkleToolStripMenuItem1.Click += öğrenciEkleToolStripMenuItem1_Click;
            // 
            // öğrenciSilToolStripMenuItem
            // 
            öğrenciSilToolStripMenuItem.Name = "öğrenciSilToolStripMenuItem";
            öğrenciSilToolStripMenuItem.Size = new Size(224, 26);
            öğrenciSilToolStripMenuItem.Text = "Öğrenci Listesi";
            öğrenciSilToolStripMenuItem.Click += öğrenciSilToolStripMenuItem_Click;
            // 
            // öğrenciDüzenleToolStripMenuItem
            // 
            öğrenciDüzenleToolStripMenuItem.Name = "öğrenciDüzenleToolStripMenuItem";
            öğrenciDüzenleToolStripMenuItem.Size = new Size(224, 26);
            öğrenciDüzenleToolStripMenuItem.Text = "Öğrenci Sil";
            öğrenciDüzenleToolStripMenuItem.Click += öğrenciDüzenleToolStripMenuItem_Click;
            // 
            // bölümlerToolStripMenuItem
            // 
            bölümlerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { bölümEkleToolStripMenuItem, bölümdüzenleToolStripMenuItem });
            bölümlerToolStripMenuItem.Name = "bölümlerToolStripMenuItem";
            bölümlerToolStripMenuItem.Size = new Size(83, 24);
            bölümlerToolStripMenuItem.Text = "Bölümler";
            // 
            // bölümEkleToolStripMenuItem
            // 
            bölümEkleToolStripMenuItem.Name = "bölümEkleToolStripMenuItem";
            bölümEkleToolStripMenuItem.Size = new Size(193, 26);
            bölümEkleToolStripMenuItem.Text = "Bölüm Ekle";
            bölümEkleToolStripMenuItem.Click += bölümEkleToolStripMenuItem_Click;
            // 
            // bölümdüzenleToolStripMenuItem
            // 
            bölümdüzenleToolStripMenuItem.Name = "bölümdüzenleToolStripMenuItem";
            bölümdüzenleToolStripMenuItem.Size = new Size(193, 26);
            bölümdüzenleToolStripMenuItem.Text = "Bölüm Düzenle";
            bölümdüzenleToolStripMenuItem.Click += bölümdüzenleToolStripMenuItem_Click;
            // 
            // ödemelerToolStripMenuItem
            // 
            ödemelerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ödemeAlToolStripMenuItem });
            ödemelerToolStripMenuItem.Name = "ödemelerToolStripMenuItem";
            ödemelerToolStripMenuItem.Size = new Size(89, 24);
            ödemelerToolStripMenuItem.Text = "Ödemeler";
            // 
            // ödemeAlToolStripMenuItem
            // 
            ödemeAlToolStripMenuItem.Name = "ödemeAlToolStripMenuItem";
            ödemeAlToolStripMenuItem.Size = new Size(159, 26);
            ödemeAlToolStripMenuItem.Text = "Ödeme Al";
            ödemeAlToolStripMenuItem.Click += ödemeAlToolStripMenuItem_Click;
            // 
            // giderlerToolStripMenuItem
            // 
            giderlerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { giderEkleToolStripMenuItem, giderListesiToolStripMenuItem });
            giderlerToolStripMenuItem.Name = "giderlerToolStripMenuItem";
            giderlerToolStripMenuItem.Size = new Size(76, 24);
            giderlerToolStripMenuItem.Text = "Giderler";
            // 
            // giderEkleToolStripMenuItem
            // 
            giderEkleToolStripMenuItem.Name = "giderEkleToolStripMenuItem";
            giderEkleToolStripMenuItem.Size = new Size(172, 26);
            giderEkleToolStripMenuItem.Text = "Gider Ekle";
            giderEkleToolStripMenuItem.Click += giderEkleToolStripMenuItem_Click;
            // 
            // giderListesiToolStripMenuItem
            // 
            giderListesiToolStripMenuItem.Name = "giderListesiToolStripMenuItem";
            giderListesiToolStripMenuItem.Size = new Size(172, 26);
            giderListesiToolStripMenuItem.Text = "Gider Listesi";
            giderListesiToolStripMenuItem.Click += giderListesiToolStripMenuItem_Click;
            // 
            // istatistiklerToolStripMenuItem
            // 
            istatistiklerToolStripMenuItem.Name = "istatistiklerToolStripMenuItem";
            istatistiklerToolStripMenuItem.Size = new Size(94, 24);
            istatistiklerToolStripMenuItem.Text = "İstatistikler";
            istatistiklerToolStripMenuItem.Click += istatistiklerToolStripMenuItem_Click;
            // 
            // yöneticiToolStripMenuItem
            // 
            yöneticiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { şifreToolStripMenuItem, personelDüzenleToolStripMenuItem });
            yöneticiToolStripMenuItem.Name = "yöneticiToolStripMenuItem";
            yöneticiToolStripMenuItem.Size = new Size(75, 24);
            yöneticiToolStripMenuItem.Text = "Yönetici";
            // 
            // şifreToolStripMenuItem
            // 
            şifreToolStripMenuItem.Name = "şifreToolStripMenuItem";
            şifreToolStripMenuItem.Size = new Size(205, 26);
            şifreToolStripMenuItem.Text = "Şifre İşlemleri";
            şifreToolStripMenuItem.Click += şifreToolStripMenuItem_Click;
            // 
            // personelDüzenleToolStripMenuItem
            // 
            personelDüzenleToolStripMenuItem.Name = "personelDüzenleToolStripMenuItem";
            personelDüzenleToolStripMenuItem.Size = new Size(205, 26);
            personelDüzenleToolStripMenuItem.Text = "Personel Düzenle";
            personelDüzenleToolStripMenuItem.Click += personelDüzenleToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(26, 48);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(804, 437);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(865, 66);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(897, 121);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "label1";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // FrmAnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(983, 512);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmAnaForm";
            Text = "FrmAnaForm";
            Load += FrmAnaForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem öğrenciEkleToolStripMenuItem;
        private ToolStripMenuItem öğrenciEkleToolStripMenuItem1;
        private ToolStripMenuItem öğrenciSilToolStripMenuItem;
        private ToolStripMenuItem bölümlerToolStripMenuItem;
        private ToolStripMenuItem ödemelerToolStripMenuItem;
        private ToolStripMenuItem giderlerToolStripMenuItem;
        private ToolStripMenuItem istatistiklerToolStripMenuItem;
        private ToolStripMenuItem öğrenciDüzenleToolStripMenuItem;
        private ToolStripMenuItem bölümEkleToolStripMenuItem;
        private ToolStripMenuItem bölümdüzenleToolStripMenuItem;
        private ToolStripMenuItem ödemeAlToolStripMenuItem;
        private ToolStripMenuItem giderEkleToolStripMenuItem;
        private ToolStripMenuItem giderListesiToolStripMenuItem;
        private ToolStripMenuItem yöneticiToolStripMenuItem;
        private ToolStripMenuItem şifreToolStripMenuItem;
        private ToolStripMenuItem personelDüzenleToolStripMenuItem;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer timer1;
    }
}