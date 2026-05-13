namespace YurtKayitSistemi
{
    partial class FrmOgrDuzenle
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
            label12 = new Label();
            btnögrenciduzenle = new Button();
            rchtxtboxadres = new RichTextBox();
            msktxtboxvelitel = new MaskedTextBox();
            cmbboxodano = new ComboBox();
            msktxtboxmail = new MaskedTextBox();
            cmbboxbolum = new ComboBox();
            msktxtboxveliadsoyad = new MaskedTextBox();
            msktxtdogum = new MaskedTextBox();
            msktxttel = new MaskedTextBox();
            msktxttc = new MaskedTextBox();
            txtsoyad = new TextBox();
            txtad = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label10 = new Label();
            label4 = new Label();
            label9 = new Label();
            label3 = new Label();
            label8 = new Label();
            label2 = new Label();
            label11 = new Label();
            label7 = new Label();
            label13 = new Label();
            txtOgrid = new TextBox();
            label14 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 195);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(89, 515);
            label12.Name = "label12";
            label12.Size = new Size(58, 20);
            label12.TabIndex = 33;
            label12.Text = "label12";
            label12.Visible = false;
            // 
            // btnögrenciduzenle
            // 
            btnögrenciduzenle.Location = new Point(274, 622);
            btnögrenciduzenle.Name = "btnögrenciduzenle";
            btnögrenciduzenle.Size = new Size(203, 96);
            btnögrenciduzenle.TabIndex = 32;
            btnögrenciduzenle.Text = "Düzenle";
            btnögrenciduzenle.UseVisualStyleBackColor = true;
            btnögrenciduzenle.Click += btnögrenciduzenle_Click;
            // 
            // rchtxtboxadres
            // 
            rchtxtboxadres.Location = new Point(223, 509);
            rchtxtboxadres.Name = "rchtxtboxadres";
            rchtxtboxadres.Size = new Size(315, 97);
            rchtxtboxadres.TabIndex = 31;
            rchtxtboxadres.Text = "";
            // 
            // msktxtboxvelitel
            // 
            msktxtboxvelitel.Location = new Point(223, 466);
            msktxtboxvelitel.Mask = "(999) 000-0000";
            msktxtboxvelitel.Name = "msktxtboxvelitel";
            msktxtboxvelitel.Size = new Size(315, 27);
            msktxtboxvelitel.TabIndex = 30;
            // 
            // cmbboxodano
            // 
            cmbboxodano.BackColor = Color.WhiteSmoke;
            cmbboxodano.FormattingEnabled = true;
            cmbboxodano.Location = new Point(223, 383);
            cmbboxodano.Name = "cmbboxodano";
            cmbboxodano.Size = new Size(313, 28);
            cmbboxodano.TabIndex = 29;
            // 
            // msktxtboxmail
            // 
            msktxtboxmail.Location = new Point(223, 337);
            msktxtboxmail.Name = "msktxtboxmail";
            msktxtboxmail.Size = new Size(315, 27);
            msktxtboxmail.TabIndex = 28;
            // 
            // cmbboxbolum
            // 
            cmbboxbolum.FormattingEnabled = true;
            cmbboxbolum.Location = new Point(223, 289);
            cmbboxbolum.Name = "cmbboxbolum";
            cmbboxbolum.Size = new Size(315, 28);
            cmbboxbolum.TabIndex = 27;
            // 
            // msktxtboxveliadsoyad
            // 
            msktxtboxveliadsoyad.Location = new Point(223, 423);
            msktxtboxveliadsoyad.Name = "msktxtboxveliadsoyad";
            msktxtboxveliadsoyad.Size = new Size(315, 27);
            msktxtboxveliadsoyad.TabIndex = 25;
            // 
            // msktxtdogum
            // 
            msktxtdogum.Location = new Point(223, 247);
            msktxtdogum.Mask = "00/00/0000";
            msktxtdogum.Name = "msktxtdogum";
            msktxtdogum.Size = new Size(315, 27);
            msktxtdogum.TabIndex = 24;
            msktxtdogum.ValidatingType = typeof(DateTime);
            // 
            // msktxttel
            // 
            msktxttel.Location = new Point(223, 197);
            msktxttel.Mask = "(999) 000-0000";
            msktxttel.Name = "msktxttel";
            msktxttel.Size = new Size(315, 27);
            msktxttel.TabIndex = 23;
            // 
            // msktxttc
            // 
            msktxttc.Location = new Point(223, 150);
            msktxttc.Mask = "00000000000";
            msktxttc.Name = "msktxttc";
            msktxttc.Size = new Size(315, 27);
            msktxttc.TabIndex = 26;
            msktxttc.ValidatingType = typeof(int);
            // 
            // txtsoyad
            // 
            txtsoyad.Location = new Point(223, 105);
            txtsoyad.Name = "txtsoyad";
            txtsoyad.Size = new Size(315, 27);
            txtsoyad.TabIndex = 22;
            // 
            // txtad
            // 
            txtad.Location = new Point(223, 55);
            txtad.Name = "txtad";
            txtad.Size = new Size(315, 27);
            txtad.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 13.2000008F);
            label6.Location = new Point(38, 290);
            label6.Name = "label6";
            label6.Size = new Size(172, 27);
            label6.TabIndex = 19;
            label6.Text = "Öğrenci Bölüm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 13.2000008F);
            label5.Location = new Point(31, 247);
            label5.Name = "label5";
            label5.Size = new Size(179, 27);
            label5.TabIndex = 18;
            label5.Text = "Öğrenci Doğum:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Georgia", 13.2000008F);
            label10.Location = new Point(133, 507);
            label10.Name = "label10";
            label10.Size = new Size(77, 27);
            label10.TabIndex = 17;
            label10.Text = "Adres:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 13.2000008F);
            label4.Location = new Point(29, 197);
            label4.Name = "label4";
            label4.Size = new Size(181, 27);
            label4.TabIndex = 16;
            label4.Text = "Öğrenci Telefon:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Georgia", 13.2000008F);
            label9.Location = new Point(69, 464);
            label9.Name = "label9";
            label9.Size = new Size(141, 27);
            label9.TabIndex = 15;
            label9.Text = "Veli Telefon:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 13.2000008F);
            label3.Location = new Point(81, 148);
            label3.Name = "label3";
            label3.Size = new Size(129, 27);
            label3.TabIndex = 14;
            label3.Text = "Öğrenci Tc:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Georgia", 13.2000008F);
            label8.Location = new Point(44, 421);
            label8.Name = "label8";
            label8.Size = new Size(166, 27);
            label8.TabIndex = 13;
            label8.Text = "Veli Ad Soyad: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F);
            label2.Location = new Point(44, 105);
            label2.Name = "label2";
            label2.Size = new Size(166, 27);
            label2.TabIndex = 12;
            label2.Text = "Öğrenci Soyad:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Georgia", 13.2000008F);
            label11.Location = new Point(144, 337);
            label11.Name = "label11";
            label11.Size = new Size(66, 27);
            label11.TabIndex = 11;
            label11.Text = "Mail:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Georgia", 13.2000008F);
            label7.Location = new Point(31, 381);
            label7.Name = "label7";
            label7.Size = new Size(179, 27);
            label7.TabIndex = 20;
            label7.Text = "Öğrenci Oda no:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label13.Location = new Point(69, 53);
            label13.Name = "label13";
            label13.Size = new Size(133, 27);
            label13.TabIndex = 10;
            label13.Text = "Öğrenci Ad:";
            // 
            // txtOgrid
            // 
            txtOgrid.Location = new Point(221, 12);
            txtOgrid.Name = "txtOgrid";
            txtOgrid.Size = new Size(315, 27);
            txtOgrid.TabIndex = 21;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label14.Location = new Point(77, 12);
            label14.Name = "label14";
            label14.Size = new Size(127, 27);
            label14.TabIndex = 10;
            label14.Text = "Öğrenci İd:";
            // 
            // FrmOgrDuzenle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 732);
            Controls.Add(label12);
            Controls.Add(btnögrenciduzenle);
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
            Controls.Add(txtOgrid);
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
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label1);
            Name = "FrmOgrDuzenle";
            Text = "FrmOgrDuzenle";
            Load += FrmOgrDuzenle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label12;
        private Button btnögrenciduzenle;
        private RichTextBox rchtxtboxadres;
        private MaskedTextBox msktxtboxvelitel;
        private ComboBox cmbboxodano;
        private MaskedTextBox msktxtboxmail;
        private ComboBox cmbboxbolum;
        private MaskedTextBox msktxtboxveliadsoyad;
        private MaskedTextBox msktxtdogum;
        private MaskedTextBox msktxttel;
        private MaskedTextBox msktxttc;
        private TextBox txtsoyad;
        private TextBox txtad;
        private Label label6;
        private Label label5;
        private Label label10;
        private Label label4;
        private Label label9;
        private Label label3;
        private Label label8;
        private Label label2;
        private Label label11;
        private Label label7;
        private Label label13;
        private TextBox txtOgrid;
        private Label label14;
    }
}