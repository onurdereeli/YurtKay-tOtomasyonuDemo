using System.Drawing.Drawing2D;

namespace YurtKayitSistemi
{
    internal static class ThemeManager
    {
        private static readonly Font BaseFont = new("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font EmphasisFont = new("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font TitleFont = new("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);

        private static readonly Color PageBackColor = Color.FromArgb(242, 246, 251);
        private static readonly Color SurfaceColor = Color.White;
        private static readonly Color SurfaceMutedColor = Color.FromArgb(233, 239, 247);
        private static readonly Color AccentColor = Color.FromArgb(25, 118, 210);
        private static readonly Color AccentDarkColor = Color.FromArgb(15, 76, 129);
        private static readonly Color BorderColor = Color.FromArgb(210, 220, 231);
        private static readonly Color TextColor = Color.FromArgb(38, 50, 56);
        private static readonly Color MutedTextColor = Color.FromArgb(96, 125, 139);

        public static void ConfigureApplication()
        {
            ToolStripManager.Renderer = new ModernToolStripRenderer();
        }

        public static void ApplyTheme(Form form)
        {
            form.SuspendLayout();

            try
            {
                form.BackColor = PageBackColor;
                form.ForeColor = TextColor;
                form.Font = BaseFont;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Padding = Padding.Empty;

                ApplyTitle(form);
                EnableDoubleBuffer(form);
                StyleChildren(form);
                ApplyFormSpecificLayout(form);
            }
            finally
            {
                form.ResumeLayout();
            }
        }

        private static void ApplyTitle(Form form)
        {
            form.Text = form.GetType().Name switch
            {
                "FrmAdminGiris" => "Yönetici Girişi",
                "FrmAnaForm" => "Yurt Yönetim Paneli",
                "FrmBolumler" => "Bölüm Yönetimi",
                "FrmGelirİstatistik" => "Gelir İstatistikleri",
                "FrmGider" => "Gider Ekle",
                "FrmGiderGuncelle" => "Gider Güncelle",
                "FrmGiderListesi" => "Gider Listesi",
                "FrmOdemeler" => "Ödeme Yönetimi",
                "FrmOgrDuzenle" => "Öğrenci Düzenle",
                "FrmOgrListe" => "Öğrenci Listesi",
                "FrmPersonel" => "Personel Yönetimi",
                "FrmÖgrKayit" => "Öğrenci Kayıt",
                "Form1" => "Yönetici Düzenle",
                _ => form.Text
            };
        }

        private static void StyleChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case Label label:
                        StyleLabel(label);
                        break;
                    case Button button:
                        StyleButton(button);
                        break;
                    case TextBoxBase textBoxBase:
                        StyleTextInput(textBoxBase);
                        break;
                    case ComboBox comboBox:
                        StyleComboBox(comboBox);
                        break;
                    case DataGridView dataGridView:
                        StyleDataGrid(dataGridView);
                        break;
                    case MenuStrip menuStrip:
                        StyleMenu(menuStrip);
                        break;
                    case GroupBox groupBox:
                        StyleGroupBox(groupBox);
                        break;
                    case Panel panel:
                        StylePanel(panel);
                        break;
                    case PictureBox pictureBox:
                        StylePictureBox(pictureBox);
                        break;
                }

                if (control.HasChildren)
                {
                    StyleChildren(control);
                }
            }
        }

        private static void StyleLabel(Label label)
        {
            label.ForeColor = TextColor;

            if (label.Font.Size >= 12F)
            {
                label.Font = new Font("Segoe UI Semibold", label.Font.Size, FontStyle.Bold, GraphicsUnit.Point);
            }
        }

        private static void StyleButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseDownBackColor = AccentDarkColor;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 134, 232);
            button.BackColor = AccentColor;
            button.ForeColor = Color.White;
            button.Font = EmphasisFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            if (button.Height < 36)
            {
                button.Height = 36;
            }
        }

        private static void StyleTextInput(TextBoxBase input)
        {
            input.BackColor = input.Enabled ? SurfaceColor : SurfaceMutedColor;
            input.ForeColor = TextColor;
            input.BorderStyle = BorderStyle.FixedSingle;
            input.Font = BaseFont;
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = SurfaceColor;
            comboBox.ForeColor = TextColor;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = BaseFont;
        }

        private static void StyleDataGrid(DataGridView dataGridView)
        {
            dataGridView.BackgroundColor = SurfaceColor;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.GridColor = BorderColor;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.RowHeadersVisible = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.RowTemplate.Height = Math.Max(dataGridView.RowTemplate.Height, 34);
            dataGridView.DefaultCellStyle.BackColor = SurfaceColor;
            dataGridView.DefaultCellStyle.ForeColor = TextColor;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 228, 255);
            dataGridView.DefaultCellStyle.SelectionForeColor = TextColor;
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = AccentDarkColor;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = EmphasisFont;
            dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private static void StyleMenu(MenuStrip menuStrip)
        {
            menuStrip.BackColor = SurfaceColor;
            menuStrip.ForeColor = TextColor;
            menuStrip.Font = EmphasisFont;
            menuStrip.Padding = new Padding(12, 8, 12, 8);
        }

        private static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.ForeColor = TextColor;
            groupBox.Font = EmphasisFont;
            groupBox.BackColor = Color.Transparent;
        }

        private static void StylePanel(Panel panel)
        {
            if (panel.BackColor == SystemColors.Control || panel.BackColor == default)
            {
                panel.BackColor = PageBackColor;
            }
        }

        private static void StylePictureBox(PictureBox pictureBox)
        {
            pictureBox.Cursor = Cursors.Hand;
        }

        private static void ApplyFormSpecificLayout(Form form)
        {
            switch (form.GetType().Name)
            {
                case "FrmAdminGiris":
                    ApplyAdminLoginLayout(form);
                    break;
                case "FrmAnaForm":
                    ApplyDashboardLayout(form);
                    break;
            }
        }

        private static void ApplyAdminLoginLayout(Form form)
        {
            form.ClientSize = new Size(560, 340);
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;

            var titleLabel = FindControl<Label>(form, "label3");
            var userLabel = FindControl<Label>(form, "label1");
            var passwordLabel = FindControl<Label>(form, "label2");
            var userTextBox = FindControl<TextBox>(form, "txtkullaniciadi");
            var passwordTextBox = FindControl<TextBox>(form, "txtkullanicisifre");
            var loginButton = FindControl<Button>(form, "btnsifre");

            if (titleLabel == null || userLabel == null || passwordLabel == null || userTextBox == null || passwordTextBox == null || loginButton == null)
            {
                return;
            }

            Panel headerPanel = new()
            {
                Name = "themeHeaderPanel",
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = AccentDarkColor
            };

            Label subtitleLabel = new()
            {
                AutoSize = true,
                Text = "Yurt operasyonlarınızı daha düzenli takip edin",
                ForeColor = Color.FromArgb(219, 234, 254),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                Location = new Point(28, 58),
                BackColor = Color.Transparent
            };

            titleLabel.Parent = headerPanel;
            titleLabel.Text = "Yurt Kayıt Yönetim Sistemi";
            titleLabel.Font = TitleFont;
            titleLabel.ForeColor = Color.White;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Location = new Point(24, 20);

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);
            form.Controls.Add(headerPanel);
            headerPanel.BringToFront();

            userLabel.Location = new Point(56, 132);
            passwordLabel.Location = new Point(56, 190);
            userLabel.Font = EmphasisFont;
            passwordLabel.Font = EmphasisFont;

            userTextBox.Location = new Point(208, 128);
            userTextBox.Size = new Size(280, 30);
            userTextBox.PlaceholderText = "Kullanıcı adınızı girin";

            passwordTextBox.Location = new Point(208, 186);
            passwordTextBox.Size = new Size(280, 30);
            passwordTextBox.PlaceholderText = "Şifrenizi girin";
            passwordTextBox.UseSystemPasswordChar = true;

            loginButton.Location = new Point(208, 244);
            loginButton.Size = new Size(280, 42);

            form.AcceptButton = loginButton;
        }

        private static void ApplyDashboardLayout(Form form)
        {
            var menuStrip = FindControl<MenuStrip>(form, "menuStrip1");
            var dataGridView = FindControl<DataGridView>(form, "dataGridView1");
            var dateLabel = FindControl<Label>(form, "label1");
            var timeLabel = FindControl<Label>(form, "label2");

            if (menuStrip == null || dataGridView == null || dateLabel == null || timeLabel == null)
            {
                return;
            }

            form.ClientSize = new Size(1220, 720);
            form.MinimumSize = new Size(1080, 640);

            Panel contentPanel = new()
            {
                Name = "themeContentPanel",
                Dock = DockStyle.Fill,
                Padding = new Padding(24),
                BackColor = PageBackColor
            };

            Panel sidePanel = new()
            {
                Name = "themeSidePanel",
                Dock = DockStyle.Right,
                Width = 260,
                Padding = new Padding(20),
                BackColor = SurfaceColor
            };

            Label sideTitle = new()
            {
                AutoSize = true,
                Text = "Canlı Bilgiler",
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = TextColor,
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            };

            Label dateCaption = new()
            {
                AutoSize = true,
                Text = "Tarih",
                Font = EmphasisFont,
                ForeColor = MutedTextColor,
                Location = new Point(20, 88),
                BackColor = Color.Transparent
            };

            dateLabel.Parent = sidePanel;
            dateLabel.Location = new Point(20, 116);
            dateLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dateLabel.ForeColor = TextColor;

            Label timeCaption = new()
            {
                AutoSize = true,
                Text = "Saat",
                Font = EmphasisFont,
                ForeColor = MutedTextColor,
                Location = new Point(20, 180),
                BackColor = Color.Transparent
            };

            timeLabel.Parent = sidePanel;
            timeLabel.Location = new Point(20, 208);
            timeLabel.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            timeLabel.ForeColor = AccentDarkColor;

            Label infoLabel = new()
            {
                AutoSize = false,
                Size = new Size(200, 120),
                Text = "Öğrenci listesi ve temel işlemler bu panelden hızlıca yönetilebilir.",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = MutedTextColor,
                Location = new Point(20, 300),
                BackColor = Color.Transparent
            };

            sidePanel.Controls.Add(sideTitle);
            sidePanel.Controls.Add(dateCaption);
            sidePanel.Controls.Add(dateLabel);
            sidePanel.Controls.Add(timeCaption);
            sidePanel.Controls.Add(timeLabel);
            sidePanel.Controls.Add(infoLabel);

            Panel gridCard = new()
            {
                Name = "themeGridCard",
                Dock = DockStyle.Fill,
                Padding = new Padding(1),
                BackColor = BorderColor
            };

            Panel gridSurface = new()
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceColor,
                Padding = new Padding(0, 56, 0, 0)
            };

            Label gridTitle = new()
            {
                Dock = DockStyle.Top,
                Height = 56,
                Text = "Öğrenci Yerleşim Özeti",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = TextColor,
                BackColor = SurfaceColor,
                Padding = new Padding(18, 0, 0, 0)
            };

            dataGridView.Parent = gridSurface;
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Margin = Padding.Empty;

            gridSurface.Controls.Add(dataGridView);
            gridSurface.Controls.Add(gridTitle);
            gridCard.Controls.Add(gridSurface);

            contentPanel.Controls.Add(gridCard);
            form.Controls.Add(contentPanel);
            form.Controls.Add(sidePanel);

            menuStrip.Dock = DockStyle.Top;
            contentPanel.SendToBack();
            sidePanel.BringToFront();
            menuStrip.BringToFront();
        }

        private static T? FindControl<T>(Control parent, string controlName) where T : Control
        {
            Control[] controls = parent.Controls.Find(controlName, true);
            return controls.FirstOrDefault() as T;
        }

        private static void EnableDoubleBuffer(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(control, true, null);
        }

        private sealed class ModernToolStripRenderer : ToolStripProfessionalRenderer
        {
            public ModernToolStripRenderer() : base(new ModernColorTable())
            {
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                Rectangle bounds = new(Point.Empty, e.Item.Size);
                Color fillColor = e.Item.Selected ? Color.FromArgb(227, 238, 250) : SurfaceColor;

                using SolidBrush brush = new(fillColor);
                e.Graphics.FillRectangle(brush, bounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using Pen pen = new(BorderColor);
                e.Graphics.DrawLine(pen, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = TextColor;
                base.OnRenderItemText(e);
            }
        }

        private sealed class ModernColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => SurfaceColor;
            public override Color MenuItemBorder => BorderColor;
            public override Color MenuBorder => BorderColor;
            public override Color MenuItemSelected => Color.FromArgb(227, 238, 250);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(227, 238, 250);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(227, 238, 250);
            public override Color MenuItemPressedGradientBegin => SurfaceColor;
            public override Color MenuItemPressedGradientMiddle => SurfaceColor;
            public override Color MenuItemPressedGradientEnd => SurfaceColor;
        }
    }
}
