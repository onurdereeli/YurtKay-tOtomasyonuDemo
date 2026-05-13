namespace YurtKayitSistemi
{
    partial class FrmÖgrKayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmÖgrKayit));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtad = new TextBox();
            txtsoyad = new TextBox();
            msktxttc = new MaskedTextBox();
            msktxttel = new MaskedTextBox();
            msktxtdogum = new MaskedTextBox();
            cmbboxbolum = new ComboBox();
            label11 = new Label();
            msktxtboxmail = new MaskedTextBox();
            cmbboxodano = new ComboBox();
            msktxtboxveliadsoyad = new MaskedTextBox();
            msktxtboxvelitel = new MaskedTextBox();
            rchtxtboxadres = new RichTextBox();
            btnögrencikaydet = new Button();
            label12 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(95, 50);
            label1.Name = "label1";
            label1.Size = new Size(133, 27);
            label1.TabIndex = 0;
            label1.Text = "Öğrenci Ad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F);
            label2.Location = new Point(62, 100);
            label2.Name = "label2";
            label2.Size = new Size(166, 27);
            label2.TabIndex = 0;
            label2.Text = "Öğrenci Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 13.2000008F);
            label3.Location = new Point(99, 143);
            label3.Name = "label3";
            label3.Size = new Size(129, 27);
            label3.TabIndex = 0;
            label3.Text = "Öğrenci Tc:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 13.2000008F);
            label4.Location = new Point(47, 192);
            label4.Name = "label4";
            label4.Size = new Size(181, 27);
            label4.TabIndex = 0;
            label4.Text = "Öğrenci Telefon:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 13.2000008F);
            label5.Location = new Point(49, 242);
            label5.Name = "label5";
            label5.Size = new Size(179, 27);
            label5.TabIndex = 0;
            label5.Text = "Öğrenci Doğum:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 13.2000008F);
            label6.Location = new Point(56, 285);
            label6.Name = "label6";
            label6.Size = new Size(172, 27);
            label6.TabIndex = 0;
            label6.Text = "Öğrenci Bölüm:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Georgia", 13.2000008F);
            label7.Location = new Point(49, 376);
            label7.Name = "label7";
            label7.Size = new Size(179, 27);
            label7.TabIndex = 0;
            label7.Text = "Öğrenci Oda no:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Georgia", 13.2000008F);
            label8.Location = new Point(62, 416);
            label8.Name = "label8";
            label8.Size = new Size(166, 27);
            label8.TabIndex = 0;
            label8.Text = "Veli Ad Soyad: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Georgia", 13.2000008F);
            label9.Location = new Point(87, 459);
            label9.Name = "label9";
            label9.Size = new Size(141, 27);
            label9.TabIndex = 0;
            label9.Text = "Veli Telefon:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Georgia", 13.2000008F);
            label10.Location = new Point(151, 502);
            label10.Name = "label10";
            label10.Size = new Size(77, 27);
            label10.TabIndex = 0;
            label10.Text = "Adres:";
            // 
            // txtad
            // 
            txtad.Location = new Point(241, 50);
            txtad.Name = "txtad";
            txtad.Size = new Size(315, 27);
            txtad.TabIndex = 1;
            txtad.TextChanged += txtad_TextChanged;
            // 
            // txtsoyad
            // 
            txtsoyad.Location = new Point(241, 100);
            txtsoyad.Name = "txtsoyad";
            txtsoyad.Size = new Size(315, 27);
            txtsoyad.TabIndex = 1;
            txtsoyad.TextChanged += txtsoyad_TextChanged;
            // 
            // msktxttc
            // 
            msktxttc.Location = new Point(241, 145);
            msktxttc.Mask = "00000000000";
            msktxttc.Name = "msktxttc";
            msktxttc.Size = new Size(315, 27);
            msktxttc.TabIndex = 2;
            msktxttc.ValidatingType = typeof(int);
            // 
            // msktxttel
            // 
            msktxttel.Location = new Point(241, 192);
            msktxttel.Mask = "(999) 000-0000";
            msktxttel.Name = "msktxttel";
            msktxttel.Size = new Size(315, 27);
            msktxttel.TabIndex = 2;
            // 
            // msktxtdogum
            // 
            msktxtdogum.Location = new Point(241, 242);
            msktxtdogum.Mask = "00/00/0000";
            msktxtdogum.Name = "msktxtdogum";
            msktxtdogum.Size = new Size(315, 27);
            msktxtdogum.TabIndex = 2;
            msktxtdogum.ValidatingType = typeof(DateTime);
            // 
            // cmbboxbolum
            // 
            cmbboxbolum.FormattingEnabled = true;
            cmbboxbolum.Location = new Point(241, 284);
            cmbboxbolum.Name = "cmbboxbolum";
            cmbboxbolum.Size = new Size(315, 28);
            cmbboxbolum.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Georgia", 13.2000008F);
            label11.Location = new Point(162, 332);
            label11.Name = "label11";
            label11.Size = new Size(66, 27);
            label11.TabIndex = 0;
            label11.Text = "Mail:";
            // 
            // msktxtboxmail
            // 
            msktxtboxmail.Location = new Point(241, 332);
            msktxtboxmail.Name = "msktxtboxmail";
            msktxtboxmail.Size = new Size(315, 27);
            msktxtboxmail.TabIndex = 4;
            // 
            // cmbboxodano
            // 
            cmbboxodano.FormattingEnabled = true;
            cmbboxodano.Location = new Point(241, 378);
            cmbboxodano.Name = "cmbboxodano";
            cmbboxodano.Size = new Size(313, 28);
            cmbboxodano.TabIndex = 5;
            // 
            // msktxtboxveliadsoyad
            // 
            msktxtboxveliadsoyad.Location = new Point(241, 418);
            msktxtboxveliadsoyad.Name = "msktxtboxveliadsoyad";
            msktxtboxveliadsoyad.Size = new Size(315, 27);
            msktxtboxveliadsoyad.TabIndex = 2;
            msktxtboxveliadsoyad.MaskInputRejected += msktxtboxveliadsoyad_MaskInputRejected;
            // 
            // msktxtboxvelitel
            // 
            msktxtboxvelitel.Location = new Point(241, 461);
            msktxtboxvelitel.Mask = "(999) 000-0000";
            msktxtboxvelitel.Name = "msktxtboxvelitel";
            msktxtboxvelitel.Size = new Size(315, 27);
            msktxtboxvelitel.TabIndex = 6;
            // 
            // rchtxtboxadres
            // 
            rchtxtboxadres.Location = new Point(241, 504);
            rchtxtboxadres.Name = "rchtxtboxadres";
            rchtxtboxadres.Size = new Size(315, 97);
            rchtxtboxadres.TabIndex = 7;
            rchtxtboxadres.Text = "";
            // 
            // btnögrencikaydet
            // 
            btnögrencikaydet.Location = new Point(295, 624);
            btnögrencikaydet.Name = "btnögrencikaydet";
            btnögrencikaydet.Size = new Size(220, 96);
            btnögrencikaydet.TabIndex = 8;
            btnögrencikaydet.Text = "Kaydet";
            btnögrencikaydet.UseVisualStyleBackColor = true;
            btnögrencikaydet.Click += btnögrencikaydet_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(62, 565);
            label12.Name = "label12";
            label12.Size = new Size(58, 20);
            label12.TabIndex = 9;
            label12.Text = "label12";
            label12.Visible = false;
            // 
            // FrmÖgrKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(687, 774);
            Controls.Add(label12);
            Controls.Add(btnögrencikaydet);
            Controls.Add(rchtxtboxadres);
            Controls.Add(msktxtboxvelitel);
            Controls.Add(cmbboxodano);
            Controls.Add(msktxtboxmail);
            Controls.Add(cmbboxbolum);
            Controls.Add(msktxtboxveliadsoyad);
            Controls.Add(msktxtdogum);
            Controls.Add(msktxttel);
            Controls.Add(msktxttc);
            Controls.Add(txtsoyad);
            Controls.Add(txtad);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label10);
            Controls.Add(label4);
            Controls.Add(label9);
            Controls.Add(label3);
            Controls.Add(label8);
            Controls.Add(label2);
            Controls.Add(label11);
            Controls.Add(label7);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmÖgrKayit";
            Text = "Öğrenci kaydı";
            Load += FrmÖgrKayit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtad;
        private TextBox txtsoyad;
        private MaskedTextBox msktxttc;
        private MaskedTextBox msktxttel;
        private MaskedTextBox msktxtdogum;
        private ComboBox cmbboxbolum;
        private Label label11;
        private MaskedTextBox msktxtboxmail;
        private ComboBox cmbboxodano;
        private MaskedTextBox msktxtboxveliadsoyad;
        private MaskedTextBox msktxtboxvelitel;
        private RichTextBox rchtxtboxadres;
        private Button btnögrencikaydet;
        private Label label12;
    }
}
