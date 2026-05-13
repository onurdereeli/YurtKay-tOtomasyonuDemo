namespace YurtKayitSistemi
{
    partial class FrmGider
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
            txtsu = new TextBox();
            label1 = new Label();
            txtdogalgaz = new TextBox();
            label2 = new Label();
            txtinternet = new TextBox();
            label3 = new Label();
            txtgida = new TextBox();
            label4 = new Label();
            txtpersonel = new TextBox();
            label5 = new Label();
            button1 = new Button();
            label6 = new Label();
            txtdiger = new TextBox();
            label7 = new Label();
            txtelektrik = new TextBox();
            SuspendLayout();
            // 
            // txtsu
            // 
            txtsu.Location = new Point(169, 77);
            txtsu.Name = "txtsu";
            txtsu.Size = new Size(315, 27);
            txtsu.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(75, 77);
            label1.Name = "label1";
            label1.Size = new Size(45, 27);
            label1.TabIndex = 24;
            label1.Text = "Su:";
            // 
            // txtdogalgaz
            // 
            txtdogalgaz.Location = new Point(169, 120);
            txtdogalgaz.Name = "txtdogalgaz";
            txtdogalgaz.Size = new Size(315, 27);
            txtdogalgaz.TabIndex = 27;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(20, 120);
            label2.Name = "label2";
            label2.Size = new Size(113, 27);
            label2.TabIndex = 26;
            label2.Text = "Doğalgaz:";
            // 
            // txtinternet
            // 
            txtinternet.Location = new Point(169, 164);
            txtinternet.Name = "txtinternet";
            txtinternet.Size = new Size(315, 27);
            txtinternet.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(30, 164);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 28;
            label3.Text = "İnternet:";
            // 
            // txtgida
            // 
            txtgida.Location = new Point(169, 203);
            txtgida.Name = "txtgida";
            txtgida.Size = new Size(315, 27);
            txtgida.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(65, 205);
            label4.Name = "label4";
            label4.Size = new Size(68, 27);
            label4.TabIndex = 30;
            label4.Text = "Gıda:";
            // 
            // txtpersonel
            // 
            txtpersonel.Location = new Point(169, 246);
            txtpersonel.Name = "txtpersonel";
            txtpersonel.Size = new Size(315, 27);
            txtpersonel.TabIndex = 33;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.Location = new Point(26, 246);
            label5.Name = "label5";
            label5.Size = new Size(107, 27);
            label5.TabIndex = 32;
            label5.Text = "Personel:";
            // 
            // button1
            // 
            button1.Location = new Point(245, 350);
            button1.Name = "button1";
            button1.Size = new Size(144, 41);
            button1.TabIndex = 34;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.Location = new Point(58, 300);
            label6.Name = "label6";
            label6.Size = new Size(75, 27);
            label6.TabIndex = 32;
            label6.Text = "Diğer:";
            // 
            // txtdiger
            // 
            txtdiger.Location = new Point(169, 300);
            txtdiger.Name = "txtdiger";
            txtdiger.Size = new Size(315, 27);
            txtdiger.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Georgia", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label7.Location = new Point(20, 38);
            label7.Name = "label7";
            label7.Size = new Size(100, 27);
            label7.TabIndex = 22;
            label7.Text = "Elektrik:";
            // 
            // txtelektrik
            // 
            txtelektrik.Location = new Point(169, 40);
            txtelektrik.Name = "txtelektrik";
            txtelektrik.Size = new Size(315, 27);
            txtelektrik.TabIndex = 23;
            // 
            // FrmGider
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 490);
            Controls.Add(button1);
            Controls.Add(txtdiger);
            Controls.Add(txtpersonel);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtgida);
            Controls.Add(label4);
            Controls.Add(txtinternet);
            Controls.Add(label3);
            Controls.Add(txtdogalgaz);
            Controls.Add(label2);
            Controls.Add(txtsu);
            Controls.Add(label1);
            Controls.Add(txtelektrik);
            Controls.Add(label7);
            Name = "FrmGider";
            Text = "FrmGider";
            Load += FrmGider_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtsu;
        private Label label1;
        private TextBox txtdogalgaz;
        private Label label2;
        private TextBox txtinternet;
        private Label label3;
        private TextBox txtgida;
        private Label label4;
        private TextBox txtpersonel;
        private Label label5;
        private Button button1;
        private Label label6;
        private TextBox txtdiger;
        private Label label7;
        private TextBox txtelektrik;
    }
}