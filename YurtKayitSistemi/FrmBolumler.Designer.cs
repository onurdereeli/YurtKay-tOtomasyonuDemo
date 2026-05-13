namespace YurtKayitSistemi
{
    partial class FrmBolumler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBolumler));
            pcbbolumekle = new PictureBox();
            pcbbolumsil = new PictureBox();
            pcbbolumedit = new PictureBox();
            label1 = new Label();
            txtbolumid = new TextBox();
            txtbolumadi = new TextBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pcbbolumekle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbbolumsil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbbolumedit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pcbbolumekle
            // 
            pcbbolumekle.BackColor = SystemColors.Control;
            pcbbolumekle.Image = (Image)resources.GetObject("pcbbolumekle.Image");
            pcbbolumekle.Location = new Point(307, 12);
            pcbbolumekle.Name = "pcbbolumekle";
            pcbbolumekle.Size = new Size(135, 111);
            pcbbolumekle.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbbolumekle.TabIndex = 0;
            pcbbolumekle.TabStop = false;
            toolTip1.SetToolTip(pcbbolumekle, "Bölüm ekle");
            pcbbolumekle.Click += pcbbolumekle_Click;
            // 
            // pcbbolumsil
            // 
            pcbbolumsil.Image = (Image)resources.GetObject("pcbbolumsil.Image");
            pcbbolumsil.Location = new Point(469, 12);
            pcbbolumsil.Name = "pcbbolumsil";
            pcbbolumsil.Size = new Size(140, 111);
            pcbbolumsil.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbbolumsil.TabIndex = 0;
            pcbbolumsil.TabStop = false;
            toolTip1.SetToolTip(pcbbolumsil, "Bölüm Sil");
            pcbbolumsil.Click += pcbbolumsil_Click;
            // 
            // pcbbolumedit
            // 
            pcbbolumedit.BackColor = SystemColors.Control;
            pcbbolumedit.Image = (Image)resources.GetObject("pcbbolumedit.Image");
            pcbbolumedit.Location = new Point(637, 12);
            pcbbolumedit.Name = "pcbbolumedit";
            pcbbolumedit.Size = new Size(143, 111);
            pcbbolumedit.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbbolumedit.TabIndex = 0;
            pcbbolumedit.TabStop = false;
            toolTip1.SetToolTip(pcbbolumedit, "Bölüm değiştir");
            pcbbolumedit.Click += pcbbolumedit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(19, 37);
            label1.Name = "label1";
            label1.Size = new Size(118, 27);
            label1.TabIndex = 1;
            label1.Text = "Bölüm ID:";
            // 
            // txtbolumid
            // 
            txtbolumid.Enabled = false;
            txtbolumid.HideSelection = false;
            txtbolumid.Location = new Point(152, 39);
            txtbolumid.Name = "txtbolumid";
            txtbolumid.Size = new Size(125, 27);
            txtbolumid.TabIndex = 2;
            // 
            // txtbolumadi
            // 
            txtbolumadi.Location = new Point(152, 89);
            txtbolumadi.Name = "txtbolumadi";
            txtbolumadi.Size = new Size(125, 27);
            txtbolumadi.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(4, 87);
            label2.Name = "label2";
            label2.Size = new Size(133, 27);
            label2.TabIndex = 3;
            label2.Text = "Bölüm ADI:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(4, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(789, 276);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // FrmBolumler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(792, 458);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(txtbolumadi);
            Controls.Add(txtbolumid);
            Controls.Add(label1);
            Controls.Add(pcbbolumedit);
            Controls.Add(pcbbolumsil);
            Controls.Add(pcbbolumekle);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBolumler";
            Text = ">";
            Load += FrmBolumler_Load;
            ((System.ComponentModel.ISupportInitialize)pcbbolumekle).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbbolumsil).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbbolumedit).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcbbolumekle;
        private PictureBox pcbbolumsil;
        private PictureBox pcbbolumedit;
        private Label label1;
        private TextBox txtbolumid;
        private TextBox txtbolumadi;
        private Label label2;
        private DataGridView dataGridView1;
        private ToolTip toolTip1;
    }
}