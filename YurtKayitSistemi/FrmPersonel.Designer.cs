namespace YurtKayitSistemi
{
    partial class FrmPersonel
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
            txtpersonelid = new TextBox();
            label1 = new Label();
            txtpersonelad = new TextBox();
            label2 = new Label();
            txtgorev = new TextBox();
            label3 = new Label();
            btnkaydet = new Button();
            btnsil = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtpersonelid
            // 
            txtpersonelid.Enabled = false;
            txtpersonelid.Location = new Point(186, 34);
            txtpersonelid.Name = "txtpersonelid";
            txtpersonelid.Size = new Size(313, 27);
            txtpersonelid.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.2000008F);
            label1.Location = new Point(34, 34);
            label1.Name = "label1";
            label1.Size = new Size(133, 27);
            label1.TabIndex = 2;
            label1.Text = "Personel id:";
            // 
            // txtpersonelad
            // 
            txtpersonelad.Location = new Point(186, 80);
            txtpersonelad.Name = "txtpersonelad";
            txtpersonelad.Size = new Size(313, 27);
            txtpersonelad.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F);
            label2.Location = new Point(34, 80);
            label2.Name = "label2";
            label2.Size = new Size(138, 27);
            label2.TabIndex = 4;
            label2.Text = "Personel ad:";
            // 
            // txtgorev
            // 
            txtgorev.Location = new Point(186, 125);
            txtgorev.Name = "txtgorev";
            txtgorev.Size = new Size(313, 27);
            txtgorev.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 13.2000008F);
            label3.Location = new Point(6, 123);
            label3.Name = "label3";
            label3.Size = new Size(168, 27);
            label3.TabIndex = 6;
            label3.Text = "Personel görev:";
            // 
            // btnkaydet
            // 
            btnkaydet.Location = new Point(186, 179);
            btnkaydet.Name = "btnkaydet";
            btnkaydet.Size = new Size(138, 29);
            btnkaydet.TabIndex = 8;
            btnkaydet.Text = "kaydet";
            btnkaydet.UseVisualStyleBackColor = true;
            btnkaydet.Click += btnkaydet_Click;
            // 
            // btnsil
            // 
            btnsil.Location = new Point(357, 179);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(142, 29);
            btnsil.TabIndex = 8;
            btnsil.Text = "Sil";
            btnsil.UseVisualStyleBackColor = true;
            btnsil.Click += btnsil_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(61, 226);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(445, 188);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // FrmPersonel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(561, 504);
            Controls.Add(dataGridView1);
            Controls.Add(btnsil);
            Controls.Add(btnkaydet);
            Controls.Add(txtgorev);
            Controls.Add(label3);
            Controls.Add(txtpersonelad);
            Controls.Add(label2);
            Controls.Add(txtpersonelid);
            Controls.Add(label1);
            Name = "FrmPersonel";
            Text = "Personel Ad:";
            Load += FrmPersonel_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtpersonelid;
        private Label label1;
        private TextBox txtpersonelad;
        private Label label2;
        private TextBox txtgorev;
        private Label label3;
        private Button btnkaydet;
        private Button btnsil;
        private DataGridView dataGridView1;
    }
}