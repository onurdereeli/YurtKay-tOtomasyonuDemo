namespace YurtKayitSistemi
{
    partial class FrmAdminGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdminGiris));
            label1 = new Label();
            btnsifre = new Button();
            txtkullaniciadi = new TextBox();
            label2 = new Label();
            txtkullanicisifre = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(43, 80);
            label1.Name = "label1";
            label1.Size = new Size(129, 24);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı adı:";
            // 
            // btnsifre
            // 
            btnsifre.Location = new Point(227, 189);
            btnsifre.Name = "btnsifre";
            btnsifre.Size = new Size(94, 29);
            btnsifre.TabIndex = 1;
            btnsifre.Text = "Giriş yap";
            btnsifre.UseVisualStyleBackColor = true;
            btnsifre.Click += btnsifre_Click;
            // 
            // txtkullaniciadi
            // 
            txtkullaniciadi.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtkullaniciadi.Location = new Point(187, 74);
            txtkullaniciadi.Name = "txtkullaniciadi";
            txtkullaniciadi.Size = new Size(163, 30);
            txtkullaniciadi.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(114, 133);
            label2.Name = "label2";
            label2.Size = new Size(58, 24);
            label2.TabIndex = 0;
            label2.Text = "Şifre:";
            // 
            // txtkullanicisifre
            // 
            txtkullanicisifre.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtkullanicisifre.Location = new Point(187, 127);
            txtkullanicisifre.Name = "txtkullanicisifre";
            txtkullanicisifre.Size = new Size(163, 30);
            txtkullanicisifre.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(43, 24);
            label3.Name = "label3";
            label3.Size = new Size(351, 28);
            label3.TabIndex = 3;
            label3.Text = "Öğrenci Yurt kayıt otomasyon Sistemi";
            // 
            // FrmAdminGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(451, 251);
            Controls.Add(label3);
            Controls.Add(txtkullanicisifre);
            Controls.Add(txtkullaniciadi);
            Controls.Add(btnsifre);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmAdminGiris";
            Text = "Admin giriş";
            Load += FrmAdminGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnsifre;
        private TextBox txtkullaniciadi;
        private Label label2;
        private TextBox txtkullanicisifre;
        private Label label3;
    }
}