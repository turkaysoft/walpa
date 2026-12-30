using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Walpa.Properties;
namespace Walpa
{
    partial class WalpaMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing) DisposeRuntimeResources();
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            this.PanelStatus = new Panel();
            this.LabelSelectedMode = new TSCustomLabel();
            this.PB_Color = new PictureBox();
            this.TLP_PictureBox = new TableLayoutPanel();
            this.PB_AfterPanel = new Panel();
            this.PB_After = new WalpaPreviewPictureBox();
            this.PB_BeforePanel = new Panel();
            this.PB_Before = new WalpaPreviewPictureBox();
            this.TLP_Buttons = new TableLayoutPanel();
            this.MainToolTip = new ToolTip(this.components);
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.listViewModeToolStripMenuItem = new ToolStripMenuItem();
            this.fileNameToolStripMenuItem = new ToolStripMenuItem();
            this.fullPathToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.LabelIconCount = new TSCustomLabel();
            this.LabelIconCount_V = new TSCustomLabel();
            this.LabelSLocation = new TSCustomLabel();
            this.LabelColor = new TSCustomLabel();
            this.LabelSLocation_V = new TSCustomLabel();
            this.LabelAfter = new TSCustomLabel();
            this.LabelBefore = new TSCustomLabel();
            this.BtnSelect = new TSCustomButton();
            this.BtnColorPicker = new TSCustomButton();
            this.BtnConvert = new TSCustomButton();
            this.BtnSaveLocation = new TSCustomButton();
            this.BtnClearList = new TSCustomButton();
            this.PB_Back = new TSCustomPanel();
            this.PB_Front = new TSCustomPanel();
            this.ListIcons = new WalpaThumbnailListBox();
            this.PanelStatus.SuspendLayout();
            ((ISupportInitialize)(this.PB_Color)).BeginInit();
            this.TLP_PictureBox.SuspendLayout();
            this.PB_AfterPanel.SuspendLayout();
            ((ISupportInitialize)(this.PB_After)).BeginInit();
            this.PB_BeforePanel.SuspendLayout();
            ((ISupportInitialize)(this.PB_Before)).BeginInit();
            this.TLP_Buttons.SuspendLayout();
            this.HeaderMenu.SuspendLayout();
            this.PB_Back.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelStatus
            // 
            this.PanelStatus.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PanelStatus.BackColor = Color.White;
            this.PanelStatus.BorderStyle = BorderStyle.FixedSingle;
            this.PanelStatus.Controls.Add(this.LabelIconCount);
            this.PanelStatus.Controls.Add(this.LabelIconCount_V);
            this.PanelStatus.Controls.Add(this.LabelSelectedMode);
            this.PanelStatus.Controls.Add(this.PB_Color);
            this.PanelStatus.Controls.Add(this.LabelSLocation);
            this.PanelStatus.Controls.Add(this.LabelColor);
            this.PanelStatus.Controls.Add(this.LabelSLocation_V);
            this.PanelStatus.Location = new Point(373, 159);
            this.PanelStatus.Margin = new Padding(3, 0, 0, 10);
            this.PanelStatus.Name = "PanelStatus";
            this.PanelStatus.Padding = new Padding(10);
            this.PanelStatus.Size = new Size(626, 320);
            this.PanelStatus.TabIndex = 2;
            // 
            // PB_Color
            // 
            this.PB_Color.BorderStyle = BorderStyle.FixedSingle;
            this.LabelSelectedMode.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) | AnchorStyles.Right)));
            this.LabelSelectedMode.AutoSize = false;
            this.LabelSelectedMode.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelSelectedMode.Location = new Point(62, 206);
            this.LabelSelectedMode.Name = "LabelSelectedMode";
            this.LabelSelectedMode.Size = new Size(548, 35);
            this.LabelSelectedMode.TextAlign = ContentAlignment.MiddleLeft;
            this.LabelSelectedMode.Visible = false;
            this.PB_Color.Paint += new PaintEventHandler(this.PB_Color_Paint);
            this.PB_Color.Location = new Point(17, 206);
            this.PB_Color.Name = "PB_Color";
            this.PB_Color.Size = new Size(35, 35);
            this.PB_Color.TabIndex = 3;
            this.PB_Color.TabStop = false;
            this.PB_Color.Visible = false;
            // 
            // TLP_PictureBox
            // 
            this.TLP_PictureBox.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TLP_PictureBox.ColumnCount = 2;
            this.TLP_PictureBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLP_PictureBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLP_PictureBox.Controls.Add(this.PB_AfterPanel, 1, 0);
            this.TLP_PictureBox.Controls.Add(this.PB_BeforePanel, 0, 0);
            this.TLP_PictureBox.Location = new Point(373, 34);
            this.TLP_PictureBox.Margin = new Padding(0, 0, 0, 10);
            this.TLP_PictureBox.Name = "TLP_PictureBox";
            this.TLP_PictureBox.RowCount = 1;
            this.TLP_PictureBox.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.TLP_PictureBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
            this.TLP_PictureBox.Size = new Size(626, 115);
            this.TLP_PictureBox.TabIndex = 1;
            // 
            // PB_AfterPanel
            // 
            this.PB_AfterPanel.Controls.Add(this.PB_After);
            this.PB_AfterPanel.Controls.Add(this.LabelAfter);
            this.PB_AfterPanel.Dock = DockStyle.Fill;
            this.PB_AfterPanel.Location = new Point(120, 0);
            this.PB_AfterPanel.Margin = new Padding(5, 0, 0, 0);
            this.PB_AfterPanel.Name = "PB_AfterPanel";
            this.PB_AfterPanel.Size = new Size(111, 115);
            this.PB_AfterPanel.TabIndex = 1;
            // 
            // PB_After
            // 
            this.PB_After.BackColor = Color.White;
            this.PB_After.BorderStyle = BorderStyle.FixedSingle;
            this.PB_After.Dock = DockStyle.Bottom;
            this.PB_After.Location = new Point(0, 29);
            this.PB_After.Margin = new Padding(0);
            this.PB_After.Name = "PB_After";
            this.PB_After.Padding = new Padding(10);
            this.PB_After.Size = new Size(111, 86);
            this.PB_After.SizeMode = PictureBoxSizeMode.Zoom;
            this.PB_After.TabIndex = 1;
            this.PB_After.TabStop = false;
            // 
            // PB_BeforePanel
            // 
            this.PB_BeforePanel.Controls.Add(this.PB_Before);
            this.PB_BeforePanel.Controls.Add(this.LabelBefore);
            this.PB_BeforePanel.Dock = DockStyle.Fill;
            this.PB_BeforePanel.Location = new Point(0, 0);
            this.PB_BeforePanel.Margin = new Padding(0, 0, 5, 0);
            this.PB_BeforePanel.Name = "PB_BeforePanel";
            this.PB_BeforePanel.Size = new Size(110, 115);
            this.PB_BeforePanel.TabIndex = 0;
            // 
            // PB_Before
            // 
            this.PB_Before.BackColor = Color.White;
            this.PB_Before.BorderStyle = BorderStyle.FixedSingle;
            this.PB_Before.Dock = DockStyle.Bottom;
            this.PB_Before.Location = new Point(0, 29);
            this.PB_Before.Margin = new Padding(0);
            this.PB_Before.Name = "PB_Before";
            this.PB_Before.Padding = new Padding(10);
            this.PB_Before.Size = new Size(110, 86);
            this.PB_Before.TabIndex = 0;
            this.PB_Before.TabStop = false;
            // 
            // TLP_Buttons
            // 
            this.TLP_Buttons.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TLP_Buttons.ColumnCount = 2;
            this.TLP_Buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLP_Buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLP_Buttons.Controls.Add(this.BtnSelect, 0, 0);
            this.TLP_Buttons.Controls.Add(this.BtnColorPicker, 1, 0);
            this.TLP_Buttons.Controls.Add(this.BtnConvert, 1, 1);
            this.TLP_Buttons.Controls.Add(this.BtnSaveLocation, 0, 1);
            this.TLP_Buttons.Location = new Point(373, 517);
            this.TLP_Buttons.Margin = new Padding(0);
            this.TLP_Buttons.Name = "TLP_Buttons";
            this.TLP_Buttons.RowCount = 2;
            this.TLP_Buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.TLP_Buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.TLP_Buttons.Size = new Size(626, 74);
            this.TLP_Buttons.TabIndex = 4;
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.listViewModeToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(178, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(178, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(178, 22);
            this.startupToolStripMenuItem.Text = "Startup Status";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // listViewModeToolStripMenuItem
            // 
            this.listViewModeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.fileNameToolStripMenuItem,
            this.fullPathToolStripMenuItem});
            this.listViewModeToolStripMenuItem.Name = "listViewModeToolStripMenuItem";
            this.listViewModeToolStripMenuItem.Size = new Size(178, 22);
            this.listViewModeToolStripMenuItem.Text = "List View Mode";
            // 
            // fileNameToolStripMenuItem
            // 
            this.fileNameToolStripMenuItem.Name = "fileNameToolStripMenuItem";
            this.fileNameToolStripMenuItem.ShortcutKeys = Keys.F6;
            this.fileNameToolStripMenuItem.Size = new Size(146, 22);
            this.fileNameToolStripMenuItem.Text = "File Name";
            this.fileNameToolStripMenuItem.Click += new EventHandler(this.FileNameToolStripMenuItem_Click);
            // 
            // fullPathToolStripMenuItem
            // 
            this.fullPathToolStripMenuItem.Name = "fullPathToolStripMenuItem";
            this.fullPathToolStripMenuItem.ShortcutKeys = Keys.F7;
            this.fullPathToolStripMenuItem.Size = new Size(146, 22);
            this.fullPathToolStripMenuItem.Text = "Full Path";
            this.fullPathToolStripMenuItem.Click += new EventHandler(this.FullPathToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(178, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check Updates";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // LabelIconCount
            // 
            this.LabelIconCount.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelIconCount.BackColor = Color.Transparent;
            this.LabelIconCount.BorderRadius = 5;
            this.LabelIconCount.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelIconCount.ForeColor = Color.Black;
            this.LabelIconCount.Location = new Point(13, 86);
            this.LabelIconCount.Margin = new Padding(3, 3, 3, 5);
            this.LabelIconCount.Name = "LabelIconCount";
            this.LabelIconCount.Size = new Size(598, 27);
            this.LabelIconCount.TabIndex = 2;
            this.LabelIconCount.Text = "Simge Sayısı:";
            this.LabelIconCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelIconCount_V
            // 
            this.LabelIconCount_V.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelIconCount_V.BackColor = Color.Transparent;
            this.LabelIconCount_V.BorderRadius = 5;
            this.LabelIconCount_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelIconCount_V.ForeColor = Color.Black;
            this.LabelIconCount_V.Location = new Point(13, 121);
            this.LabelIconCount_V.Margin = new Padding(3, 3, 3, 5);
            this.LabelIconCount_V.Name = "LabelIconCount_V";
            this.LabelIconCount_V.Size = new Size(598, 42);
            this.LabelIconCount_V.TabIndex = 3;
            this.LabelIconCount_V.Text = "Henüz içe aktarılmadı.";
            // 
            // LabelSLocation
            // 
            this.LabelSLocation.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelSLocation.BackColor = Color.Transparent;
            this.LabelSLocation.BorderRadius = 5;
            this.LabelSLocation.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelSLocation.ForeColor = Color.Black;
            this.LabelSLocation.Location = new Point(13, 13);
            this.LabelSLocation.Margin = new Padding(3, 3, 3, 5);
            this.LabelSLocation.Name = "LabelSLocation";
            this.LabelSLocation.Size = new Size(598, 27);
            this.LabelSLocation.TabIndex = 0;
            this.LabelSLocation.Text = "Kaydedilecek Konum:";
            this.LabelSLocation.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelColor
            // 
            this.LabelColor.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelColor.BackColor = Color.Transparent;
            this.LabelColor.BorderRadius = 5;
            this.LabelColor.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelColor.ForeColor = Color.Black;
            this.LabelColor.Location = new Point(13, 171);
            this.LabelColor.Margin = new Padding(3, 3, 3, 5);
            this.LabelColor.Name = "LabelColor";
            this.LabelColor.Size = new Size(598, 27);
            this.LabelColor.TabIndex = 4;
            this.LabelColor.Text = "Seçilen Renk:";
            this.LabelColor.TextAlign = ContentAlignment.MiddleLeft;
            this.LabelColor.Visible = false;
            // 
            // LabelSLocation_V
            // 
            this.LabelSLocation_V.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelSLocation_V.BackColor = Color.Transparent;
            this.LabelSLocation_V.BorderRadius = 5;
            this.LabelSLocation_V.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelSLocation_V.ForeColor = Color.Black;
            this.LabelSLocation_V.Location = new Point(13, 48);
            this.LabelSLocation_V.Margin = new Padding(3, 3, 3, 5);
            this.LabelSLocation_V.Name = "LabelSLocation_V";
            this.LabelSLocation_V.Size = new Size(598, 30);
            this.LabelSLocation_V.TabIndex = 1;
            this.LabelSLocation_V.Text = "Henüz seçilmedi";
            // 
            // LabelAfter
            // 
            this.LabelAfter.AutoSize = true;
            this.LabelAfter.BackColor = Color.Transparent;
            this.LabelAfter.BorderRadius = 5;
            this.LabelAfter.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelAfter.ForeColor = Color.Black;
            this.LabelAfter.Location = new Point(0, 0);
            this.LabelAfter.Margin = new Padding(0, 0, 0, 10);
            this.LabelAfter.Name = "LabelAfter";
            this.LabelAfter.Size = new Size(153, 19);
            this.LabelAfter.TabIndex = 0;
            this.LabelAfter.Text = "Dönüştürülecek Simge:";
            this.LabelAfter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelBefore
            // 
            this.LabelBefore.AutoSize = true;
            this.LabelBefore.BackColor = Color.Transparent;
            this.LabelBefore.BorderRadius = 5;
            this.LabelBefore.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelBefore.ForeColor = Color.Black;
            this.LabelBefore.Location = new Point(0, 0);
            this.LabelBefore.Margin = new Padding(0, 0, 0, 10);
            this.LabelBefore.Name = "LabelBefore";
            this.LabelBefore.Size = new Size(102, 19);
            this.LabelBefore.TabIndex = 0;
            this.LabelBefore.Text = "Orijinal Simge:";
            this.LabelBefore.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BtnSelect
            // 
            this.BtnSelect.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSelect.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSelect.BorderColor = Color.DodgerBlue;
            this.BtnSelect.BorderRadius = 5;
            this.BtnSelect.BorderSize = 0;
            this.BtnSelect.Cursor = Cursors.Hand;
            this.BtnSelect.Dock = DockStyle.Fill;
            this.BtnSelect.FlatAppearance.BorderSize = 0;
            this.BtnSelect.FlatStyle = FlatStyle.Flat;
            this.BtnSelect.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnSelect.ForeColor = Color.White;
            this.BtnSelect.Location = new Point(0, 0);
            this.BtnSelect.Margin = new Padding(0, 0, 2, 2);
            this.BtnSelect.Name = "BtnSelect";
            this.BtnSelect.Size = new Size(113, 35);
            this.BtnSelect.TabIndex = 0;
            this.BtnSelect.Text = "Dosya Seç";
            this.BtnSelect.TextColor = Color.White;
            this.BtnSelect.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSelect.UseVisualStyleBackColor = false;
            this.BtnSelect.Click += new EventHandler(this.BtnSelect_Click);
            // 
            // BtnColorPicker
            // 
            this.BtnColorPicker.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnColorPicker.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnColorPicker.BorderColor = Color.DodgerBlue;
            this.BtnColorPicker.BorderRadius = 5;
            this.BtnColorPicker.BorderSize = 0;
            this.BtnColorPicker.Cursor = Cursors.Hand;
            this.BtnColorPicker.Dock = DockStyle.Fill;
            this.BtnColorPicker.FlatAppearance.BorderSize = 0;
            this.BtnColorPicker.FlatStyle = FlatStyle.Flat;
            this.BtnColorPicker.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnColorPicker.ForeColor = Color.White;
            this.BtnColorPicker.Location = new Point(117, 0);
            this.BtnColorPicker.Margin = new Padding(2, 0, 0, 2);
            this.BtnColorPicker.Name = "BtnColorPicker";
            this.BtnColorPicker.Size = new Size(114, 35);
            this.BtnColorPicker.TabIndex = 1;
            this.BtnColorPicker.Text = "Renk Seç";
            this.BtnColorPicker.TextColor = Color.White;
            this.BtnColorPicker.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnColorPicker.UseVisualStyleBackColor = false;
            this.BtnColorPicker.Click += new EventHandler(this.BtnColorPicker_Click);
            // 
            // BtnConvert
            // 
            this.BtnConvert.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnConvert.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnConvert.BorderColor = Color.DodgerBlue;
            this.BtnConvert.BorderRadius = 5;
            this.BtnConvert.BorderSize = 0;
            this.BtnConvert.Cursor = Cursors.Hand;
            this.BtnConvert.Dock = DockStyle.Fill;
            this.BtnConvert.FlatAppearance.BorderSize = 0;
            this.BtnConvert.FlatStyle = FlatStyle.Flat;
            this.BtnConvert.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnConvert.ForeColor = Color.White;
            this.BtnConvert.Location = new Point(117, 39);
            this.BtnConvert.Margin = new Padding(2, 2, 0, 0);
            this.BtnConvert.Name = "BtnConvert";
            this.BtnConvert.Size = new Size(114, 35);
            this.BtnConvert.TabIndex = 3;
            this.BtnConvert.Text = "Dönüştür";
            this.BtnConvert.TextColor = Color.White;
            this.BtnConvert.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnConvert.UseVisualStyleBackColor = false;
            this.BtnConvert.Click += new EventHandler(this.BtnConvert_Click);
            // 
            // BtnSaveLocation
            // 
            this.BtnSaveLocation.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSaveLocation.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSaveLocation.BorderColor = Color.DodgerBlue;
            this.BtnSaveLocation.BorderRadius = 5;
            this.BtnSaveLocation.BorderSize = 0;
            this.BtnSaveLocation.Cursor = Cursors.Hand;
            this.BtnSaveLocation.Dock = DockStyle.Fill;
            this.BtnSaveLocation.FlatAppearance.BorderSize = 0;
            this.BtnSaveLocation.FlatStyle = FlatStyle.Flat;
            this.BtnSaveLocation.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnSaveLocation.ForeColor = Color.White;
            this.BtnSaveLocation.Location = new Point(0, 39);
            this.BtnSaveLocation.Margin = new Padding(0, 2, 2, 0);
            this.BtnSaveLocation.Name = "BtnSaveLocation";
            this.BtnSaveLocation.Size = new Size(113, 35);
            this.BtnSaveLocation.TabIndex = 2;
            this.BtnSaveLocation.Text = "Kaydedilecek Konum";
            this.BtnSaveLocation.TextColor = Color.White;
            this.BtnSaveLocation.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSaveLocation.UseVisualStyleBackColor = false;
            this.BtnSaveLocation.Click += new EventHandler(this.BtnSaveLocation_Click);
            // 
            // BtnClearList
            // 
            this.BtnClearList.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BtnClearList.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnClearList.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnClearList.BorderColor = Color.DodgerBlue;
            this.BtnClearList.BorderRadius = 5;
            this.BtnClearList.BorderSize = 0;
            this.BtnClearList.Cursor = Cursors.Hand;
            this.BtnClearList.FlatAppearance.BorderSize = 0;
            this.BtnClearList.FlatStyle = FlatStyle.Flat;
            this.BtnClearList.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnClearList.ForeColor = Color.White;
            this.BtnClearList.Location = new Point(10, 556);
            this.BtnClearList.Margin = new Padding(0, 0, 2, 2);
            this.BtnClearList.Name = "BtnClearList";
            this.BtnClearList.Size = new Size(350, 35);
            this.BtnClearList.TabIndex = 5;
            this.BtnClearList.Text = "Listeyi Temizle";
            this.BtnClearList.TextColor = Color.White;
            this.BtnClearList.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnClearList.UseVisualStyleBackColor = false;
            this.BtnClearList.Click += new EventHandler(this.BtnClearList_Click);
            // 
            // PB_Back
            // 
            this.PB_Back.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PB_Back.BackColor = Color.White;
            this.PB_Back.BorderColor = Color.DodgerBlue;
            this.PB_Back.BorderRadius = 3;
            this.PB_Back.BorderSize = 0;
            this.PB_Back.Controls.Add(this.PB_Front);
            this.PB_Back.Location = new Point(373, 492);
            this.PB_Back.Margin = new Padding(3, 0, 3, 10);
            this.PB_Back.Name = "PB_Back";
            this.PB_Back.Size = new Size(626, 15);
            this.PB_Back.TabIndex = 3;
            this.PB_Back.Visible = false;
            // 
            // PB_Front
            // 
            this.PB_Front.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.PB_Front.BorderColor = Color.DodgerBlue;
            this.PB_Front.BorderRadius = 0;
            this.PB_Front.BorderSize = 0;
            this.PB_Front.Dock = DockStyle.Left;
            this.PB_Front.Location = new Point(0, 0);
            this.PB_Front.Name = "PB_Front";
            this.PB_Front.Size = new Size(20, 15);
            this.PB_Front.TabIndex = 0;
            // 
            // ListIcons
            // 
            this.ListIcons.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left)));
            this.ListIcons.BorderStyle = BorderStyle.FixedSingle;
            this.ListIcons.Cursor = Cursors.Hand;
            this.ListIcons.DrawMode = DrawMode.OwnerDrawFixed;
            this.ListIcons.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.ListIcons.FormattingEnabled = true;
            this.ListIcons.HorizontalExtent = 10;
            this.ListIcons.HorizontalScrollbar = true;
            this.ListIcons.IntegralHeight = false;
            this.ListIcons.ItemHeight = 32;
            this.ListIcons.Location = new Point(10, 34);
            this.ListIcons.Margin = new Padding(3, 3, 10, 10);
            this.ListIcons.Name = "ListIcons";
            this.ListIcons.SelectedBackColor = Color.DodgerBlue;
            this.ListIcons.SelectedForeColor = Color.White;
            this.ListIcons.Size = new Size(350, 512);
            this.ListIcons.TabIndex = 0;
            this.ListIcons.SelectedIndexChanged += new EventHandler(this.ListIcons_SelectedIndexChanged);
            // 
            // WalpaMain
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.PanelStatus);
            this.Controls.Add(this.TLP_PictureBox);
            this.Controls.Add(this.TLP_Buttons);
            this.Controls.Add(this.BtnClearList);
            this.Controls.Add(this.PB_Back);
            this.Controls.Add(this.HeaderMenu);
            this.Controls.Add(this.ListIcons);
            this.DoubleBuffered = true;
            this.Icon = Resources.WalpaLogo;
            this.KeyPreview = true;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "WalpaMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Walpa";
            this.FormClosing += new FormClosingEventHandler(this.WalpaMain_FormClosing);
            this.Load += new EventHandler(this.WalpaMain_Load);
            this.DragDrop += new DragEventHandler(this.WalpaMain_DragDrop);
            this.DragEnter += new DragEventHandler(this.WalpaMain_DragEnter);
            this.KeyDown += new KeyEventHandler(this.WalpaMain_KeyDown);
            this.PanelStatus.ResumeLayout(false);
            ((ISupportInitialize)(this.PB_Color)).EndInit();
            this.TLP_PictureBox.ResumeLayout(false);
            this.PB_AfterPanel.ResumeLayout(false);
            this.PB_AfterPanel.PerformLayout();
            ((ISupportInitialize)(this.PB_After)).EndInit();
            this.PB_BeforePanel.ResumeLayout(false);
            this.PB_BeforePanel.PerformLayout();
            ((ISupportInitialize)(this.PB_Before)).EndInit();
            this.TLP_Buttons.ResumeLayout(false);
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.PB_Back.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ToolTip MainToolTip;
        private WalpaPreviewPictureBox PB_After;
        private WalpaPreviewPictureBox PB_Before;
        private TSCustomButton BtnConvert;
        private TSCustomButton BtnSelect;
        private WalpaThumbnailListBox ListIcons;
        private TSCustomPanel PB_Back;
        private TSCustomPanel PB_Front;
        private TSCustomButton BtnSaveLocation;
        private TSCustomLabel LabelSLocation;
        private TSCustomLabel LabelSLocation_V;
        private TSCustomButton BtnColorPicker;
        private TableLayoutPanel TLP_Buttons;
        private TableLayoutPanel TLP_PictureBox;
        private TSCustomButton BtnClearList;
        private TSCustomLabel LabelColor;
        private TSCustomLabel LabelSelectedMode;
        private PictureBox PB_Color;
        private Panel PanelStatus;
        private TSCustomLabel LabelAfter;
        private TSCustomLabel LabelBefore;
        private Panel PB_AfterPanel;
        private Panel PB_BeforePanel;
        private TSCustomLabel LabelIconCount;
        private TSCustomLabel LabelIconCount_V;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem listViewModeToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolStripMenuItem donateToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem fileNameToolStripMenuItem;
        private ToolStripMenuItem fullPathToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
    }
}

