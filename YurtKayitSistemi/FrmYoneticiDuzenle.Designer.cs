namespace YurtKayitSistemi
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            yoneticiid = new TextBox();
            txtkullaniciadi = new TextBox();
            txtkullanicisifre = new TextBox();
            btnkaydet = new Button();
            btnsil = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 32);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 0;
            label1.Text = "Yönetici id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 78);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 0;
            label2.Text = "Kullanıcı Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 120);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 0;
            label3.Text = "Şifre:";
            // 
            // yoneticiid
            // 
            yoneticiid.Location = new Point(133, 31);
            yoneticiid.Name = "yoneticiid";
            yoneticiid.Size = new Size(295, 27);
            yoneticiid.TabIndex = 1;
            // 
            // txtkullaniciadi
            // 
            txtkullaniciadi.Location = new Point(133, 78);
            txtkullaniciadi.Name = "txtkullaniciadi";
            txtkullaniciadi.Size = new Size(295, 27);
            txtkullaniciadi.TabIndex = 1;
            // 
            // txtkullanicisifre
            // 
            txtkullanicisifre.Location = new Point(133, 117);
            txtkullanicisifre.Name = "txtkullanicisifre";
            txtkullanicisifre.Size = new Size(295, 27);
            txtkullanicisifre.TabIndex = 1;
            // 
            // btnkaydet
            // 
            btnkaydet.Location = new Point(171, 162);
            btnkaydet.Name = "btnkaydet";
            btnkaydet.Size = new Size(94, 29);
            btnkaydet.TabIndex = 2;
            btnkaydet.Text = "Kaydet";
            btnkaydet.UseVisualStyleBackColor = true;
            btnkaydet.Click += btnkaydet_Click;
            // 
            // btnsil
            // 
            btnsil.Location = new Point(314, 162);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(94, 29);
            btnsil.TabIndex = 2;
            btnsil.Text = "Sil";
            btnsil.UseVisualStyleBackColor = true;
            btnsil.Click += btnsil_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(49, 210);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(407, 188);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(507, 426);
            Controls.Add(dataGridView1);
            Controls.Add(btnsil);
            Controls.Add(btnkaydet);
            Controls.Add(txtkullanicisifre);
            Controls.Add(txtkullaniciadi);
            Controls.Add(yoneticiid);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox yoneticiid;
        private TextBox txtkullaniciadi;
        private TextBox txtkullanicisifre;
        private Button btnkaydet;
        private Button btnsil;
        private DataGridView dataGridView1;
    }
}