namespace YurtKayitSistemi
{
    partial class FrmOdemeler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOdemeler));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtogrid = new TextBox();
            txtodenen = new TextBox();
            txtkalan = new TextBox();
            dataGridView1 = new DataGridView();
            btnodemeal = new Button();
            label4 = new Label();
            label6 = new Label();
            txtad = new TextBox();
            txtsoyad = new TextBox();
            txtodenenay = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.2000008F);
            label1.Location = new Point(-1, 25);
            label1.Name = "label1";
            label1.Size = new Size(125, 27);
            label1.TabIndex = 0;
            label1.Text = "Öğrenci id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F);
            label2.Location = new Point(25, 140);
            label2.Name = "label2";
            label2.Size = new Size(99, 27);
            label2.TabIndex = 0;
            label2.Text = "Ödenen:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 13.2000008F);
            label3.Location = new Point(44, 183);
            label3.Name = "label3";
            label3.Size = new Size(80, 27);
            label3.TabIndex = 0;
            label3.Text = "Kalan:";
            // 
            // txtogrid
            // 
            txtogrid.Enabled = false;
            txtogrid.Location = new Point(130, 25);
            txtogrid.Name = "txtogrid";
            txtogrid.Size = new Size(147, 27);
            txtogrid.TabIndex = 1;
            // 
            // txtodenen
            // 
            txtodenen.Location = new Point(130, 143);
            txtodenen.Name = "txtodenen";
            txtodenen.Size = new Size(147, 27);
            txtodenen.TabIndex = 1;
            // 
            // txtkalan
            // 
            txtkalan.Location = new Point(130, 183);
            txtkalan.Name = "txtkalan";
            txtkalan.Size = new Size(147, 27);
            txtkalan.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(313, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(558, 251);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btnodemeal
            // 
            btnodemeal.Location = new Point(130, 305);
            btnodemeal.Name = "btnodemeal";
            btnodemeal.Size = new Size(147, 29);
            btnodemeal.TabIndex = 3;
            btnodemeal.Text = "Ödeme al";
            btnodemeal.UseVisualStyleBackColor = true;
            btnodemeal.Click += btnodemeal_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 13.2000008F);
            label4.Location = new Point(77, 66);
            label4.Name = "label4";
            label4.Size = new Size(47, 27);
            label4.TabIndex = 0;
            label4.Text = "Ad:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 13.2000008F);
            label6.Location = new Point(44, 103);
            label6.Name = "label6";
            label6.Size = new Size(80, 27);
            label6.TabIndex = 0;
            label6.Text = "Soyad:";
            // 
            // txtad
            // 
            txtad.Enabled = false;
            txtad.Location = new Point(130, 66);
            txtad.Name = "txtad";
            txtad.Size = new Size(147, 27);
            txtad.TabIndex = 1;
            // 
            // txtsoyad
            // 
            txtsoyad.Enabled = false;
            txtsoyad.Location = new Point(130, 103);
            txtsoyad.Name = "txtsoyad";
            txtsoyad.Size = new Size(147, 27);
            txtsoyad.TabIndex = 1;
            // 
            // txtodenenay
            // 
            txtodenenay.Location = new Point(130, 228);
            txtodenenay.Name = "txtodenenay";
            txtodenenay.Size = new Size(147, 27);
            txtodenenay.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 13.2000008F);
            label5.Location = new Point(-4, 226);
            label5.Name = "label5";
            label5.Size = new Size(128, 27);
            label5.TabIndex = 4;
            label5.Text = "Ödenen ay:";
            // 
            // FrmOdemeler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(867, 411);
            Controls.Add(txtodenenay);
            Controls.Add(label5);
            Controls.Add(btnodemeal);
            Controls.Add(dataGridView1);
            Controls.Add(txtkalan);
            Controls.Add(txtodenen);
            Controls.Add(txtsoyad);
            Controls.Add(txtad);
            Controls.Add(txtogrid);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmOdemeler";
            Text = "Ödemeler";
            Load += FrmOdemeler_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtogrid;
        private TextBox txtodenen;
        private TextBox txtkalan;
        private DataGridView dataGridView1;
        private Button btnodemeal;
        private Label label4;
        private Label label6;
        private TextBox txtad;
        private TextBox txtsoyad;
        private TextBox txtodenenay;
        private Label label5;
    }
}