using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Windows.Forms;
using Walpa.Properties;
// TS Modules
using static Walpa.TSModules;

namespace Walpa
{
    public partial class WalpaColorPicker : Form
    {
        private bool _isUpdating = false;
        private bool _colorSelected = false;
        private bool _modeInitializing = true;
        private WalpaColorMode _mode = WalpaColorMode.Solid;
        private int _editStop;
        private readonly Color[] _stopColors = { Color.White, Color.DodgerBlue, Color.MediumPurple };
        private readonly bool[] _validStops = { false, true, true };
        public WalpaColorOptions SelectedOptions { get; private set; }

        public WalpaColorPicker() : this(null) { }

        public WalpaColorPicker(WalpaColorOptions current)
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (current != null)
            {
                _mode = current.Mode;
                _stopColors[0] = current.Primary;
                _stopColors[1] = current.Secondary;
                _stopColors[2] = current.Midpoint;
                _validStops[0] = true;
                ChkMidpoint.Checked = current.UseMidpoint;
                TrackAngle.Value = current.Angle;
                TrackCenterX.Value = current.CenterX;
                TrackCenterY.Value = current.CenterY;
            }
            _modeInitializing = false;
            RefreshModeLanguage();
            LoadStopEditor();
        }

        private bool IsGradientMode => _mode == WalpaColorMode.LinearGradient || _mode == WalpaColorMode.RadialGradient || _mode == WalpaColorMode.ConicGradient;
        private bool UsesSecondary => IsGradientMode || _mode == WalpaColorMode.Duotone;
        private bool UsesMidpoint => IsGradientMode && ChkMidpoint.Checked;

        private WalpaColorOptions CurrentOptions() => new WalpaColorOptions(_mode, _stopColors[0], _stopColors[1], _stopColors[2],
            UsesMidpoint, (int)TrackAngle.Value, (int)TrackCenterX.Value, (int)TrackCenterY.Value);

        private void RefreshModeLanguage()
        {
            var language = new TSGetLangs(WalpaMain.lang_path);
            bool updating = _modeInitializing;
            _modeInitializing = true;
            try
            {
                LabelMode.Text = language.TSReadLangs("WalpaColorPicker", "wcp_label_mode");
                LabelStop.Text = language.TSReadLangs("WalpaColorPicker", "wcp_label_stop");
                ChkMidpoint.Text = language.TSReadLangs("WalpaColorPicker", "wcp_midpoint");
                LabelAngle.Text = language.TSReadLangs("WalpaColorPicker", "wcp_angle");
                LabelCenter.Text = language.TSReadLangs("WalpaColorPicker", "wcp_center");
                LabelCenterX.Text = language.TSReadLangs("WalpaColorPicker", "wcp_center_x");
                LabelCenterY.Text = language.TSReadLangs("WalpaColorPicker", "wcp_center_y");
                LabelModePreview.Text = language.TSReadLangs("WalpaColorPicker", "wcp_mode_preview");
                LabelModeHint.Text = language.TSReadLangs("WalpaColorPicker", "wcp_mode_hint");
                TrackAngle.AccessibleName = LabelAngle.Text;
                TrackCenterX.AccessibleName = LabelCenterX.Text;
                TrackCenterY.AccessibleName = LabelCenterY.Text;
                CmbMode.BeginUpdate();
                try
                {
                    CmbMode.Items.Clear();
                    foreach (WalpaColorMode mode in Enum.GetValues(typeof(WalpaColorMode)))
                        CmbMode.Items.Add(language.TSReadLangs("WalpaColorPicker", WalpaColorOptions.ModeKey(mode)));
                    CmbMode.SelectedIndex = (int)_mode;
                }
                finally { CmbMode.EndUpdate(); }
            }
            finally { _modeInitializing = updating; }
            RefreshModeControls();
        }

        private void RefreshModeControls()
        {
            bool updating = _modeInitializing;
            _modeInitializing = true;
            try
            {
                var language = new TSGetLangs(WalpaMain.lang_path);
                int count = UsesMidpoint ? 3 : UsesSecondary ? 2 : 1;
                if (_editStop >= count) _editStop = 0;
                string primaryKey = _mode == WalpaColorMode.Duotone ? "wcp_stop_dark" : "wcp_stop_primary";
                string secondaryKey = _mode == WalpaColorMode.Duotone ? "wcp_stop_light" : "wcp_stop_secondary";
                CmbStop.BeginUpdate();
                try
                {
                    CmbStop.Items.Clear();
                    CmbStop.Items.Add(language.TSReadLangs("WalpaColorPicker", primaryKey));
                    if (UsesSecondary) CmbStop.Items.Add(language.TSReadLangs("WalpaColorPicker", secondaryKey));
                    if (UsesMidpoint) CmbStop.Items.Add(language.TSReadLangs("WalpaColorPicker", "wcp_stop_midpoint"));
                    CmbStop.SelectedIndex = _editStop;
                }
                finally { CmbStop.EndUpdate(); }
                CmbStop.Enabled = UsesSecondary;
                BtnStop1.AccessibleName = language.TSReadLangs("WalpaColorPicker", primaryKey);
                BtnStop2.AccessibleName = language.TSReadLangs("WalpaColorPicker", secondaryKey);
                BtnStop3.AccessibleName = language.TSReadLangs("WalpaColorPicker", "wcp_stop_midpoint");
                SwatchFrame2.Visible = UsesSecondary;
                SwatchFrame3.Visible = UsesMidpoint;
                ChkMidpoint.Enabled = IsGradientMode;
                TrackAngle.Enabled = LabelAngle.Enabled = LabelAngleValue.Enabled = _mode == WalpaColorMode.LinearGradient || _mode == WalpaColorMode.ConicGradient;
                bool center = _mode == WalpaColorMode.RadialGradient || _mode == WalpaColorMode.ConicGradient;
                TrackCenterX.Enabled = TrackCenterY.Enabled = LabelCenter.Enabled = LabelCenterX.Enabled = LabelCenterY.Enabled = LabelCenterXValue.Enabled = LabelCenterYValue.Enabled = center;
            }
            finally { _modeInitializing = updating; }
            LoadStopEditor();
            RefreshTrackStyles();
            UpdateModePreview();
        }

        private void LoadStopEditor()
        {
            _isUpdating = true;
            try
            {
                Color color = _stopColors[_editStop];
                PB_Preview.BackColor = color;
                _colorSelected = _validStops[_editStop];
                txtHex.Text = _colorSelected ? string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B) : string.Empty;
                txtR.Text = _colorSelected ? color.R.ToString() : string.Empty;
                txtG.Text = _colorSelected ? color.G.ToString() : string.Empty;
                txtB.Text = _colorSelected ? color.B.ToString() : string.Empty;
            }
            finally { _isUpdating = false; }
        }

        private void CmbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_modeInitializing || CmbMode.SelectedIndex < 0) return;
            _mode = (WalpaColorMode)CmbMode.SelectedIndex;
            RefreshModeControls();
        }

        private void CmbStop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_modeInitializing || CmbStop.SelectedIndex < 0) return;
            _editStop = CmbStop.SelectedIndex;
            LoadStopEditor();
            RefreshSwatches();
        }

        private void ModeSwatch_Click(object sender, EventArgs e)
        {
            int index = sender == BtnStop2 || sender == SwatchFrame2 ? 1 : sender == BtnStop3 || sender == SwatchFrame3 ? 2 : 0;
            if (index < CmbStop.Items.Count) CmbStop.SelectedIndex = index;
        }

        private void ModeOptionChanged(object sender, EventArgs e)
        {
            if (_modeInitializing) return;
            if (ReferenceEquals(sender, ChkMidpoint)) RefreshModeControls();
            else UpdateModePreview();
        }

        private void ModePreview_SizeChanged(object sender, EventArgs e)
        {
            if (!_modeInitializing) UpdateModePreview();
        }

        private void UpdateModeValues()
        {
            LabelAngleValue.Text = TrackAngle.Enabled ? TrackAngle.Value.ToString() + "°" : "–";
            LabelCenterXValue.Text = TrackCenterX.Enabled ? TrackCenterX.Value.ToString() + "%" : "–";
            LabelCenterYValue.Text = TrackCenterY.Enabled ? TrackCenterY.Value.ToString() + "%" : "–";
        }

        private static double LinearColorChannel(byte component)
        {
            double channel = component / 255.0;
            return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }

        private void RefreshSwatches()
        {
            Color accent = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
            Color border = TS_ThemeEngine.ColorMode(WalpaMain.theme, "DataGridGridColor");
            TSCustomButton[] buttons = { BtnStop1, BtnStop2, BtnStop3 };
            TSCustomPanel[] frames = { SwatchFrame1, SwatchFrame2, SwatchFrame3 };
            for (int i = 0; i < buttons.Length; i++)
            {
                var button = buttons[i];
                Color color = _stopColors[i];
                button.UseVisualStyleBackColor = false;
                button.BackColor = color;
                double luminance = 0.2126 * LinearColorChannel(color.R) + 0.7152 * LinearColorChannel(color.G) + 0.0722 * LinearColorChannel(color.B);
                button.TextColor = luminance > 0.179 ? Color.Black : Color.White;
                button.FlatAppearance.MouseOverBackColor = color;
                button.FlatAppearance.MouseDownBackColor = color;
                button.Text = string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
                // Use the enclosing panel fill as a complete inset selection ring, not a clipped button border.
                frames[i].BackColor = i == _editStop ? accent : border;
            }
        }

        private void RefreshTrackStyles()
        {
            Color background = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_BGColor2");
            Color accent = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
            Color hover = TS_ThemeEngine.ColorMode(WalpaMain.theme, "AccentColorHover");
            Color border = TS_ThemeEngine.ColorMode(WalpaMain.theme, "DataGridGridColor");
            Color muted = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor2");
            Color text = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor1");
            foreach (TSCustomLabel label in new[] { LabelAngle, LabelAngleValue, LabelCenter, LabelCenterX, LabelCenterY, LabelCenterXValue, LabelCenterYValue })
                label.ForeColor = label.Enabled ? text : muted;
            foreach (TSCustomTrackBar track in new[] { TrackAngle, TrackCenterX, TrackCenterY })
            {
                track.BackColor = background;
                track.TrackColor = border;
                track.TrackFillColor = track.Enabled ? accent : border;
                track.ThumbColor = track.Enabled ? accent : muted;
                track.ThumbHoverColor = track.Enabled ? hover : muted;
                track.ThumbPressedColor = track.Enabled ? accent : muted;
                track.ThumbBorderColor = border;
            }
        }

        private void ApplyModeTheme()
        {
            Color background = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_BGColor2");
            Color button = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_BGColor");
            Color text = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor1");
            Color border = TS_ThemeEngine.ColorMode(WalpaMain.theme, "DataGridGridColor");
            Color accent = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
            Color contrast = TS_ThemeEngine.ColorMode(WalpaMain.theme, "DynamicThemeActiveBtnBGColor");
            PanelMode.BackColor = PanelModePreview.BackColor = background;
            PanelMode.BorderColor = PanelModePreview.BorderColor = border;
            foreach (Control control in PanelMode.Controls)
            {
                if (control is TSCustomLabel label)
                {
                    label.ForeColor = text;
                    label.BackColor = background;
                }
                else if (control is TSCustomComboBox combo)
                {
                    // Same complete theme mapping as Glow, with Walpa's own palette keys.
                    combo.BackColor = combo.HoverBackColor = combo.DisabledBackColor = background;
                    combo.ForeColor = combo.ArrowColor = combo.HoverForeColor = combo.DisabledForeColor = combo.DisabledArrowColor = text;
                    combo.ButtonColor = combo.HoverButtonColor = combo.DisabledButtonColor = button;
                    combo.BorderColor = combo.FocusedBorderColor = border;
                    combo.SelectedBackColor = accent;
                    combo.SelectedForeColor = contrast;
                }
                else if (control is TSCustomCheckBox check)
                {
                    check.ForeColor = text;
                    check.BackColor = background;
                    check.CheckedColor = accent;
                    check.CheckMarkColor = contrast;
                    check.UncheckedBorderColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor2");
                    check.UncheckedBackColor = Color.Transparent;
                }
            }
            RefreshTrackStyles();
            RefreshSwatches();
        }


        private void UpdateModePreview()
        {
            if (_modeInitializing || IsDisposed || Disposing || PB_ModePreview == null ||
                PB_ModePreview.ClientSize.Width <= 0 || PB_ModePreview.ClientSize.Height <= 0) return;
            UpdateModeValues();
            RefreshSwatches();
            try
            {
                var next = WalpaImageModule.RenderModeSample(PB_ModePreview.ClientSize, CurrentOptions());
                var previous = PB_ModePreview.Image;
                PB_ModePreview.Image = next;
                previous?.Dispose();
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }

        private void DisposeModePreview()
        {
            if (PB_ModePreview == null) return;
            var previous = PB_ModePreview.Image;
            PB_ModePreview.Image = null;
            previous?.Dispose();
        }

        private void InvalidateActiveColor()
        {
            _colorSelected = false;
            _validStops[_editStop] = false;
        }

        // PRE-LOAD
        // ======================================================================================================
        public void Walpa_Color_Picker_Preloader()
        {
            try
            {
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_BGColor");
                //
                foreach (Control control_items in this.Controls)
                {
                    if (control_items is TSCustomLabel ui_label)
                    {
                        ui_label.ForeColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor1");
                    }
                    if (control_items is TextBox ui_textbox)
                    {
                        ui_textbox.BackColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_BGColor2");
                        ui_textbox.ForeColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_LabelColor1");
                    }
                    if (control_items is TSCustomButton ui_button)
                    {
                        ui_button.ForeColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "DynamicThemeActiveBtnBGColor");
                        ui_button.BackColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(WalpaMain.theme, "AccentColorHover");
                    }
                }
                //
                ApplyModeTheme();
                RefreshModeLanguage();
                TSImageRenderer(BtnSave, WalpaMain.theme == 1 ? Resources.ct_confirm_light : Resources.ct_confirm_dark, 17, ContentAlignment.MiddleRight);
                // ======================================================================================================
                // TEXTS
                TSGetLangs software_lang = new TSGetLangs(WalpaMain.lang_path);
                Text = string.Format(software_lang.TSReadLangs("WalpaColorPicker", "wcp_title"), Application.ProductName);
                LabelPreMade.Text = software_lang.TSReadLangs("WalpaColorPicker", "wcp_label_premade");
                LabelColorPicker.Text = software_lang.TSReadLangs("WalpaColorPicker", "wcp_label_color_picker");
                LabelManual.Text = software_lang.TSReadLangs("WalpaColorPicker", "wcp_label_manual");
                LabelPreview.Text = software_lang.TSReadLangs("WalpaColorPicker", "wcp_label_preview");
                BtnSave.Text = " " + software_lang.TSReadLangs("WalpaColorPicker", "wcp_button_select");
            }
            catch (Exception) { }
        }
        // LOAD
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                Walpa_Color_Picker_Preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        private void WalpaColorPicker_Load(object sender, EventArgs e)
        {
            Walpa_Color_Picker_Preloader();
        }
        // RENDER RGB SELECTOR
        // ======================================================================================================
        private Bitmap _gradientBitmap;

        private void DisposeGradient()
        {
            _gradientBitmap?.Dispose();
            _gradientBitmap = null;
        }

        private Color GradientColor(int x, int y, int width, int height)
        {
            double hue = 360.0 * x / Math.Max(1, width - 1);
            int middle = Math.Max(1, height / 2);
            Color color = ColorFromHue(hue);
            if (y <= middle)
            {
                double factor = (double)y / middle;
                return Color.FromArgb((int)Math.Round(255 - (255 - color.R) * factor),
                    (int)Math.Round(255 - (255 - color.G) * factor),
                    (int)Math.Round(255 - (255 - color.B) * factor));
            }
            double shade = Math.Max(0, (double)(height - 1 - y) / Math.Max(1, height - 1 - middle));
            return Color.FromArgb((int)Math.Round(color.R * shade), (int)Math.Round(color.G * shade), (int)Math.Round(color.B * shade));
        }

        private unsafe void PnlGradient_Paint(object sender, PaintEventArgs e)
        {
            int width = pnlGradient.ClientSize.Width, height = pnlGradient.ClientSize.Height;
            if (width <= 0 || height <= 0) return;
            if (_gradientBitmap == null || _gradientBitmap.Width != width || _gradientBitmap.Height != height)
            {
                DisposeGradient();
                var gradient = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                try
                {
                    var data = gradient.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, gradient.PixelFormat);
                    try
                    {
                        for (int y = 0; y < height; y++)
                        {
                            int* row = (int*)((byte*)data.Scan0.ToPointer() + y * data.Stride);
                            for (int x = 0; x < width; x++) row[x] = GradientColor(x, y, width, height).ToArgb();
                        }
                    }
                    finally { gradient.UnlockBits(data); }
                    _gradientBitmap = gradient;
                }
                catch { gradient.Dispose(); throw; }
            }
            e.Graphics.DrawImageUnscaled(_gradientBitmap, 0, 0);
        }

        private void UpdateUI(Color getColor, Control triggerElement)
        {
            _isUpdating = true;
            try
            {
                _colorSelected = true;
                _validStops[_editStop] = true;
                _stopColors[_editStop] = getColor;
                PB_Preview.BackColor = getColor;
                if (triggerElement != txtHex) txtHex.Text = string.Format("#{0:X2}{1:X2}{2:X2}", getColor.R, getColor.G, getColor.B);
                if (triggerElement != txtR) txtR.Text = getColor.R.ToString();
                if (triggerElement != txtG) txtG.Text = getColor.G.ToString();
                if (triggerElement != txtB) txtB.Text = getColor.B.ToString();
            }
            finally { _isUpdating = false; }
            UpdateModePreview();
        }

        private void PnlGradient_SelectColor(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || pnlGradient.ClientSize.Width <= 0 || pnlGradient.ClientSize.Height <= 0) return;
            int width = pnlGradient.ClientSize.Width, height = pnlGradient.ClientSize.Height;
            int x = Math.Max(0, Math.Min(e.X, width - 1)), y = Math.Max(0, Math.Min(e.Y, height - 1));
            UpdateUI(GradientColor(x, y, width, height), null);
        }

        private Color ColorFromHue(double hue)
        {
            double hi = Math.Floor(hue / 60.0) % 6;
            double f = (hue / 60.0) - Math.Floor(hue / 60.0);
            int v = 255;
            int p = 0;
            int q = (int)(255 * (1 - f));
            int t = (int)(255 * f);
            if (hi == 0) return Color.FromArgb(v, t, p);
            if (hi == 1) return Color.FromArgb(q, v, p);
            if (hi == 2) return Color.FromArgb(p, v, t);
            if (hi == 3) return Color.FromArgb(p, q, v);
            if (hi == 4) return Color.FromArgb(t, p, v);
            return Color.FromArgb(v, p, q);
        }
        // PRE MADE COLORS SELECTOR
        // ======================================================================================================
        private void PreMadeColors_Click(object sender, EventArgs e)
        {
            if (sender is Control clickedBox)
            {
                UpdateUI(clickedBox.BackColor, null);
            }
        }
        // HEX TEXT SELECTOR
        // ======================================================================================================
        private void TxtHex_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            InvalidateActiveColor();
            string hex = txtHex.Text.Trim();
            if (hex.Length == 0) return;
            if (!hex.StartsWith("#", StringComparison.Ordinal))
            {
                _isUpdating = true;
                try { txtHex.Text = "#" + hex; txtHex.SelectionStart = txtHex.Text.Length; }
                finally { _isUpdating = false; }
                hex = txtHex.Text;
            }
            if (hex.Length != 7 || !int.TryParse(hex.Substring(1), NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture, out int rgb)) return;
            UpdateUI(Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255), txtHex);
        }

        private void RGB_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || !(sender is TextBox activeBox)) return;
            InvalidateActiveColor();
            if (int.TryParse(activeBox.Text, out int number) && number > 255)
            {
                _isUpdating = true;
                try { activeBox.Text = "255"; activeBox.SelectionStart = activeBox.Text.Length; }
                finally { _isUpdating = false; }
            }
            if (int.TryParse(txtR.Text, out int r) && int.TryParse(txtG.Text, out int g) && int.TryParse(txtB.Text, out int b) &&
                r >= 0 && r <= 255 && g >= 0 && g <= 255 && b >= 0 && b <= 255)
                UpdateUI(Color.FromArgb(r, g, b), activeBox);
        }

        private void RGB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        // SAVE AND APPLY MAIN FORM
        // ======================================================================================================
        private bool TryAcceptOptions()
        {
            if (!_validStops[0] || (UsesSecondary && !_validStops[1]) || (UsesMidpoint && !_validStops[2])) return false;
            SelectedOptions = CurrentOptions();
            return true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!TryAcceptOptions())
            {
                TSGetLangs software_lang = new TSGetLangs(WalpaMain.lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("WalpaColorPicker", "wcp_alert_select"));
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        // DISPOSE
        // ======================================================================================================
        protected override void OnFormClosed(FormClosedEventArgs e) { base.OnFormClosed(e); }
    }
}