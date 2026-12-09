using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

public class SettingsPanel : Form
{
    private Color BackgroundStart { get { return ThemePalette.Get(selectedTheme).BackgroundStart; } }
    private Color BackgroundEnd { get { return ThemePalette.Get(selectedTheme).BackgroundEnd; } }
    private Color AccentBlue { get { return ThemePalette.Get(selectedTheme).Primary; } }
    private Color AccentRed { get { return ThemePalette.Get(selectedTheme).Secondary; } }
    private Color TextColor { get { return ThemePalette.Get(selectedTheme).Text; } }
    private Color MutedText { get { return ThemePalette.Get(selectedTheme).MutedText; } }
    private Color CardColor { get { return ThemePalette.Get(selectedTheme).Surface; } }
    private readonly Button[] keyButtons = new Button[6];
    private readonly Button exitKeyButton = new Button();
    private readonly Panel[] themeCards = new Panel[8];
    private readonly Panel[] keyRows = new Panel[7];
    private readonly int[] selectedKeys;
    private readonly Func<int[], OverlayTheme, int, bool> applySettings;
    private int capturingKeyIndex = -1;
    private bool capturingExitKey;
    private int selectedExitKey;
    private OverlayTheme selectedTheme;
    private readonly Timer animationTimer = new Timer();
    private int animationFrame;

    public SettingsPanel(int[] keys, OverlayTheme theme, int exitKey, Screen targetScreen,
        Func<int[], OverlayTheme, int, bool> applySettings)
    {
        if (keys == null || keys.Length != keyButtons.Length)
            throw new ArgumentException("Ayarlar için tam olarak altı tuş gereklidir.", "keys");
        if (exitKey < 1 || exitKey > 255)
            throw new ArgumentOutOfRangeException("exitKey");
        if (applySettings == null)
            throw new ArgumentNullException("applySettings");

        selectedKeys = (int[])keys.Clone();
        selectedExitKey = exitKey;
        selectedTheme = theme;
        this.applySettings = applySettings;
        Rectangle workingArea = (targetScreen ?? Screen.PrimaryScreen).WorkingArea;
        int availableWidth = Math.Max(1, workingArea.Width - 24);
        int availableHeight = Math.Max(1, workingArea.Height - 16);
        this.Size = new Size(Math.Min(500, availableWidth), Math.Min(725, availableHeight));
        this.Location = new Point(
            workingArea.Left + (workingArea.Width - this.Width) / 2,
            workingArea.Top + (workingArea.Height - this.Height) / 2);
        this.DoubleBuffered = true;
        this.AutoScroll = false;
        this.FormBorderStyle = FormBorderStyle.None;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.Manual;
        this.ShowInTaskbar = false;
        this.TopMost = true;
        this.KeyPreview = true;
        this.BackColor = BackgroundStart;
        this.ForeColor = TextColor;
        this.Text = "FNF Overlay | Ayarlar";
        this.Icon = LoadSettingsIcon();

        AddHeader();
        AddKeySettings();
        AddExitKeySetting();
        AddThemeSettings();
        AddFooterButtons();
        this.KeyDown += SettingsPanelKeyDown;
        this.Paint += PaintPanel;
        animationTimer.Interval = 45;
        animationTimer.Tick += delegate
        {
            animationFrame++;
            Invalidate();
            for (int i = 0; i < themeCards.Length; i++)
                if (themeCards[i] != null)
                    themeCards[i].Invalidate();
        };
        animationTimer.Start();
        this.FormClosed += delegate
        {
            animationTimer.Stop();
            animationTimer.Dispose();
        };
    }

    private static Icon LoadSettingsIcon()
    {
        Stream iconStream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("FNFOverlay.ico");
        if (iconStream == null)
            return null;

        using (iconStream)
            return new Icon(iconStream);
    }

    private void AddHeader()
    {
        PictureBox icon = new PictureBox();
        try
        {
            icon.Image = this.Icon == null ? null : this.Icon.ToBitmap();
        }
        catch
        {
            icon.Image = null;
        }
        icon.SizeMode = PictureBoxSizeMode.Zoom;
        icon.Location = new Point(30, 16);
        icon.Size = new Size(44, 44);
        this.Controls.Add(icon);

        Label title = CreateLabel("AYARLAR", 88, 14, 350, 32, 18, AccentBlue, true);
        this.Controls.Add(title);
        this.Controls.Add(CreateLabel("FNF OVERLAY  /  KONTROLLER & GÖRÜNÜM", 90, 44, 360, 20, 8, MutedText, false));
        this.Controls.Add(CreateLabel("Oyundaki tuşlarını ve overlay temasını kişiselleştir.", 30, 68, 430, 22, 8.5f, TextColor, false));

        Button closeButton = CreateActionButton("×", 454, 18, 28, 28, AccentRed);
        closeButton.Font = new Font("Arial", 12, FontStyle.Bold);
        closeButton.Click += delegate { this.Close(); };
        this.Controls.Add(closeButton);
    }

    private void AddKeySettings()
    {
        AddSectionHeading("01", "TUŞ DÜZENİ", "Değiştirmek için tuşa tıkla, ardından klavyeden yeni tuşu bas.", 100);

        string[] keyLabels = { "Sol", "Aşağı", "Taunt", "Yukarı", "Sağ", "Dodge" };
        string[] keyHints = { "SOL OK", "ALT OK", "ÖZEL AKSİYON", "ÜST OK", "SAĞ OK", "KAÇIŞ / DODGE" };

        for (int i = 0; i < keyButtons.Length; i++)
        {
            int keyIndex = i;
            int rowY = 146 + i * 36;
            Panel row = CreateCard(26, rowY, 446, 32);
            row.Controls.Add(CreateLabel(keyLabels[i], 14, 1, 120, 16, 8.5f, TextColor, true));
            row.Controls.Add(CreateLabel(keyHints[i], 14, 16, 170, 13, 6.5f, MutedText, false));

            Button button = CreateKeyButton(GetKeyName(selectedKeys[i]), 330, 3, 102, 26);
            button.Click += delegate
            {
                capturingExitKey = false;
                capturingKeyIndex = keyIndex;
                UpdateKeyButtonLabels();
                button.Text = "BAS...";
                button.ForeColor = AccentBlue;
                this.Activate();
            };
            keyButtons[i] = button;
            row.Controls.Add(button);
            keyRows[i] = row;
            this.Controls.Add(row);
        }
    }
        private void AddExitKeySetting()
    {
        Panel row = CreateCard(26, 366, 446, 34);
        row.Controls.Add(CreateLabel("Uygulamadan çıkış", 14, 1, 220, 16, 8.5f, TextColor, true));
        row.Controls.Add(CreateLabel("Çıkış tuşunu değiştirmek için bas ve yeni tuşa bas.", 14, 17, 290, 14, 6.5f, MutedText, false));

        exitKeyButton.Text = GetKeyName(selectedExitKey);
        exitKeyButton.Location = new Point(330, 4);
        exitKeyButton.Size = new Size(102, 26);
        exitKeyButton.BackColor = CardColor;
        exitKeyButton.ForeColor = AccentRed;
        exitKeyButton.FlatStyle = FlatStyle.Flat;
        exitKeyButton.FlatAppearance.BorderColor = Color.FromArgb(100, AccentRed);
        exitKeyButton.FlatAppearance.BorderSize = 1;
        exitKeyButton.Font = new Font("Arial", 8.5f, FontStyle.Bold);
        exitKeyButton.Cursor = Cursors.Hand;
        exitKeyButton.Click += delegate
        {
            capturingKeyIndex = -1;
            capturingExitKey = true;
            UpdateKeyButtonLabels();
            exitKeyButton.Text = "BAS...";
            exitKeyButton.ForeColor = AccentBlue;
            this.Activate();
        };
        row.Controls.Add(exitKeyButton);
        keyRows[6] = row;
        this.Controls.Add(row);
    }

    private void AddThemeSettings()
    {
        AddSectionHeading("02", "TEMA", "Karakterini yansitan renkleri ve animasyonlu stilleri sec.", 410);
        AddThemeCard(26, 452, OverlayTheme.Default, "BFAli • YAPIMCI", "NEO PULSE");
        AddThemeCard(254, 452, OverlayTheme.YellowBlack, "BFLec • TWIN", "GOLD RUSH");
        AddThemeCard(26, 502, OverlayTheme.BlackWhite, "SIYAH & BEYAZ", "MONOCHROME");
        AddThemeCard(254, 502, OverlayTheme.YellowRed, "SARI & KIRMIZI", "BOLD CLASSIC");
        AddThemeCard(26, 552, OverlayTheme.LightBlueRed, "AÇIK MAVI & KIRMIZI", "SKYLINE");
        AddThemeCard(254, 552, OverlayTheme.Corruption, "CRIMSON CORRUPTION", "BLACKOUT  /  RED STATIC");
        AddThemeCard(26, 602, OverlayTheme.VibrixApocalypse, "VIBRIX APOCALYPSE", "DOOMSDAY / NEON ASH");
        AddThemeCard(254, 602, OverlayTheme.VibrixApocalypseScrapped, "VIBRIX • SCRAPPED", "RUSTED REMNANT");
    }

    private void AddThemeCard(int x, int y, OverlayTheme theme, string title, string subtitle)
    {
        Panel card = new Panel();
        card.Location = new Point(x, y);
        card.Size = new Size(218, 44);
        card.BackColor = CardColor;
        card.Cursor = Cursors.Hand;
        card.Paint += delegate(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool selected = selectedTheme == theme;
            Color primary = GetThemePrimary(theme);
            Color secondary = GetThemeSecondary(theme);
            Rectangle bounds = new Rectangle(1, 1, card.Width - 2, card.Height - 2);
            ThemeColors colors = ThemePalette.Get(theme);
            using (LinearGradientBrush cardBackground = new LinearGradientBrush(
                bounds, colors.BackgroundStart, colors.BackgroundEnd, LinearGradientMode.ForwardDiagonal))
                g.FillRectangle(cardBackground, bounds);

            GraphicsState state = g.Save();
            g.SetClip(bounds);
            AnimationController.DrawBackground(g, bounds, theme, animationFrame);
            if (theme == OverlayTheme.Corruption)
            {
                int glitchShift = selected ? (int)(Math.Sin(animationFrame * 0.45) * 4) : 0;
                using (Pen glitchBars = new Pen(Color.FromArgb(selected ? 70 : 40, primary), 2))
                using (Pen glitchAccent = new Pen(Color.FromArgb(selected ? 95 : 55, secondary), 2))
                {
                    for (int barY = 7; barY < card.Height; barY += 11)
                    {
                        int offset = ((barY % 2 == 0) ? 8 : 0) + glitchShift;
                        g.DrawLine(glitchBars, card.Width - 82 + offset, barY, card.Width - 12, barY);
                    }
                    g.DrawLine(glitchAccent, card.Width - 64, 10, card.Width - 37, 10);
                    g.DrawLine(glitchAccent, card.Width - 31, 26, card.Width - 9, 26);
                }
            }
            else if (theme == OverlayTheme.YellowBlack || theme == OverlayTheme.YellowRed)
            {
                using (Pen hazardStripe = new Pen(Color.FromArgb(selected ? 32 : 19, primary), 4))
                {
                    for (int stripeX = -card.Height; stripeX < card.Width; stripeX += 17)
                        g.DrawLine(hazardStripe, stripeX, card.Height, stripeX + card.Height, 0);
                }
            }
            else if (theme == OverlayTheme.BlackWhite)
            {
                using (Pen grid = new Pen(Color.FromArgb(selected ? 33 : 20, primary), 1))
                {
                    for (int gridX = card.Width - 65; gridX < card.Width; gridX += 12)
                        g.DrawLine(grid, gridX, 0, gridX, card.Height);
                    for (int gridY = 4; gridY < card.Height; gridY += 12)
                        g.DrawLine(grid, card.Width - 65, gridY, card.Width, gridY);
                }
            }
            else
            {
                using (Brush pulseDots = new SolidBrush(Color.FromArgb(selected ? 42 : 26, primary)))
                {
                    for (int dotX = card.Width - 72; dotX < card.Width + 18; dotX += 15)
                        for (int dotY = 6; dotY < card.Height; dotY += 13)
                            g.FillEllipse(pulseDots, dotX, dotY, 4, 4);
                }
                using (Pen energyLine = new Pen(Color.FromArgb(selected ? 90 : 55, secondary), 1))
                {
                    Point[] pulse = {
                        new Point(card.Width - 76, 34), new Point(card.Width - 60, 34),
                        new Point(card.Width - 53, 20), new Point(card.Width - 45, 40),
                        new Point(card.Width - 36, 26), new Point(card.Width - 27, 34),
                        new Point(card.Width + 4, 34)
                    };
                    g.DrawLines(energyLine, pulse);
                }
            }
            g.Restore(state);

            using (Brush swatch = new SolidBrush(primary))
                g.FillRectangle(swatch, 9, 8, 4, 28);
            using (Brush secondSwatch = new SolidBrush(secondary))
                g.FillRectangle(secondSwatch, 16, 8, 4, 28);
            using (Pen border = new Pen(selected ? primary : Color.FromArgb(75, 120, 130, 155), selected ? 2 : 1))
                g.DrawRectangle(border, bounds);
            if (selected)
            {
                using (Brush selectionGlow = new SolidBrush(Color.FromArgb(28, primary)))
                    g.FillRectangle(selectionGlow, 1, 1, card.Width - 2, 3);
                using (Brush selectedDot = new SolidBrush(primary))
                    g.FillEllipse(selectedDot, card.Width - 13, 6, 5, 5);
            }
        };
        card.Click += delegate { selectedTheme = theme; RefreshThemeCards(); };

        Label titleLabel = CreateLabel(title, 32, 5, 178, 17, 8f,
            GetThemePrimary(theme), true);
        Label subtitleLabel = CreateLabel(subtitle, 32, 22, 176, 15, 6.5f, ThemePalette.Get(theme).MutedText, false);
        titleLabel.Tag = "theme-primary";
        subtitleLabel.Tag = "theme-muted";
        titleLabel.Cursor = Cursors.Hand;
        subtitleLabel.Cursor = Cursors.Hand;
        titleLabel.Click += delegate { selectedTheme = theme; RefreshThemeCards(); };
        subtitleLabel.Click += delegate { selectedTheme = theme; RefreshThemeCards(); };
        card.Controls.Add(titleLabel);
        card.Controls.Add(subtitleLabel);
        themeCards[(int)theme] = card;
        this.Controls.Add(card);
    }
        private void AddSectionHeading(string number, string title, string subtitle, int y)
    {
        this.Controls.Add(CreateLabel(number, 28, y, 32, 20, 9.5f, AccentRed, true));
        this.Controls.Add(CreateLabel(title, 62, y, 200, 20, 9.5f, TextColor, true));
        this.Controls.Add(CreateLabel(subtitle, 62, y + 19, 410, 16, 7.5f, MutedText, false));
    }

    private void AddFooterButtons()
    {
        Button applyButton = CreateActionButton("UYGULA  ✓", 254, 660, 218, 34, AccentBlue);
        applyButton.Click += ApplyButtonClick;
        this.Controls.Add(applyButton);

        Button closeButton = CreateActionButton("VAZGEÇ", 26, 660, 218, 34, MutedText);
        closeButton.Click += delegate { this.Close(); };
        this.Controls.Add(closeButton);
        this.Controls.Add(CreateLabel("ALT + S  /  AYARLARI AÇ-KAPAT", 26, 698, 446, 15, 7, MutedText, false));
    }

    private void PaintPanel(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color primary = GetThemePrimary(selectedTheme);
        Color secondary = GetThemeSecondary(selectedTheme);
        using (LinearGradientBrush background = new LinearGradientBrush(
            this.ClientRectangle,
            ThemePalette.Get(selectedTheme).BackgroundStart,
            ThemePalette.Get(selectedTheme).BackgroundEnd,
            LinearGradientMode.Vertical))
            g.FillRectangle(background, this.ClientRectangle);

        using (Pen scanline = new Pen(Color.FromArgb(9, 0, 0, 0), 1))
        {
            for (int y = 0; y < this.Height; y += 4)
                g.DrawLine(scanline, 0, y, this.Width, y);
        }

        using (LinearGradientBrush topLine = new LinearGradientBrush(
            new Rectangle(0, 0, this.Width, 5), secondary, primary, LinearGradientMode.Horizontal))
            g.FillRectangle(topLine, 0, 0, this.Width, 5);
        using (Pen headerGlow = new Pen(Color.FromArgb(26, primary), 1))
            g.DrawLine(headerGlow, 20, 94, this.Width - 20, 94);
        AnimationController.DrawBackground(g, this.ClientRectangle, selectedTheme, animationFrame);
        AnimationController.DrawOverlay(g, this.ClientRectangle, selectedTheme, animationFrame);
    }

    private static Color GetThemePrimary(OverlayTheme theme)
    {
        return ThemePalette.Get(theme).Primary;
    }

    private static Color GetThemeSecondary(OverlayTheme theme)
    {
        return ThemePalette.Get(theme).Secondary;
    }

    private Panel CreateCard(int x, int y, int width, int height)
    {
        Panel card = new Panel();
        card.Location = new Point(x, y);
        card.Size = new Size(width, height);
        card.BackColor = CardColor;
        card.Paint += delegate(object sender, PaintEventArgs e)
        {
            using (Pen border = new Pen(Color.FromArgb(85, AccentBlue), 1))
                e.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
        };
        return card;
    }

    private Label CreateLabel(string text, int x, int y, int width, int height,
        float fontSize, Color color, bool bold)
    {
        ThemeColors colors = ThemePalette.Get(selectedTheme);
        Label label = new Label
        {
            Text = text,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Arial", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
            Location = new Point(x, y),
            Size = new Size(width, height),
            TextAlign = ContentAlignment.MiddleLeft
        };
        label.Tag = color.ToArgb() == colors.MutedText.ToArgb() ? "muted" :
            color.ToArgb() == colors.Primary.ToArgb() ? "primary" :
            color.ToArgb() == colors.Secondary.ToArgb() ? "secondary" : "text";
        return label;
    }

    private Button CreateKeyButton(string text, int x, int y, int width, int height)
    {
        Button button = CreateActionButton(text, x, y, width, height, AccentBlue);
        button.Font = new Font("Arial", 8.5f, FontStyle.Bold);
        return button;
    }

    private Button CreateActionButton(string text, int x, int y, int width, int height, Color accent)
    {
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, height);
        button.BackColor = CardColor;
        button.ForeColor = accent;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(100, accent);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(CardColor, 0.12f);
        button.UseVisualStyleBackColor = false;
        button.Font = new Font("Arial", 8.5f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        return button;
    }

    private static string GetKeyName(int virtualKey)
    {
        return new KeysConverter().ConvertToString((Keys)virtualKey);
    }

    private void SettingsPanelKeyDown(object sender, KeyEventArgs e)
    {
        if (capturingExitKey)
        {
            if (e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.ControlKey ||
                e.KeyCode == Keys.Menu || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
                return;

            selectedExitKey = (int)e.KeyCode;
            capturingExitKey = false;
            UpdateKeyButtonLabels();
            e.SuppressKeyPress = true;
            return;
        }

        if (capturingKeyIndex < 0)
            return;

        if (e.KeyCode == Keys.Escape)
        {
            capturingKeyIndex = -1;
            UpdateKeyButtonLabels();
            e.SuppressKeyPress = true;
            return;
        }

        if (e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.ControlKey ||
            e.KeyCode == Keys.Menu || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
            return;

        selectedKeys[capturingKeyIndex] = (int)e.KeyCode;
        capturingKeyIndex = -1;
        UpdateKeyButtonLabels();
        e.SuppressKeyPress = true;
    }

    private void UpdateKeyButtonLabels()
    {
        for (int i = 0; i < keyButtons.Length; i++)
        {
            if (keyButtons[i] == null)
                continue;
            keyButtons[i].Text = i == capturingKeyIndex
                ? "BAS..."
                : GetKeyName(selectedKeys[i]);
            keyButtons[i].ForeColor = i == capturingKeyIndex ? AccentBlue : TextColor;
        }
        exitKeyButton.Text = capturingExitKey ? "BAS..." : GetKeyName(selectedExitKey);
        exitKeyButton.ForeColor = capturingExitKey ? AccentBlue : AccentRed;
    }

    private void RefreshThemeCards()
    {
        for (int i = 0; i < themeCards.Length; i++)
        {
            if (themeCards[i] != null)
                themeCards[i].Invalidate();
        }
        ThemeColors colors = ThemePalette.Get(selectedTheme);
        this.BackColor = colors.BackgroundStart;
        foreach (Panel row in keyRows)
            if (row != null)
                row.BackColor = colors.Surface;
        foreach (Control control in GetAllControls(this))
        {
            Label label = control as Label;
            if (label != null)
            {
                string role = label.Tag as string;
                int cardIndex = Array.IndexOf(themeCards, label.Parent);
                if (cardIndex >= 0)
                {
                    ThemeColors cardColors = ThemePalette.Get((OverlayTheme)cardIndex);
                    label.ForeColor = role == "theme-primary" ? cardColors.Primary : cardColors.MutedText;
                }
                else if (role == "muted") label.ForeColor = colors.MutedText;
                else if (role == "primary") label.ForeColor = colors.Primary;
                else if (role == "secondary") label.ForeColor = colors.Secondary;
                else label.ForeColor = colors.Text;
            }

            Button button = control as Button;
            if (button != null)
            {
                button.BackColor = colors.Surface;
                button.FlatAppearance.BorderColor = Color.FromArgb(100, colors.Primary);
                button.ForeColor = button.Text == "VAZGEÇ" ? colors.MutedText :
                    (button.Text == "×" ? colors.Secondary : colors.Primary);
            }
        }
        Invalidate();
    }

    private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (Control descendant in GetAllControls(child))
                yield return descendant;
        }
    }

    private void ApplyButtonClick(object sender, EventArgs e)
    {
        for (int i = 0; i < selectedKeys.Length; i++)
        {
            if (selectedKeys[i] == selectedExitKey)
            {
                MessageBox.Show(this, "Çıkış tuşu, oyun göstergelerinde kullanılan bir tuşla aynı olamaz.",
                    "Çakışan tuş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int j = i + 1; j < selectedKeys.Length; j++)
            {
                if (selectedKeys[i] == selectedKeys[j])
                {
                    MessageBox.Show(this, "Her gösterge için farklı bir tuş seçmelisin.",
                        "Geçersiz tuşlar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        if (applySettings((int[])selectedKeys.Clone(), selectedTheme, selectedExitKey))
            this.Close();
    }
}
