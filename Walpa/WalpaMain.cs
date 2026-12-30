using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
using Walpa.Properties;
// TS Modules
using static Walpa.TSModules;
using FormsTimer = global::System.Windows.Forms.Timer;

namespace Walpa
{

    public partial class WalpaMain : Form
    {
        public WalpaMain()
        {
            InitializeComponent();
            // LANGUAGE SET MODES
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            //
            PB_Before.SizeMode = PictureBoxSizeMode.Zoom;
            PB_After.SizeMode = PictureBoxSizeMode.Zoom;
            _previewResizeTimer = new FormsTimer(components) { Interval = 150 };
            _previewResizeTimer.Tick += (sender, e) => { _previewResizeTimer.Stop(); QueuePreview(); };
            PB_Before.SizeChanged += (sender, e) => ScheduleResizePreview();
            PB_After.SizeChanged += (sender, e) => ScheduleResizePreview();
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path;
        public static int theme, themeSystem, startup_status, listview_status;
        // UI COLORS
        // ======================================================================================================
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine()
        {
            try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
            // DOUBLE BUFFER TABLE LAYOUT PANEL
            typeof(TableLayoutPanel).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, TLP_Buttons, new object[] { true });
            typeof(TableLayoutPanel).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, TLP_PictureBox, new object[] { true });
            // THEME - LANG - STARTUP MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            var (langResource, selectedMenuItem, _) = languageFiles.ContainsKey(lang_mode) ? languageFiles[lang_mode] : languageFiles["en"];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            string listview_mode = software_read_settings.TSReadSettings(ts_settings_container, "ListViewStatus");
            listview_status = int.TryParse(listview_mode, out int lvm_status) && (lvm_status == 0 || lvm_status == 1) ? lvm_status : 0;
            fileNameToolStripMenuItem.Checked = listview_status == 0;
            fullPathToolStripMenuItem.Checked = listview_status == 1;
        }
        // MAIN TOOLTIP SETTINGS
        // ======================================================================================================
        private void MainToolTip_Draw(object sender, DrawToolTipEventArgs e) { e.DrawBackground(); e.DrawBorder(); e.DrawText(); }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld) Theme_engine(theme);
            }
            catch { }
            finally { this.ResumeLayout(true); }
            this.PerformLayout();
            this.Invalidate(true);
            QueuePreview();
        }
        // LOAD
        // ======================================================================================================
        private void WalpaMain_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            HeaderMenu.Cursor = Cursors.Hand;
            // LOAD MODULE PRELOAD
            RunSoftwareEngine();
            ApplyDpiScaling();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // MODULE
        // ======================================================================================================
        public class TS_FileItem
        {
            public string FileName { get; set; }
            public string FullPath { get; set; }
            public long FileSize { get; set; }
            private bool _showFullPath = false;
            public void SetDisplayMode(bool showFullPath)
            {
                _showFullPath = showFullPath;
            }
            public override string ToString()
            {
                return _showFullPath ? FullPath : FileName;
            }
        }
        // FIELDS
        // ======================================================================================================
        private static readonly WalpaColorOptions DefaultColorOptions = WalpaColorOptions.Solid(Color.Black);
        private WalpaColorOptions _selectedOptions = DefaultColorOptions;
        private bool _isColorSelected = false;
        private string _saveDirectory = string.Empty;
        private bool _isProcessing;
        private bool _closeAfterOperation;
        private bool _isUpdaterLaunching;
        private CancellationTokenSource _operationCancellation;
        private CancellationTokenSource _previewCancellation;
        private Task _previewWorker = Task.CompletedTask;
        private PreviewRequest _pendingPreview;
        private readonly FormsTimer _previewResizeTimer;
        private void ScheduleResizePreview()
        {
            if (_previewResizeTimer == null || IsDisposed || Disposing || _isProcessing || ListIcons.SelectedIndex < 0) return;
            _previewResizeTimer.Stop();
            _previewResizeTimer.Start();
        }
        private const string _filterString = "|*.png;*.jpg;*.jpeg;*.bmp;*.tiff;*.tif";

        private sealed class PreviewRequest
        {
            internal string Path;
            internal Size Size;
            internal WalpaColorOptions Options;
            internal bool HasColor;
        }
        private sealed class PreviewResult : IDisposable
        {
            internal Bitmap Before;
            internal Bitmap After;
            public void Dispose() { Before?.Dispose(); After?.Dispose(); }
        }

        private void LoadImageToPictureBox(PictureBox pictureBox, Image image)
        {
            var oldImage = pictureBox.Image;
            pictureBox.Image = image;
            if (oldImage != null && !ReferenceEquals(oldImage, image)) oldImage.Dispose();
        }

        private void CancelPreview()
        {
            _previewResizeTimer?.Stop();
            _pendingPreview = null;
            _previewCancellation?.Cancel();
        }

        private void QueuePreview()
        {
            CancelPreview();
            if (IsDisposed || Disposing || _isProcessing || PB_Before == null || PB_After == null || ListIcons == null) return;
            LoadImageToPictureBox(PB_Before, null);
            LoadImageToPictureBox(PB_After, null);
            MainToolTip.SetToolTip(PB_Before, string.Empty);
            MainToolTip.SetToolTip(PB_After, string.Empty);
            if (!(ListIcons.SelectedItem is TS_FileItem selected)) { if (_previewWorker.IsCompleted) ListIcons.ResumeThumbnails(); return; }
            ListIcons.SuspendThumbnails();
            int width = Math.Min(1024, Math.Max(128, Math.Max(PB_Before.ImageViewport.Width, PB_After.ImageViewport.Width)));
            int height = Math.Min(1024, Math.Max(128, Math.Max(PB_Before.ImageViewport.Height, PB_After.ImageViewport.Height)));
            _pendingPreview = new PreviewRequest { Path = selected.FullPath, Size = new Size(width, height), Options = CurrentColorOptions, HasColor = _isColorSelected };
            if (_previewWorker.IsCompleted) _previewWorker = RunPreviewLoopAsync();
        }

        private static PreviewResult CreatePreview(PreviewRequest request, CancellationToken token)
        {
            var result = new PreviewResult();
            try
            {
                result.Before = WalpaImageModule.LoadImage(request.Path, token, request.Size);
                if (request.HasColor) result.After = WalpaImageModule.ApplyMode(result.Before, request.Options, token);
                token.ThrowIfCancellationRequested();
                return result;
            }
            catch { result.Dispose(); throw; }
        }

        private async Task RunPreviewLoopAsync()
        {
            try
            {
                await ListIcons.ThumbnailWork;
                while (_pendingPreview != null && !IsDisposed && !Disposing)
                {
                    var request = _pendingPreview;
                    _pendingPreview = null;
                    using (var cancellation = new CancellationTokenSource())
                    {
                        _previewCancellation = cancellation;
                        try
                        {
                            using (var result = await Task.Run(() => CreatePreview(request, cancellation.Token)))
                            {
                                if (!cancellation.IsCancellationRequested && !IsDisposed && !Disposing && !_isProcessing)
                                {
                                    LoadImageToPictureBox(PB_Before, result.Before);
                                    result.Before = null;
                                    LoadImageToPictureBox(PB_After, result.After);
                                    result.After = null;
                                }
                            }
                        }
                        catch (OperationCanceledException) { }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex);
                            if (!cancellation.IsCancellationRequested && !IsDisposed && !Disposing && !_isProcessing)
                            {
                                string message = FailureReason(ex, new TSGetLangs(lang_path));
                                MainToolTip.SetToolTip(PB_Before, message);
                                MainToolTip.SetToolTip(PB_After, message);
                            }
                        }
                        finally { _previewCancellation = null; }
                    }
                }
            }
            finally { if (!IsDisposed && !Disposing && !_isProcessing) ListIcons.ResumeThumbnails(); }
        }
        // REFRESH LIST VIEW MODE
        // ======================================================================================================

        private void RefreshListViewDisplay()
        {
            bool showFullPath = (listview_status == 1);
            foreach (TS_FileItem item in ListIcons.Items)
            {
                item.SetDisplayMode(showFullPath);
            }
            ListIcons.Invalidate(); // or ListIcons.Refresh();
            ListIcons.UpdateHorizontalExtent();
        }
        // ADD FILES TO LIST
        // ======================================================================================================
        private async void AddFilesToList(string[] items)
        {
            var language = new TSGetLangs(lang_path);
            try
            {
                var result = await ScanAndAddFilesAsync(items);
                if (!IsDisposed && !Disposing && !_closeAfterOperation && result != null && (result.Skipped > 0 || result.Limited))
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("WalpaMain", "wm_scan_skipped"), result.Skipped,
                        result.Limited ? language.TSReadLangs("WalpaMain", "wm_scan_limit") : string.Empty));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                if (!IsDisposed && !Disposing && !_closeAfterOperation)
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("WalpaMain", "wm_operation_error"));
            }
        }

        private async Task<WalpaImageModule.ScanResult> ScanAndAddFilesAsync(string[] items)
        {
            if (_isProcessing || _isUpdaterLaunching || items == null || items.Length == 0) return null;
            var language = new TSGetLangs(lang_path);
            string originalTitle = Text;
            var cancellation = BeginOperation();
            if (cancellation == null) return null;
            try
            {
                Text = language.TSReadLangs("WalpaMain", "wm_scan_running");
                var existing = ListIcons.Items.Cast<TS_FileItem>().Select(item => item.FullPath).ToArray();
                var result = await Task.Run(() => WalpaImageModule.ScanFiles(items, existing, cancellation.Token));
                if (IsDisposed || Disposing || cancellation.IsCancellationRequested) return null;
                bool showFullPath = listview_status == 1;
                var added = result.Files.Select(file =>
                {
                    var item = new TS_FileItem { FileName = Path.GetFileName(file.Path), FullPath = file.Path, FileSize = file.Size };
                    item.SetDisplayMode(showFullPath);
                    return item;
                }).ToArray();
                ListIcons.BeginUpdate();
                try { ListIcons.Items.AddRange(added); }
                finally { ListIcons.EndUpdate(); }
                UpdateItemCount();
                return result;
            }
            catch (OperationCanceledException) { return null; }
            finally
            {
                if (!IsDisposed && !Disposing) Text = originalTitle;
                FinishOperation(cancellation);
            }
        }


        private long GetTotalFileSize()
        {
            long total = 0;
            foreach (TS_FileItem item in ListIcons.Items) total += item.FileSize;
            return total;
        }

        private void UpdateItemCount()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (ListIcons.Items.Count > 0)
                LabelIconCount_V.Text = string.Format(software_lang.TSReadLangs("WalpaMain", "wm_icon_count"), ListIcons.Items.Count, "\n", TS_FormatSize(GetTotalFileSize()));
            else LabelIconCount_V.Text = software_lang.TSReadLangs("WalpaMain", "wm_icon_not_yet");
        }

        // BUTTON SELECT
        // ======================================================================================================

        private void BtnSelect_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                ofd.Filter = string.Format(software_lang.TSReadLangs("WalpaMain", "wm_filter_image"), _filterString);
                ofd.Title = string.Format(software_lang.TSReadLangs("WalpaMain", "wm_filter_title"), Application.ProductName);
                ofd.Multiselect = true;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    AddFilesToList(ofd.FileNames);
                }
            }
        }
        // DRAG & DROP
        // ======================================================================================================
        private void WalpaMain_DragEnter(object sender, DragEventArgs e)
        {
            if (_isProcessing)
            {
                e.Effect = DragDropEffects.None;
                return;
            }
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }
        private void WalpaMain_DragDrop(object sender, DragEventArgs e)
        {
            if (_isProcessing)
            {
                return;
            }
            string[] droppedFiles = e.Data.GetData(DataFormats.FileDrop) as string[];
            AddFilesToList(droppedFiles);
        }
        // CLEAR SELECTION - COPY & PASTE SUPPORT
        // ======================================================================================================
        private void WalpaMain_KeyDown(object sender, KeyEventArgs e)
        {
            // CLEAR SELECTION
            if (e.KeyCode == Keys.Escape)
            {
                if (_isProcessing) { _operationCancellation?.Cancel(); e.Handled = true; return; }
                ResetAllPreviews();
                e.Handled = true;
                return;
            }
            // PASTE ALGORITHM
            if (e.Control && e.KeyCode == Keys.V)
            {
                if (_isProcessing)
                {
                    e.Handled = true;
                    return;
                }
                try
                {
                    IDataObject clipboardData = Clipboard.GetDataObject();
                    if (clipboardData != null)
                    {
                        if (clipboardData.GetDataPresent(DataFormats.FileDrop))
                        {
                            string[] files = (string[])clipboardData.GetData(DataFormats.FileDrop);
                            if (files != null && files.Length > 0)
                            {
                                AddFilesToList(files);
                            }
                        }
                        else if (clipboardData.GetDataPresent(DataFormats.Text))
                        {
                            string text = (string)clipboardData.GetData(DataFormats.Text);
                            if (!string.IsNullOrEmpty(text))
                            {
                                string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                                var validPaths = lines.Select(l => l.Trim().Trim('"')).Where(p => p.Length > 0).ToArray();
                                if (validPaths.Length > 0)
                                {
                                    AddFilesToList(validPaths);
                                }
                            }
                        }
                    }
                }
                catch (Exception) { }
                e.Handled = true;
            }
        }
        // SAVE LOCATION
        // ======================================================================================================
        private void BtnSaveLocation_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                fbd.Description = software_lang.TSReadLangs("WalpaMain", "wm_filter_save_tag");
                fbd.ShowNewFolderButton = true;
                fbd.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _saveDirectory = fbd.SelectedPath;
                    LabelSLocation_V.Text = _saveDirectory;
                }
            }
        }
        // COLOR PICKER
        // ======================================================================================================
        private WalpaColorOptions CurrentColorOptions => _selectedOptions;

        private static string HexColor(Color color) => string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);

        private void UpdateSelectedModeDisplay()
        {
            if (LabelSelectedMode == null || PB_Color == null) return;
            LabelSelectedMode.Visible = _isColorSelected;
            if (!_isColorSelected)
            {
                LabelSelectedMode.Text = string.Empty;
                PB_Color.Invalidate();
                return;
            }
            var options = CurrentColorOptions;
            var language = new TSGetLangs(lang_path);
            string mode = language.TSReadLangs("WalpaColorPicker", WalpaColorOptions.ModeKey(options.Mode));
            string colors = HexColor(options.Primary);
            if (options.UseMidpoint) colors += "  /  " + HexColor(options.Midpoint);
            if (options.UsesSecondary) colors += "  /  " + HexColor(options.Secondary);
            LabelSelectedMode.Text = mode + "  |  " + colors;
            PB_Color.BackColor = options.Primary;
            PB_Color.Invalidate();
        }

        private void PB_Color_Paint(object sender, PaintEventArgs e)
        {
            if (!_isColorSelected || PB_Color.ClientSize.Width <= 0 || PB_Color.ClientSize.Height <= 0) return;
            try
            {
                using (var sample = WalpaImageModule.RenderModeSample(PB_Color.ClientSize, CurrentColorOptions))
                    e.Graphics.DrawImageUnscaled(sample, 0, 0);
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }

        private void BtnColorPicker_Click(object sender, EventArgs e)
        {
            using (WalpaColorPicker pickerModule = new WalpaColorPicker(_isColorSelected ? CurrentColorOptions : null))
            {
                var result = pickerModule.ShowDialog(this);
                ApplyPickerResult(result, pickerModule.SelectedOptions);
            }
        }

        private void ApplyPickerResult(DialogResult result, WalpaColorOptions options)
        {
            if (result != DialogResult.OK || options == null) return;
            _selectedOptions = options;
            PB_Color.BackColor = options.Primary;
            LabelColor.Visible = true;
            PB_Color.Visible = true;
            _isColorSelected = true;
            UpdateSelectedModeDisplay();
            if (ListIcons.SelectedItem is TS_FileItem) QueuePreview();
        }

        // UPDATE AFTER IMAGE
        // ======================================================================================================
        private void ListIcons_SelectedIndexChanged(object sender, EventArgs e) { QueuePreview(); }

        private CancellationTokenSource BeginOperation()
        {
            if (_isProcessing || _isUpdaterLaunching || IsDisposed || Disposing) return null;
            var cancellation = new CancellationTokenSource();
            _operationCancellation = cancellation;
            _isProcessing = true;
            ListIcons.SuspendThumbnails();
            CancelPreview();
            SetOperationControls(true);
            return cancellation;
        }

        private void SetOperationControls(bool busy)
        {
            BtnClearList.Enabled = !busy;
            BtnSelect.Enabled = !busy;
            BtnColorPicker.Enabled = !busy;
            BtnSaveLocation.Enabled = !busy;
            ListIcons.Enabled = !busy;
            HeaderMenu.Enabled = !busy;
            BtnConvert.Enabled = !_isUpdaterLaunching;
            BtnConvert.Text = " " + new TSGetLangs(lang_path).TSReadLangs("WalpaMain", busy ? "wm_btn_cancel_operation" : "wm_btn_convert");
            checkForUpdatesToolStripMenuItem.Enabled = !busy && _tsUpdateCheckActive == 0;
        }

        private void FinishOperation(CancellationTokenSource cancellation)
        {
            if (ReferenceEquals(_operationCancellation, cancellation)) _operationCancellation = null;
            cancellation.Dispose();
            _isProcessing = false;
            if (IsDisposed || Disposing) return;
            SetOperationControls(false);
            PB_Front.Width = 0;
            PB_Back.Visible = false;
            PB_Front.Visible = false;
            if (_closeAfterOperation)
            {
                BeginInvoke(new Action(Close));
                return;
            }
            ListIcons.ResumeThumbnails();
            QueuePreview();
        }

        private string FailureReason(Exception exception, TSGetLangs language)
        {
            string key;
            if (exception is WalpaImageModule.ImageLimitException) key = "wm_error_image_limit";
            else if (exception is WalpaImageModule.MultipleFramesException) key = "wm_error_multi_frame";
            else if (exception is FileNotFoundException || exception is DirectoryNotFoundException) key = "wm_error_missing";
            else if (exception is UnauthorizedAccessException || exception is IOException && !(exception is WalpaImageModule.InvalidImageException)) key = "wm_error_io";
            else key = "wm_error_invalid_image";
            return language.TSReadLangs("WalpaMain", key);
        }

        private sealed class BatchResult
        {
            internal int Total;
            internal int Successful;
            internal string Directory;
            internal string Message;
        }

        private async void BtnConvert_Click(object sender, EventArgs e)
        {
            if (_isProcessing) { _operationCancellation?.Cancel(); return; }
            if (_isUpdaterLaunching) return;
            var language = new TSGetLangs(lang_path);
            if (ListIcons.Items.Count == 0)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("WalpaMain", "wm_warning_list_zero"));
                return;
            }
            if (!_isColorSelected)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("WalpaMain", "wm_warning_color"));
                return;
            }
            if (string.IsNullOrEmpty(_saveDirectory))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("WalpaMain", "wm_warning_save_directory"));
                return;
            }
            if (TS_MessageBoxEngine.TS_MessageBox(this, 10, language.TSReadLangs("WalpaMain", "wm_process_query")) != DialogResult.Yes) return;
            var result = await ConvertBatchAsync();
            if (result == null || IsDisposed || Disposing || _closeAfterOperation) return;
            if (result.Successful == result.Total)
            {
                var answer = TS_MessageBoxEngine.TS_MessageBox(this, 5, result.Message);
                if (answer == DialogResult.Yes)
                {
                    try { Process.Start(new ProcessStartInfo(result.Directory) { UseShellExecute = true }); }
                    catch (Exception ex) { Debug.WriteLine(ex); TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("WalpaMain", "wm_operation_error")); }
                }
            }
            else TS_MessageBoxEngine.TS_MessageBox(this, 2, result.Message);
        }

        private async Task<BatchResult> ConvertBatchAsync()
        {
            if (_isProcessing || _isUpdaterLaunching || !_isColorSelected || string.IsNullOrEmpty(_saveDirectory) || ListIcons.Items.Count == 0) return null;
            var language = new TSGetLangs(lang_path);
            string directory = _saveDirectory;
            WalpaColorOptions options = CurrentColorOptions;
            var items = ListIcons.Items.Cast<TS_FileItem>().ToArray();
            var successful = new HashSet<TS_FileItem>();
            var errors = new List<string>();
            int failed = 0;
            string originalTitle = Text;
            var cancellation = BeginOperation();
            if (cancellation == null) return null;
            try
            {
                PB_Back.Visible = true;
                PB_Front.Visible = true;
                PB_Front.Width = 0;
                Text = string.Format(language.TSReadLangs("WalpaMain", "wm_process_running"), Application.ProductName, "0%", 0, items.Length);
                // A full-resolution batch never overlaps background thumbnail or preview decoding.
                await _previewWorker;
                await ListIcons.ThumbnailWork;
                var progressClock = Stopwatch.StartNew();
                for (int i = 0; i < items.Length; i++)
                {
                    if (cancellation.IsCancellationRequested) break;
                    var item = items[i];
                    try
                    {
                        await Task.Run(() => WalpaImageModule.ConvertFileWithMode(item.FullPath, directory, options, cancellation.Token));
                        successful.Add(item);
                    }
                    catch (OperationCanceledException) { break; }
                    catch (Exception ex)
                    {
                        failed++;
                        Debug.WriteLine(ex);
                        if (errors.Count < 8) errors.Add(item.FileName + ": " + FailureReason(ex, language));
                    }
                    if (IsDisposed || Disposing) return null;
                    int done = successful.Count + failed;
                    if (progressClock.ElapsedMilliseconds >= 50 || done == items.Length)
                    {
                        int percentage = (int)((long)done * 100 / items.Length);
                        Text = string.Format(language.TSReadLangs("WalpaMain", "wm_process_running"), Application.ProductName, percentage + "%", done, items.Length);
                        PB_Front.Width = (int)((long)PB_Back.Width * percentage / 100);
                        progressClock.Restart();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                if (errors.Count < 8) errors.Add(language.TSReadLangs("WalpaMain", "wm_operation_error"));
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    Text = originalTitle;
                    ListIcons.ClearThumbnails();
                    ListIcons.BeginUpdate();
                    try
                    {
                        ListIcons.Items.Clear();
                        ListIcons.Items.AddRange(items.Where(item => !successful.Contains(item)).ToArray());
                    }
                    finally { ListIcons.EndUpdate(); }
                    UpdateItemCount();
                    if (successful.Count == items.Length) ResetToDefaults();
                }
                FinishOperation(cancellation);
            }
            int remaining = items.Length - successful.Count - failed;
            string message = successful.Count == items.Length ?
                string.Format(language.TSReadLangs("WalpaMain", "wm_success_convert"), successful.Count, directory, "\n\n") :
                string.Format(language.TSReadLangs("WalpaMain", "wm_result_summary"), successful.Count, failed, remaining) +
                    (errors.Count == 0 ? string.Empty : "\n\n" + string.Join("\n", errors));
            return new BatchResult { Total = items.Length, Successful = successful.Count, Directory = directory, Message = message };
        }

        // BUTTON CLEAR LIST
        // ======================================================================================================

        private void BtnClearList_Click(object sender, EventArgs e)
        {
            ListIcons.ClearThumbnails();
            ListIcons.Items.Clear();
            ResetAllPreviews();
            UpdateItemCount();
        }
        // RESET TO DEFAULTS
        // ======================================================================================================
        private void ResetToDefaults()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            //
            _selectedOptions = DefaultColorOptions;
            _isColorSelected = false;
            _saveDirectory = string.Empty;
            //
            LabelSLocation_V.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_save_location_null");
            PB_Color.BackColor = Color.Transparent;
            //
            LabelColor.Visible = false;
            PB_Color.Visible = false;
            UpdateSelectedModeDisplay();
            //
            ListIcons.ClearThumbnails();
            ListIcons.Items.Clear();
            ResetAllPreviews();
            UpdateItemCount();
            //
            PB_Front.Width = 0;
            PB_Back.Visible = false;
            PB_Front.Visible = false;
        }
        // RESET ALL PREVIEWS
        // ======================================================================================================
        private void ResetAllPreviews()
        {
            CancelPreview();
            LoadImageToPictureBox(PB_Before, null);
            LoadImageToPictureBox(PB_After, null);
            ListIcons.SelectedIndex = -1;
        }
        // ======================================================================================================
        // THEME SETTINGS
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(listViewModeToolStripMenuItem, Resources.tm_listview_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnClearList, Resources.ct_clean_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnSelect, Resources.ct_file_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnColorPicker, Resources.ct_color_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnSaveLocation, Resources.ct_save_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnConvert, Resources.ct_convert_light, 15, ContentAlignment.MiddleRight);
                }
                else if (theme == 0)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(listViewModeToolStripMenuItem, Resources.tm_listview_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnClearList, Resources.ct_clean_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnSelect, Resources.ct_file_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnColorPicker, Resources.ct_color_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnSaveLocation, Resources.ct_save_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnConvert, Resources.ct_convert_dark, 15, ContentAlignment.MiddleRight);
                }
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                // TOOLTIP
                MainToolTip.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainToolTip.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER MENU
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                // CONTENT BG
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                foreach (Control control_items in this.Controls)
                {
                    if (control_items is TSCustomListBox ui_list)
                    {
                        ui_list.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                        ui_list.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                        ui_list.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_list.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "DynamicThemeActiveBtnBGColor");
                    }
                }
                //
                var allPictureBox = PB_BeforePanel.Controls.Cast<Control>().Concat(PB_AfterPanel.Controls.Cast<Control>());
                foreach (Control control_items in allPictureBox)
                {
                    if (control_items is PictureBox ui_picture_box)
                    {
                        ui_picture_box.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                    }
                    if (control_items is TSCustomLabel ui_label)
                    {
                        ui_label.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                }
                //
                PanelStatus.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                foreach (Control control_items in PanelStatus.Controls)
                {
                    if (control_items is TSCustomLabel ui_label)
                    {
                        ui_label.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                }
                //
                var allButtons = this.Controls.Cast<Control>().Concat(TLP_Buttons.Controls.Cast<Control>());
                foreach (Control control_items in allButtons)
                {
                    if (control_items is TSCustomButton ui_button)
                    {
                        ui_button.ForeColor = TS_ThemeEngine.ColorMode(theme, "DynamicThemeActiveBtnBGColor");
                        ui_button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                }
                //
                LabelSLocation_V.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                LabelIconCount_V.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                PB_Front.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                // OTHER PAGE PRELOADER
                SoftwareOtherPage_Preloader();
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
            // LANG CHANGE NOTIFICATION
        }
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // STARTUP MODE
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // LIST VIEW MODE
                listViewModeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_listview");
                fileNameToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderListViewMode", "header_list_view_mode_file_name");
                fullPathToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderListViewMode", "header_list_view_mode_full_path");
                // UPDATE CHECK
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // MAIN
                LabelBefore.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_pb_before");
                LabelAfter.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_pb_after");
                LabelSLocation.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_save_location");
                LabelIconCount.Text = software_lang.TSReadLangs("WalpaMain", "wm_icon_count_title");
                LabelColor.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_select_color");
                UpdateSelectedModeDisplay();
                //
                BtnClearList.Text = " " + software_lang.TSReadLangs("WalpaMain", "wm_btn_clear_list");
                BtnSelect.Text = " " + software_lang.TSReadLangs("WalpaMain", "wm_btn_file_select");
                BtnColorPicker.Text = " " + software_lang.TSReadLangs("WalpaMain", "wm_btn_color_select");
                BtnSaveLocation.Text = " " + software_lang.TSReadLangs("WalpaMain", "wm_btn_save_location_select");
                BtnConvert.Text = " " + software_lang.TSReadLangs("WalpaMain", "wm_btn_convert");
                //
                if (string.IsNullOrEmpty(_saveDirectory))
                {
                    LabelSLocation_V.Text = software_lang.TSReadLangs("WalpaMain", "wm_label_save_location_null");
                }
                UpdateItemCount();
                // OTHER PAGE PRELOADER
                SoftwareOtherPage_Preloader();
            }
            catch (Exception) { }
        }
        private void SoftwareOtherPage_Preloader()
        {
            // SOFTWARE ABOUT
            try
            {
                if (Application.OpenForms["walpa_about"] is WalpaAbout software_about)
                {
                    software_about.About_Preloader();
                }
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // LIST VIEW SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_listview_mode = null;
        private void Select_listview_mode_active(object target_listview_mode)
        {
            if (target_listview_mode == null)
                return;
            ToolStripMenuItem clicked_listview_mode = (ToolStripMenuItem)target_listview_mode;
            if (selected_listview_mode == clicked_listview_mode)
                return;
            Select_listview_mode_deactive();
            selected_listview_mode = clicked_listview_mode;
            selected_listview_mode.Checked = true;
        }
        private void Select_listview_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_listview in listViewModeToolStripMenuItem.DropDownItems)
            {
                disabled_listview.Checked = false;
            }
        }
        private void FileNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listview_status != 0) { listview_status = 0; Listview_mode_settings("0"); Select_listview_mode_active(sender); RefreshListViewDisplay(); }
        }
        private void FullPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listview_status != 1) { listview_status = 1; Listview_mode_settings("1"); Select_listview_mode_active(sender); RefreshListViewDisplay(); }
        }
        private void Listview_mode_settings(string get_listview_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ListViewStatus", get_listview_value);
            }
            catch (Exception) { }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing && !_isProcessing;

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    _isUpdaterLaunching = true;
                    BtnConvert.Enabled = false;
                    UpdaterLaunchResult launch;
                    try { launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName); }
                    finally { _isUpdaterLaunching = false; if (!IsDisposed && !Disposing) BtnConvert.Enabled = true; }
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled && !_isProcessing));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled && !_isProcessing;
                }
            }
            catch { }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (Application.OpenForms[formName] == null)
                {
                    T tool = new T { Name = formName };
                    try { tool.Show(); } catch { tool.Dispose(); throw; }
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // ABOUT PAGE
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<WalpaAbout>("walpa_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void WalpaMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isProcessing)
            {
                e.Cancel = true;
                _closeAfterOperation = true;
                _operationCancellation?.Cancel();
                return;
            }
            CancelPreview();
        }

        private void DisposeRuntimeResources()
        {
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
            CancelPreview();
            _operationCancellation?.Cancel();
            ListIcons?.SuspendThumbnails();
            if (PB_Before != null) LoadImageToPictureBox(PB_Before, null);
            if (PB_After != null) LoadImageToPictureBox(PB_After, null);
        }

    }
}