namespace YurtKayitSistemi
{
    partial class FrmGelirİstatistik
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
            lblpara = new Label();
            label2 = new Label();
            cmbay = new ComboBox();
            label3 = new Label();
            lblAykazanc = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 12F);
            label1.Location = new Point(543, 42);
            label1.Name = "label1";
            label1.Size = new Size(142, 24);
            label1.TabIndex = 0;
            label1.Text = "Kasadaki Para:";
            // 
            // lblpara
            // 
            lblpara.AutoSize = true;
            lblpara.Font = new Font("Georgia", 12F);
            lblpara.Location = new Point(702, 42);
            lblpara.Name = "lblpara";
            lblpara.Size = new Size(22, 24);
            lblpara.TabIndex = 0;
            lblpara.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 42);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 1;
            label2.Text = "Ay seçin:";
            // 
            // cmbay
            // 
            cmbay.FormattingEnabled = true;
            cmbay.Location = new Point(124, 39);
            cmbay.Name = "cmbay";
            cmbay.Size = new Size(151, 28);
            cmbay.TabIndex = 2;
            cmbay.SelectedIndexChanged += cmbay_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 12F);
            label3.Location = new Point(580, 85);
            label3.Name = "label3";
            label3.Size = new Size(105, 24);
            label3.TabIndex = 0;
            label3.Text = "Seçilen ay:";
            // 
            // lblAykazanc
            // 
            lblAykazanc.AutoSize = true;
            lblAykazanc.Font = new Font("Georgia", 12F);
            lblAykazanc.Location = new Point(702, 85);
            lblAykazanc.Name = "lblAykazanc";
            lblAykazanc.Size = new Size(22, 24);
            lblAykazanc.TabIndex = 0;
            lblAykazanc.Text = "0";
            // 
            // FrmGelirİstatistik
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbay);
            Controls.Add(label2);
            Controls.Add(lblAykazanc);
            Controls.Add(lblpara);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "FrmGelirİstatistik";
            Text = "FrmGelirİstatistik";
            Load += FrmGelirİstatistik_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblpara;
        private Label label2;
        private ComboBox cmbay;
        private Label label3;
        private Label lblAykazanc;
    }
}