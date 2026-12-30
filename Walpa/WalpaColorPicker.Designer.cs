using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Walpa.Properties;
namespace Walpa
{
    partial class WalpaColorPicker
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing) { DisposeGradient(); DisposeModePreview(); }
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
            this.PanelMode = new TSCustomPanel();
            this.LabelMode = new TSCustomLabel();
            this.CmbMode = new TSCustomComboBox();
            this.LabelStop = new TSCustomLabel();
            this.CmbStop = new TSCustomComboBox();
            this.SwatchFrame1 = new TSCustomPanel();
            this.BtnStop1 = new TSCustomButton();
            this.SwatchFrame2 = new TSCustomPanel();
            this.BtnStop2 = new TSCustomButton();
            this.SwatchFrame3 = new TSCustomPanel();
            this.BtnStop3 = new TSCustomButton();
            this.ChkMidpoint = new TSCustomCheckBox();
            this.LabelAngle = new TSCustomLabel();
            this.TrackAngle = new TSCustomTrackBar();
            this.LabelAngleValue = new TSCustomLabel();
            this.LabelCenter = new TSCustomLabel();
            this.LabelCenterX = new TSCustomLabel();
            this.TrackCenterX = new TSCustomTrackBar();
            this.LabelCenterXValue = new TSCustomLabel();
            this.LabelCenterY = new TSCustomLabel();
            this.TrackCenterY = new TSCustomTrackBar();
            this.LabelCenterYValue = new TSCustomLabel();
            this.LabelModePreview = new TSCustomLabel();
            this.PanelModePreview = new TSCustomPanel();
            this.PB_ModePreview = new PictureBox();
            this.LabelModeHint = new TSCustomLabel();
            this.pnlGradient = new Panel();
            this.txtHex = new TextBox();
            this.PB_Preview = new PictureBox();
            this.txtR = new TextBox();
            this.txtG = new TextBox();
            this.txtB = new TextBox();
            this.pictureBox2 = new PictureBox();
            this.pictureBox3 = new PictureBox();
            this.pictureBox4 = new PictureBox();
            this.pictureBox5 = new PictureBox();
            this.pictureBox6 = new PictureBox();
            this.pictureBox7 = new PictureBox();
            this.pictureBox8 = new PictureBox();
            this.pictureBox9 = new PictureBox();
            this.pictureBox10 = new PictureBox();
            this.pictureBox11 = new PictureBox();
            this.pictureBox12 = new PictureBox();
            this.pictureBox13 = new PictureBox();
            this.pictureBox14 = new PictureBox();
            this.pictureBox15 = new PictureBox();
            this.pictureBox16 = new PictureBox();
            this.pictureBox17 = new PictureBox();
            this.pictureBox18 = new PictureBox();
            this.pictureBox19 = new PictureBox();
            this.pictureBox20 = new PictureBox();
            this.pictureBox21 = new PictureBox();
            this.pictureBox22 = new PictureBox();
            this.pictureBox23 = new PictureBox();
            this.pictureBox24 = new PictureBox();
            this.pictureBox25 = new PictureBox();
            this.pictureBox26 = new PictureBox();
            this.pictureBox27 = new PictureBox();
            this.pictureBox28 = new PictureBox();
            this.pictureBox29 = new PictureBox();
            this.pictureBox30 = new PictureBox();
            this.pictureBox31 = new PictureBox();
            this.pictureBox32 = new PictureBox();
            this.pictureBox33 = new PictureBox();
            this.pictureBox34 = new PictureBox();
            this.pictureBox35 = new PictureBox();
            this.pictureBox36 = new PictureBox();
            this.pictureBox37 = new PictureBox();
            this.pictureBox38 = new PictureBox();
            this.pictureBox39 = new PictureBox();
            this.pictureBox40 = new PictureBox();
            this.pictureBox41 = new PictureBox();
            this.pictureBox42 = new PictureBox();
            this.pictureBox43 = new PictureBox();
            this.pictureBox44 = new PictureBox();
            this.pictureBox45 = new PictureBox();
            this.pictureBox46 = new PictureBox();
            this.pictureBox47 = new PictureBox();
            this.pictureBox48 = new PictureBox();
            this.pictureBox49 = new PictureBox();
            this.BtnSave = new TSCustomButton();
            this.LabelManual = new TSCustomLabel();
            this.LabelPreview = new TSCustomLabel();
            this.tsCustomLabel5 = new TSCustomLabel();
            this.tsCustomLabel4 = new TSCustomLabel();
            this.tsCustomLabel3 = new TSCustomLabel();
            this.tsCustomLabel2 = new TSCustomLabel();
            this.LabelColorPicker = new TSCustomLabel();
            this.LabelPreMade = new TSCustomLabel();
            ((ISupportInitialize)(this.PB_ModePreview)).BeginInit();
            this.PanelMode.SuspendLayout();
            this.PanelModePreview.SuspendLayout();
            this.SwatchFrame1.SuspendLayout();
            this.SwatchFrame2.SuspendLayout();
            this.SwatchFrame3.SuspendLayout();
            ((ISupportInitialize)(this.PB_Preview)).BeginInit();
            ((ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((ISupportInitialize)(this.pictureBox11)).BeginInit();
            ((ISupportInitialize)(this.pictureBox12)).BeginInit();
            ((ISupportInitialize)(this.pictureBox13)).BeginInit();
            ((ISupportInitialize)(this.pictureBox14)).BeginInit();
            ((ISupportInitialize)(this.pictureBox15)).BeginInit();
            ((ISupportInitialize)(this.pictureBox16)).BeginInit();
            ((ISupportInitialize)(this.pictureBox17)).BeginInit();
            ((ISupportInitialize)(this.pictureBox18)).BeginInit();
            ((ISupportInitialize)(this.pictureBox19)).BeginInit();
            ((ISupportInitialize)(this.pictureBox20)).BeginInit();
            ((ISupportInitialize)(this.pictureBox21)).BeginInit();
            ((ISupportInitialize)(this.pictureBox22)).BeginInit();
            ((ISupportInitialize)(this.pictureBox23)).BeginInit();
            ((ISupportInitialize)(this.pictureBox24)).BeginInit();
            ((ISupportInitialize)(this.pictureBox25)).BeginInit();
            ((ISupportInitialize)(this.pictureBox26)).BeginInit();
            ((ISupportInitialize)(this.pictureBox27)).BeginInit();
            ((ISupportInitialize)(this.pictureBox28)).BeginInit();
            ((ISupportInitialize)(this.pictureBox29)).BeginInit();
            ((ISupportInitialize)(this.pictureBox30)).BeginInit();
            ((ISupportInitialize)(this.pictureBox31)).BeginInit();
            ((ISupportInitialize)(this.pictureBox32)).BeginInit();
            ((ISupportInitialize)(this.pictureBox33)).BeginInit();
            ((ISupportInitialize)(this.pictureBox34)).BeginInit();
            ((ISupportInitialize)(this.pictureBox35)).BeginInit();
            ((ISupportInitialize)(this.pictureBox36)).BeginInit();
            ((ISupportInitialize)(this.pictureBox37)).BeginInit();
            ((ISupportInitialize)(this.pictureBox38)).BeginInit();
            ((ISupportInitialize)(this.pictureBox39)).BeginInit();
            ((ISupportInitialize)(this.pictureBox40)).BeginInit();
            ((ISupportInitialize)(this.pictureBox41)).BeginInit();
            ((ISupportInitialize)(this.pictureBox42)).BeginInit();
            ((ISupportInitialize)(this.pictureBox43)).BeginInit();
            ((ISupportInitialize)(this.pictureBox44)).BeginInit();
            ((ISupportInitialize)(this.pictureBox45)).BeginInit();
            ((ISupportInitialize)(this.pictureBox46)).BeginInit();
            ((ISupportInitialize)(this.pictureBox47)).BeginInit();
            ((ISupportInitialize)(this.pictureBox48)).BeginInit();
            ((ISupportInitialize)(this.pictureBox49)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlGradient
            // 
            this.pnlGradient.BorderStyle = BorderStyle.FixedSingle;
            this.pnlGradient.Cursor = Cursors.Cross;
            this.pnlGradient.Location = new Point(353, 40);
            this.pnlGradient.Margin = new Padding(15, 3, 3, 3);
            this.pnlGradient.Name = "pnlGradient";
            this.pnlGradient.Size = new Size(268, 240);
            this.pnlGradient.TabIndex = 2;
            this.pnlGradient.Paint += new PaintEventHandler(this.PnlGradient_Paint);
            this.pnlGradient.MouseDown += new MouseEventHandler(this.PnlGradient_SelectColor);
            this.pnlGradient.MouseMove += new MouseEventHandler(this.PnlGradient_SelectColor);
            // 
            // txtHex
            // 
            this.txtHex.BorderStyle = BorderStyle.FixedSingle;
            this.txtHex.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtHex.Location = new Point(54, 330);
            this.txtHex.Name = "txtHex";
            this.txtHex.Size = new Size(76, 25);
            this.txtHex.TabIndex = 5;
            this.txtHex.TextChanged += new EventHandler(this.TxtHex_TextChanged);
            // 
            // PB_Preview
            // 
            this.PB_Preview.BorderStyle = BorderStyle.FixedSingle;
            this.PB_Preview.Location = new Point(353, 330);
            this.PB_Preview.Name = "PB_Preview";
            this.PB_Preview.Size = new Size(56, 56);
            this.PB_Preview.TabIndex = 2;
            this.PB_Preview.TabStop = false;
            // 
            // txtR
            // 
            this.txtR.BorderStyle = BorderStyle.FixedSingle;
            this.txtR.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtR.Location = new Point(54, 361);
            this.txtR.Name = "txtR";
            this.txtR.Size = new Size(76, 25);
            this.txtR.TabIndex = 7;
            this.txtR.TextChanged += new EventHandler(this.RGB_TextChanged);
            this.txtR.KeyPress += new KeyPressEventHandler(this.RGB_KeyPress);
            // 
            // txtG
            // 
            this.txtG.BorderStyle = BorderStyle.FixedSingle;
            this.txtG.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtG.Location = new Point(54, 392);
            this.txtG.Name = "txtG";
            this.txtG.Size = new Size(76, 25);
            this.txtG.TabIndex = 9;
            this.txtG.TextChanged += new EventHandler(this.RGB_TextChanged);
            this.txtG.KeyPress += new KeyPressEventHandler(this.RGB_KeyPress);
            // 
            // txtB
            // 
            this.txtB.BorderStyle = BorderStyle.FixedSingle;
            this.txtB.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtB.Location = new Point(54, 423);
            this.txtB.Name = "txtB";
            this.txtB.Size = new Size(76, 25);
            this.txtB.TabIndex = 11;
            this.txtB.TextChanged += new EventHandler(this.RGB_TextChanged);
            this.txtB.KeyPress += new KeyPressEventHandler(this.RGB_KeyPress);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox2.Cursor = Cursors.Hand;
            this.pictureBox2.Location = new Point(13, 40);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new Size(35, 35);
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox3.Cursor = Cursors.Hand;
            this.pictureBox3.Location = new Point(54, 40);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new Size(35, 35);
            this.pictureBox3.TabIndex = 7;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox4.Cursor = Cursors.Hand;
            this.pictureBox4.Location = new Point(95, 40);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new Size(35, 35);
            this.pictureBox4.TabIndex = 8;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.pictureBox5.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox5.Cursor = Cursors.Hand;
            this.pictureBox5.Location = new Point(136, 40);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new Size(35, 35);
            this.pictureBox5.TabIndex = 9;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pictureBox6.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox6.Cursor = Cursors.Hand;
            this.pictureBox6.Location = new Point(177, 40);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new Size(35, 35);
            this.pictureBox6.TabIndex = 10;
            this.pictureBox6.TabStop = false;
            this.pictureBox6.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pictureBox7.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox7.Cursor = Cursors.Hand;
            this.pictureBox7.Location = new Point(218, 40);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new Size(35, 35);
            this.pictureBox7.TabIndex = 11;
            this.pictureBox7.TabStop = false;
            this.pictureBox7.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.pictureBox8.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox8.Cursor = Cursors.Hand;
            this.pictureBox8.Location = new Point(259, 40);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new Size(35, 35);
            this.pictureBox8.TabIndex = 12;
            this.pictureBox8.TabStop = false;
            this.pictureBox8.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox9
            // 
            this.pictureBox9.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pictureBox9.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox9.Cursor = Cursors.Hand;
            this.pictureBox9.Location = new Point(300, 40);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new Size(35, 35);
            this.pictureBox9.TabIndex = 13;
            this.pictureBox9.TabStop = false;
            this.pictureBox9.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox10
            // 
            this.pictureBox10.BackColor = Color.Magenta;
            this.pictureBox10.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox10.Cursor = Cursors.Hand;
            this.pictureBox10.Location = new Point(300, 81);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new Size(35, 35);
            this.pictureBox10.TabIndex = 21;
            this.pictureBox10.TabStop = false;
            this.pictureBox10.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox11
            // 
            this.pictureBox11.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.pictureBox11.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox11.Cursor = Cursors.Hand;
            this.pictureBox11.Location = new Point(259, 81);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new Size(35, 35);
            this.pictureBox11.TabIndex = 20;
            this.pictureBox11.TabStop = false;
            this.pictureBox11.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox12
            // 
            this.pictureBox12.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.pictureBox12.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox12.Cursor = Cursors.Hand;
            this.pictureBox12.Location = new Point(218, 81);
            this.pictureBox12.Name = "pictureBox12";
            this.pictureBox12.Size = new Size(35, 35);
            this.pictureBox12.TabIndex = 19;
            this.pictureBox12.TabStop = false;
            this.pictureBox12.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox13
            // 
            this.pictureBox13.BackColor = Color.Cyan;
            this.pictureBox13.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox13.Cursor = Cursors.Hand;
            this.pictureBox13.Location = new Point(177, 81);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Size = new Size(35, 35);
            this.pictureBox13.TabIndex = 18;
            this.pictureBox13.TabStop = false;
            this.pictureBox13.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox14
            // 
            this.pictureBox14.BackColor = Color.Lime;
            this.pictureBox14.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox14.Cursor = Cursors.Hand;
            this.pictureBox14.Location = new Point(136, 81);
            this.pictureBox14.Name = "pictureBox14";
            this.pictureBox14.Size = new Size(35, 35);
            this.pictureBox14.TabIndex = 17;
            this.pictureBox14.TabStop = false;
            this.pictureBox14.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox15
            // 
            this.pictureBox15.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.pictureBox15.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox15.Cursor = Cursors.Hand;
            this.pictureBox15.Location = new Point(95, 81);
            this.pictureBox15.Name = "pictureBox15";
            this.pictureBox15.Size = new Size(35, 35);
            this.pictureBox15.TabIndex = 16;
            this.pictureBox15.TabStop = false;
            this.pictureBox15.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox16
            // 
            this.pictureBox16.BackColor = Color.Yellow;
            this.pictureBox16.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox16.Cursor = Cursors.Hand;
            this.pictureBox16.Location = new Point(54, 81);
            this.pictureBox16.Name = "pictureBox16";
            this.pictureBox16.Size = new Size(35, 35);
            this.pictureBox16.TabIndex = 15;
            this.pictureBox16.TabStop = false;
            this.pictureBox16.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox17
            // 
            this.pictureBox17.BackColor = Color.Red;
            this.pictureBox17.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox17.Cursor = Cursors.Hand;
            this.pictureBox17.Location = new Point(13, 81);
            this.pictureBox17.Name = "pictureBox17";
            this.pictureBox17.Size = new Size(35, 35);
            this.pictureBox17.TabIndex = 14;
            this.pictureBox17.TabStop = false;
            this.pictureBox17.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox18
            // 
            this.pictureBox18.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(128)))));
            this.pictureBox18.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox18.Cursor = Cursors.Hand;
            this.pictureBox18.Location = new Point(300, 122);
            this.pictureBox18.Name = "pictureBox18";
            this.pictureBox18.Size = new Size(35, 35);
            this.pictureBox18.TabIndex = 29;
            this.pictureBox18.TabStop = false;
            this.pictureBox18.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox19
            // 
            this.pictureBox19.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pictureBox19.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox19.Cursor = Cursors.Hand;
            this.pictureBox19.Location = new Point(259, 122);
            this.pictureBox19.Name = "pictureBox19";
            this.pictureBox19.Size = new Size(35, 35);
            this.pictureBox19.TabIndex = 28;
            this.pictureBox19.TabStop = false;
            this.pictureBox19.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox20
            // 
            this.pictureBox20.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pictureBox20.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox20.Cursor = Cursors.Hand;
            this.pictureBox20.Location = new Point(218, 122);
            this.pictureBox20.Name = "pictureBox20";
            this.pictureBox20.Size = new Size(35, 35);
            this.pictureBox20.TabIndex = 27;
            this.pictureBox20.TabStop = false;
            this.pictureBox20.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox21
            // 
            this.pictureBox21.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(128)))));
            this.pictureBox21.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox21.Cursor = Cursors.Hand;
            this.pictureBox21.Location = new Point(177, 122);
            this.pictureBox21.Name = "pictureBox21";
            this.pictureBox21.Size = new Size(35, 35);
            this.pictureBox21.TabIndex = 26;
            this.pictureBox21.TabStop = false;
            this.pictureBox21.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox22
            // 
            this.pictureBox22.BackColor = Color.Teal;
            this.pictureBox22.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox22.Cursor = Cursors.Hand;
            this.pictureBox22.Location = new Point(136, 122);
            this.pictureBox22.Name = "pictureBox22";
            this.pictureBox22.Size = new Size(35, 35);
            this.pictureBox22.TabIndex = 25;
            this.pictureBox22.TabStop = false;
            this.pictureBox22.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox23
            // 
            this.pictureBox23.BackColor = Color.Lime;
            this.pictureBox23.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox23.Cursor = Cursors.Hand;
            this.pictureBox23.Location = new Point(95, 122);
            this.pictureBox23.Name = "pictureBox23";
            this.pictureBox23.Size = new Size(35, 35);
            this.pictureBox23.TabIndex = 24;
            this.pictureBox23.TabStop = false;
            this.pictureBox23.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox24
            // 
            this.pictureBox24.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(64)))));
            this.pictureBox24.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox24.Cursor = Cursors.Hand;
            this.pictureBox24.Location = new Point(54, 122);
            this.pictureBox24.Name = "pictureBox24";
            this.pictureBox24.Size = new Size(35, 35);
            this.pictureBox24.TabIndex = 23;
            this.pictureBox24.TabStop = false;
            this.pictureBox24.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox25
            // 
            this.pictureBox25.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pictureBox25.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox25.Cursor = Cursors.Hand;
            this.pictureBox25.Location = new Point(13, 122);
            this.pictureBox25.Name = "pictureBox25";
            this.pictureBox25.Size = new Size(35, 35);
            this.pictureBox25.TabIndex = 22;
            this.pictureBox25.TabStop = false;
            this.pictureBox25.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox26
            // 
            this.pictureBox26.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.pictureBox26.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox26.Cursor = Cursors.Hand;
            this.pictureBox26.Location = new Point(300, 163);
            this.pictureBox26.Name = "pictureBox26";
            this.pictureBox26.Size = new Size(35, 35);
            this.pictureBox26.TabIndex = 37;
            this.pictureBox26.TabStop = false;
            this.pictureBox26.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox27
            // 
            this.pictureBox27.BackColor = Color.Purple;
            this.pictureBox27.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox27.Cursor = Cursors.Hand;
            this.pictureBox27.Location = new Point(259, 163);
            this.pictureBox27.Name = "pictureBox27";
            this.pictureBox27.Size = new Size(35, 35);
            this.pictureBox27.TabIndex = 36;
            this.pictureBox27.TabStop = false;
            this.pictureBox27.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox28
            // 
            this.pictureBox28.BackColor = Color.Navy;
            this.pictureBox28.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox28.Cursor = Cursors.Hand;
            this.pictureBox28.Location = new Point(218, 163);
            this.pictureBox28.Name = "pictureBox28";
            this.pictureBox28.Size = new Size(35, 35);
            this.pictureBox28.TabIndex = 35;
            this.pictureBox28.TabStop = false;
            this.pictureBox28.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox29
            // 
            this.pictureBox29.BackColor = Color.Blue;
            this.pictureBox29.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox29.Cursor = Cursors.Hand;
            this.pictureBox29.Location = new Point(177, 163);
            this.pictureBox29.Name = "pictureBox29";
            this.pictureBox29.Size = new Size(35, 35);
            this.pictureBox29.TabIndex = 34;
            this.pictureBox29.TabStop = false;
            this.pictureBox29.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox30
            // 
            this.pictureBox30.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(64)))));
            this.pictureBox30.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox30.Cursor = Cursors.Hand;
            this.pictureBox30.Location = new Point(136, 163);
            this.pictureBox30.Name = "pictureBox30";
            this.pictureBox30.Size = new Size(35, 35);
            this.pictureBox30.TabIndex = 33;
            this.pictureBox30.TabStop = false;
            this.pictureBox30.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox31
            // 
            this.pictureBox31.BackColor = Color.Green;
            this.pictureBox31.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox31.Cursor = Cursors.Hand;
            this.pictureBox31.Location = new Point(95, 163);
            this.pictureBox31.Name = "pictureBox31";
            this.pictureBox31.Size = new Size(35, 35);
            this.pictureBox31.TabIndex = 32;
            this.pictureBox31.TabStop = false;
            this.pictureBox31.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox32
            // 
            this.pictureBox32.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pictureBox32.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox32.Cursor = Cursors.Hand;
            this.pictureBox32.Location = new Point(54, 163);
            this.pictureBox32.Name = "pictureBox32";
            this.pictureBox32.Size = new Size(35, 35);
            this.pictureBox32.TabIndex = 31;
            this.pictureBox32.TabStop = false;
            this.pictureBox32.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox33
            // 
            this.pictureBox33.BackColor = Color.Maroon;
            this.pictureBox33.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox33.Cursor = Cursors.Hand;
            this.pictureBox33.Location = new Point(13, 163);
            this.pictureBox33.Name = "pictureBox33";
            this.pictureBox33.Size = new Size(35, 35);
            this.pictureBox33.TabIndex = 30;
            this.pictureBox33.TabStop = false;
            this.pictureBox33.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox34
            // 
            this.pictureBox34.BackColor = Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(128)))));
            this.pictureBox34.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox34.Cursor = Cursors.Hand;
            this.pictureBox34.Location = new Point(300, 204);
            this.pictureBox34.Name = "pictureBox34";
            this.pictureBox34.Size = new Size(35, 35);
            this.pictureBox34.TabIndex = 45;
            this.pictureBox34.TabStop = false;
            this.pictureBox34.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox35
            // 
            this.pictureBox35.BackColor = Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pictureBox35.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox35.Cursor = Cursors.Hand;
            this.pictureBox35.Location = new Point(259, 204);
            this.pictureBox35.Name = "pictureBox35";
            this.pictureBox35.Size = new Size(35, 35);
            this.pictureBox35.TabIndex = 44;
            this.pictureBox35.TabStop = false;
            this.pictureBox35.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox36
            // 
            this.pictureBox36.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pictureBox36.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox36.Cursor = Cursors.Hand;
            this.pictureBox36.Location = new Point(218, 204);
            this.pictureBox36.Name = "pictureBox36";
            this.pictureBox36.Size = new Size(35, 35);
            this.pictureBox36.TabIndex = 43;
            this.pictureBox36.TabStop = false;
            this.pictureBox36.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox37
            // 
            this.pictureBox37.BackColor = Color.Navy;
            this.pictureBox37.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox37.Cursor = Cursors.Hand;
            this.pictureBox37.Location = new Point(177, 204);
            this.pictureBox37.Name = "pictureBox37";
            this.pictureBox37.Size = new Size(35, 35);
            this.pictureBox37.TabIndex = 42;
            this.pictureBox37.TabStop = false;
            this.pictureBox37.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox38
            // 
            this.pictureBox38.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pictureBox38.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox38.Cursor = Cursors.Hand;
            this.pictureBox38.Location = new Point(136, 204);
            this.pictureBox38.Name = "pictureBox38";
            this.pictureBox38.Size = new Size(35, 35);
            this.pictureBox38.TabIndex = 41;
            this.pictureBox38.TabStop = false;
            this.pictureBox38.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox39
            // 
            this.pictureBox39.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pictureBox39.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox39.Cursor = Cursors.Hand;
            this.pictureBox39.Location = new Point(95, 204);
            this.pictureBox39.Name = "pictureBox39";
            this.pictureBox39.Size = new Size(35, 35);
            this.pictureBox39.TabIndex = 40;
            this.pictureBox39.TabStop = false;
            this.pictureBox39.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox40
            // 
            this.pictureBox40.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pictureBox40.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox40.Cursor = Cursors.Hand;
            this.pictureBox40.Location = new Point(54, 204);
            this.pictureBox40.Name = "pictureBox40";
            this.pictureBox40.Size = new Size(35, 35);
            this.pictureBox40.TabIndex = 39;
            this.pictureBox40.TabStop = false;
            this.pictureBox40.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox41
            // 
            this.pictureBox41.BackColor = Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pictureBox41.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox41.Cursor = Cursors.Hand;
            this.pictureBox41.Location = new Point(13, 204);
            this.pictureBox41.Name = "pictureBox41";
            this.pictureBox41.Size = new Size(35, 35);
            this.pictureBox41.TabIndex = 38;
            this.pictureBox41.TabStop = false;
            this.pictureBox41.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox42
            // 
            this.pictureBox42.BackColor = Color.White;
            this.pictureBox42.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox42.Cursor = Cursors.Hand;
            this.pictureBox42.Location = new Point(300, 245);
            this.pictureBox42.Name = "pictureBox42";
            this.pictureBox42.Size = new Size(35, 35);
            this.pictureBox42.TabIndex = 53;
            this.pictureBox42.TabStop = false;
            this.pictureBox42.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox43
            // 
            this.pictureBox43.BackColor = Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pictureBox43.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox43.Cursor = Cursors.Hand;
            this.pictureBox43.Location = new Point(259, 245);
            this.pictureBox43.Name = "pictureBox43";
            this.pictureBox43.Size = new Size(35, 35);
            this.pictureBox43.TabIndex = 52;
            this.pictureBox43.TabStop = false;
            this.pictureBox43.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox44
            // 
            this.pictureBox44.BackColor = Color.Silver;
            this.pictureBox44.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox44.Cursor = Cursors.Hand;
            this.pictureBox44.Location = new Point(218, 245);
            this.pictureBox44.Name = "pictureBox44";
            this.pictureBox44.Size = new Size(35, 35);
            this.pictureBox44.TabIndex = 51;
            this.pictureBox44.TabStop = false;
            this.pictureBox44.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox45
            // 
            this.pictureBox45.BackColor = Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.pictureBox45.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox45.Cursor = Cursors.Hand;
            this.pictureBox45.Location = new Point(177, 245);
            this.pictureBox45.Name = "pictureBox45";
            this.pictureBox45.Size = new Size(35, 35);
            this.pictureBox45.TabIndex = 50;
            this.pictureBox45.TabStop = false;
            this.pictureBox45.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox46
            // 
            this.pictureBox46.BackColor = Color.Gray;
            this.pictureBox46.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox46.Cursor = Cursors.Hand;
            this.pictureBox46.Location = new Point(136, 245);
            this.pictureBox46.Name = "pictureBox46";
            this.pictureBox46.Size = new Size(35, 35);
            this.pictureBox46.TabIndex = 49;
            this.pictureBox46.TabStop = false;
            this.pictureBox46.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox47
            // 
            this.pictureBox47.BackColor = Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(64)))));
            this.pictureBox47.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox47.Cursor = Cursors.Hand;
            this.pictureBox47.Location = new Point(95, 245);
            this.pictureBox47.Name = "pictureBox47";
            this.pictureBox47.Size = new Size(35, 35);
            this.pictureBox47.TabIndex = 48;
            this.pictureBox47.TabStop = false;
            this.pictureBox47.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox48
            // 
            this.pictureBox48.BackColor = Color.Olive;
            this.pictureBox48.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox48.Cursor = Cursors.Hand;
            this.pictureBox48.Location = new Point(54, 245);
            this.pictureBox48.Name = "pictureBox48";
            this.pictureBox48.Size = new Size(35, 35);
            this.pictureBox48.TabIndex = 47;
            this.pictureBox48.TabStop = false;
            this.pictureBox48.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // pictureBox49
            // 
            this.pictureBox49.BackColor = Color.Black;
            this.pictureBox49.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox49.Cursor = Cursors.Hand;
            this.pictureBox49.Location = new Point(13, 245);
            this.pictureBox49.Name = "pictureBox49";
            this.pictureBox49.Size = new Size(35, 35);
            this.pictureBox49.TabIndex = 46;
            this.pictureBox49.TabStop = false;
            this.pictureBox49.Click += new EventHandler(this.PreMadeColors_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSave.BackgroundColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSave.BorderColor = Color.DodgerBlue;
            this.BtnSave.BorderRadius = 5;
            this.BtnSave.BorderSize = 0;
            this.BtnSave.Cursor = Cursors.Hand;
            this.BtnSave.FlatAppearance.BorderSize = 0;
            this.BtnSave.FlatStyle = FlatStyle.Flat;
            this.BtnSave.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnSave.ForeColor = Color.White;
            this.BtnSave.Location = new Point(353, 413);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new Size(268, 35);
            this.BtnSave.TabIndex = 13;
            this.BtnSave.Text = "Seç";
            this.BtnSave.TextColor = Color.White;
            this.BtnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new EventHandler(this.BtnSave_Click);
            // 
            // LabelManual
            // 
            this.LabelManual.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelManual.AutoSize = true;
            this.LabelManual.BackColor = Color.Transparent;
            this.LabelManual.BorderRadius = 5;
            this.LabelManual.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelManual.ForeColor = Color.Black;
            this.LabelManual.Location = new Point(10, 298);
            this.LabelManual.Margin = new Padding(3, 15, 3, 5);
            this.LabelManual.Name = "LabelManual";
            this.LabelManual.Size = new Size(104, 19);
            this.LabelManual.TabIndex = 3;
            this.LabelManual.Text = "Sayılsal Verileri";
            this.LabelManual.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelPreview
            // 
            this.LabelPreview.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelPreview.AutoSize = true;
            this.LabelPreview.BackColor = Color.Transparent;
            this.LabelPreview.BorderRadius = 5;
            this.LabelPreview.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelPreview.ForeColor = Color.Black;
            this.LabelPreview.Location = new Point(349, 298);
            this.LabelPreview.Margin = new Padding(3, 3, 3, 5);
            this.LabelPreview.Name = "LabelPreview";
            this.LabelPreview.Size = new Size(73, 19);
            this.LabelPreview.TabIndex = 12;
            this.LabelPreview.Text = "Ön izleme";
            this.LabelPreview.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tsCustomLabel5
            // 
            this.tsCustomLabel5.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.tsCustomLabel5.AutoSize = true;
            this.tsCustomLabel5.BackColor = Color.Transparent;
            this.tsCustomLabel5.BorderRadius = 5;
            this.tsCustomLabel5.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.tsCustomLabel5.ForeColor = Color.Black;
            this.tsCustomLabel5.Location = new Point(10, 426);
            this.tsCustomLabel5.Margin = new Padding(3, 3, 3, 5);
            this.tsCustomLabel5.Name = "tsCustomLabel5";
            this.tsCustomLabel5.Size = new Size(20, 19);
            this.tsCustomLabel5.TabIndex = 10;
            this.tsCustomLabel5.Text = "B:";
            this.tsCustomLabel5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tsCustomLabel4
            // 
            this.tsCustomLabel4.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.tsCustomLabel4.AutoSize = true;
            this.tsCustomLabel4.BackColor = Color.Transparent;
            this.tsCustomLabel4.BorderRadius = 5;
            this.tsCustomLabel4.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.tsCustomLabel4.ForeColor = Color.Black;
            this.tsCustomLabel4.Location = new Point(10, 395);
            this.tsCustomLabel4.Margin = new Padding(3, 3, 3, 5);
            this.tsCustomLabel4.Name = "tsCustomLabel4";
            this.tsCustomLabel4.Size = new Size(22, 19);
            this.tsCustomLabel4.TabIndex = 8;
            this.tsCustomLabel4.Text = "G:";
            this.tsCustomLabel4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tsCustomLabel3
            // 
            this.tsCustomLabel3.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.tsCustomLabel3.AutoSize = true;
            this.tsCustomLabel3.BackColor = Color.Transparent;
            this.tsCustomLabel3.BorderRadius = 5;
            this.tsCustomLabel3.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.tsCustomLabel3.ForeColor = Color.Black;
            this.tsCustomLabel3.Location = new Point(10, 364);
            this.tsCustomLabel3.Margin = new Padding(3, 3, 3, 5);
            this.tsCustomLabel3.Name = "tsCustomLabel3";
            this.tsCustomLabel3.Size = new Size(21, 19);
            this.tsCustomLabel3.TabIndex = 6;
            this.tsCustomLabel3.Text = "R:";
            this.tsCustomLabel3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tsCustomLabel2
            // 
            this.tsCustomLabel2.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.tsCustomLabel2.AutoSize = true;
            this.tsCustomLabel2.BackColor = Color.Transparent;
            this.tsCustomLabel2.BorderRadius = 5;
            this.tsCustomLabel2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.tsCustomLabel2.ForeColor = Color.Black;
            this.tsCustomLabel2.Location = new Point(10, 333);
            this.tsCustomLabel2.Margin = new Padding(3, 3, 3, 5);
            this.tsCustomLabel2.Name = "tsCustomLabel2";
            this.tsCustomLabel2.Size = new Size(36, 19);
            this.tsCustomLabel2.TabIndex = 4;
            this.tsCustomLabel2.Text = "Hex:";
            this.tsCustomLabel2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelColorPicker
            // 
            this.LabelColorPicker.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelColorPicker.AutoSize = true;
            this.LabelColorPicker.BackColor = Color.Transparent;
            this.LabelColorPicker.BorderRadius = 5;
            this.LabelColorPicker.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelColorPicker.ForeColor = Color.Black;
            this.LabelColorPicker.Location = new Point(349, 13);
            this.LabelColorPicker.Margin = new Padding(3, 3, 3, 5);
            this.LabelColorPicker.Name = "LabelColorPicker";
            this.LabelColorPicker.Size = new Size(81, 19);
            this.LabelColorPicker.TabIndex = 1;
            this.LabelColorPicker.Text = "Renk Seçici";
            this.LabelColorPicker.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelPreMade
            // 
            this.LabelPreMade.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.LabelPreMade.AutoSize = true;
            this.LabelPreMade.BackColor = Color.Transparent;
            this.LabelPreMade.BorderRadius = 5;
            this.LabelPreMade.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelPreMade.ForeColor = Color.Black;
            this.LabelPreMade.Location = new Point(10, 13);
            this.LabelPreMade.Margin = new Padding(3, 3, 3, 5);
            this.LabelPreMade.Name = "LabelPreMade";
            this.LabelPreMade.Size = new Size(93, 19);
            this.LabelPreMade.TabIndex = 0;
            this.LabelPreMade.Text = "Hazır Renkler";
            this.LabelPreMade.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // WalpaColorPicker
            // 
            // PanelMode
            this.PanelMode.Location = new Point(638, 12);
            this.PanelMode.Name = "PanelMode";
            this.PanelMode.Size = new Size(286, 437);
            this.PanelMode.TabIndex = 0;
            this.PanelMode.BorderRadius = 7;
            this.PanelMode.BorderSize = 1;
            this.PanelMode.BorderColor = Color.LightGray;
            this.PanelMode.BackColor = Color.White;
            this.PanelMode.Controls.Add(this.LabelMode);
            this.PanelMode.Controls.Add(this.CmbMode);
            this.PanelMode.Controls.Add(this.LabelStop);
            this.PanelMode.Controls.Add(this.CmbStop);
            this.PanelMode.Controls.Add(this.SwatchFrame1);
            this.PanelMode.Controls.Add(this.SwatchFrame2);
            this.PanelMode.Controls.Add(this.SwatchFrame3);
            this.PanelMode.Controls.Add(this.ChkMidpoint);
            this.PanelMode.Controls.Add(this.LabelAngle);
            this.PanelMode.Controls.Add(this.TrackAngle);
            this.PanelMode.Controls.Add(this.LabelAngleValue);
            this.PanelMode.Controls.Add(this.LabelCenter);
            this.PanelMode.Controls.Add(this.LabelCenterX);
            this.PanelMode.Controls.Add(this.TrackCenterX);
            this.PanelMode.Controls.Add(this.LabelCenterXValue);
            this.PanelMode.Controls.Add(this.LabelCenterY);
            this.PanelMode.Controls.Add(this.TrackCenterY);
            this.PanelMode.Controls.Add(this.LabelCenterYValue);
            this.PanelMode.Controls.Add(this.LabelModePreview);
            this.PanelMode.Controls.Add(this.PanelModePreview);
            this.PanelMode.Controls.Add(this.LabelModeHint);
            // LabelMode
            this.LabelMode.Location = new Point(12, 10);
            this.LabelMode.Name = "LabelMode";
            this.LabelMode.Size = new Size(260, 23);
            this.LabelMode.TabIndex = 1;
            this.LabelMode.AutoSize = false;
            this.LabelMode.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelMode.Text = "Renklendirme modu";
            this.LabelMode.TextAlign = ContentAlignment.MiddleLeft;
            // CmbMode
            this.CmbMode.Location = new Point(12, 34);
            this.CmbMode.Name = "CmbMode";
            this.CmbMode.Size = new Size(260, 33);
            this.CmbMode.TabIndex = 2;
            this.CmbMode.Cursor = Cursors.Hand;
            this.CmbMode.DrawMode = DrawMode.OwnerDrawFixed;
            this.CmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CmbMode.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CmbMode.FormattingEnabled = true;
            this.CmbMode.ItemHeight = 27;
            this.CmbMode.SelectedIndexChanged += new EventHandler(this.CmbMode_SelectedIndexChanged);
            // LabelStop
            this.LabelStop.Location = new Point(12, 70);
            this.LabelStop.Name = "LabelStop";
            this.LabelStop.Size = new Size(260, 23);
            this.LabelStop.TabIndex = 3;
            this.LabelStop.AutoSize = false;
            this.LabelStop.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelStop.Text = "Düzenlenen renk";
            this.LabelStop.TextAlign = ContentAlignment.MiddleLeft;
            // CmbStop
            this.CmbStop.Location = new Point(12, 95);
            this.CmbStop.Name = "CmbStop";
            this.CmbStop.Size = new Size(260, 33);
            this.CmbStop.TabIndex = 4;
            this.CmbStop.Cursor = Cursors.Hand;
            this.CmbStop.DrawMode = DrawMode.OwnerDrawFixed;
            this.CmbStop.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CmbStop.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.CmbStop.FormattingEnabled = true;
            this.CmbStop.ItemHeight = 27;
            this.CmbStop.SelectedIndexChanged += new EventHandler(this.CmbStop_SelectedIndexChanged);
            // SwatchFrame1
            this.SwatchFrame1.Location = new Point(12, 134);
            this.SwatchFrame1.Name = "SwatchFrame1";
            this.SwatchFrame1.Size = new Size(80, 30);
            this.SwatchFrame1.TabIndex = 5;
            this.SwatchFrame1.TabStop = false;
            this.SwatchFrame1.BorderRadius = 6;
            this.SwatchFrame1.BorderSize = 0;
            this.SwatchFrame1.BackColor = Color.Gray;
            this.SwatchFrame1.Cursor = Cursors.Hand;
            this.SwatchFrame1.Controls.Add(this.BtnStop1);
            this.SwatchFrame1.Click += new EventHandler(this.ModeSwatch_Click);
            // SwatchFrame2
            this.SwatchFrame2.Location = new Point(102, 134);
            this.SwatchFrame2.Name = "SwatchFrame2";
            this.SwatchFrame2.Size = new Size(80, 30);
            this.SwatchFrame2.TabIndex = 6;
            this.SwatchFrame2.TabStop = false;
            this.SwatchFrame2.BorderRadius = 6;
            this.SwatchFrame2.BorderSize = 0;
            this.SwatchFrame2.BackColor = Color.Gray;
            this.SwatchFrame2.Cursor = Cursors.Hand;
            this.SwatchFrame2.Controls.Add(this.BtnStop2);
            this.SwatchFrame2.Click += new EventHandler(this.ModeSwatch_Click);
            // SwatchFrame3
            this.SwatchFrame3.Location = new Point(192, 134);
            this.SwatchFrame3.Name = "SwatchFrame3";
            this.SwatchFrame3.Size = new Size(80, 30);
            this.SwatchFrame3.TabIndex = 7;
            this.SwatchFrame3.TabStop = false;
            this.SwatchFrame3.BorderRadius = 6;
            this.SwatchFrame3.BorderSize = 0;
            this.SwatchFrame3.BackColor = Color.Gray;
            this.SwatchFrame3.Cursor = Cursors.Hand;
            this.SwatchFrame3.Controls.Add(this.BtnStop3);
            this.SwatchFrame3.Click += new EventHandler(this.ModeSwatch_Click);
            // BtnStop1
            this.BtnStop1.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) | AnchorStyles.Left) | AnchorStyles.Right)));
            this.BtnStop1.Location = new Point(3, 3);
            this.BtnStop1.Name = "BtnStop1";
            this.BtnStop1.Size = new Size(74, 24);
            this.BtnStop1.TabIndex = 0;
            this.BtnStop1.BorderRadius = 3;
            this.BtnStop1.BorderSize = 0;
            this.BtnStop1.BorderColor = Color.Gray;
            this.BtnStop1.BackColor = Color.White;
            this.BtnStop1.Cursor = Cursors.Hand;
            this.BtnStop1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.BtnStop1.FlatStyle = FlatStyle.Flat;
            this.BtnStop1.FlatAppearance.BorderSize = 0;
            this.BtnStop1.Text = "#FFFFFF";
            this.BtnStop1.Click += new EventHandler(this.ModeSwatch_Click);
            // BtnStop2
            this.BtnStop2.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) | AnchorStyles.Left) | AnchorStyles.Right)));
            this.BtnStop2.Location = new Point(3, 3);
            this.BtnStop2.Name = "BtnStop2";
            this.BtnStop2.Size = new Size(74, 24);
            this.BtnStop2.TabIndex = 0;
            this.BtnStop2.BorderRadius = 3;
            this.BtnStop2.BorderSize = 0;
            this.BtnStop2.BorderColor = Color.Gray;
            this.BtnStop2.BackColor = Color.DodgerBlue;
            this.BtnStop2.Cursor = Cursors.Hand;
            this.BtnStop2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.BtnStop2.FlatStyle = FlatStyle.Flat;
            this.BtnStop2.FlatAppearance.BorderSize = 0;
            this.BtnStop2.Text = "#1E90FF";
            this.BtnStop2.Click += new EventHandler(this.ModeSwatch_Click);
            // BtnStop3
            this.BtnStop3.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) | AnchorStyles.Left) | AnchorStyles.Right)));
            this.BtnStop3.Location = new Point(3, 3);
            this.BtnStop3.Name = "BtnStop3";
            this.BtnStop3.Size = new Size(74, 24);
            this.BtnStop3.TabIndex = 0;
            this.BtnStop3.BorderRadius = 3;
            this.BtnStop3.BorderSize = 0;
            this.BtnStop3.BorderColor = Color.Gray;
            this.BtnStop3.BackColor = Color.MediumPurple;
            this.BtnStop3.Cursor = Cursors.Hand;
            this.BtnStop3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.BtnStop3.FlatStyle = FlatStyle.Flat;
            this.BtnStop3.FlatAppearance.BorderSize = 0;
            this.BtnStop3.Text = "#9370DB";
            this.BtnStop3.Click += new EventHandler(this.ModeSwatch_Click);
            // ChkMidpoint
            this.ChkMidpoint.Location = new Point(12, 169);
            this.ChkMidpoint.Name = "ChkMidpoint";
            this.ChkMidpoint.Size = new Size(260, 24);
            this.ChkMidpoint.TabIndex = 8;
            this.ChkMidpoint.BorderRadius = 2F;
            this.ChkMidpoint.BorderThickness = 1F;
            this.ChkMidpoint.CheckedColor = Color.DodgerBlue;
            this.ChkMidpoint.CheckMarkColor = Color.White;
            this.ChkMidpoint.Cursor = Cursors.Hand;
            this.ChkMidpoint.DrawUncheckedFill = false;
            this.ChkMidpoint.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.ChkMidpoint.MaxBorderRadius = 8F;
            this.ChkMidpoint.MaxBorderThickness = 4F;
            this.ChkMidpoint.UncheckedBackColor = Color.Transparent;
            this.ChkMidpoint.UncheckedBorderColor = Color.Gray;
            this.ChkMidpoint.Text = "Orta renk kullan";
            this.ChkMidpoint.AutoSize = false;
            this.ChkMidpoint.CheckedChanged += new EventHandler(this.ModeOptionChanged);
            // LabelAngle
            this.LabelAngle.Location = new Point(12, 198);
            this.LabelAngle.Name = "LabelAngle";
            this.LabelAngle.Size = new Size(70, 27);
            this.LabelAngle.TabIndex = 9;
            this.LabelAngle.AutoSize = false;
            this.LabelAngle.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelAngle.Text = "Açı (°)";
            this.LabelAngle.TextAlign = ContentAlignment.MiddleLeft;
            // TrackAngle
            this.TrackAngle.Location = new Point(83, 198);
            this.TrackAngle.Name = "TrackAngle";
            this.TrackAngle.Size = new Size(142, 27);
            this.TrackAngle.TabIndex = 10;
            this.TrackAngle.Cursor = Cursors.Hand;
            this.TrackAngle.Minimum = 0;
            this.TrackAngle.Maximum = 359;
            this.TrackAngle.Value = 0;
            this.TrackAngle.TrackHeight = 6F;
            this.TrackAngle.TrackRadius = 3F;
            this.TrackAngle.ThumbRadius = 8F;
            this.TrackAngle.ValueChanged += new EventHandler(this.ModeOptionChanged);
            // LabelAngleValue
            this.LabelAngleValue.Location = new Point(229, 198);
            this.LabelAngleValue.Name = "LabelAngleValue";
            this.LabelAngleValue.Size = new Size(43, 27);
            this.LabelAngleValue.TabIndex = 11;
            this.LabelAngleValue.AutoSize = false;
            this.LabelAngleValue.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelAngleValue.Text = "0°";
            this.LabelAngleValue.TextAlign = ContentAlignment.MiddleRight;
            // LabelCenter
            this.LabelCenter.Location = new Point(12, 226);
            this.LabelCenter.Name = "LabelCenter";
            this.LabelCenter.Size = new Size(260, 22);
            this.LabelCenter.TabIndex = 12;
            this.LabelCenter.AutoSize = false;
            this.LabelCenter.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelCenter.Text = "Merkez";
            this.LabelCenter.TextAlign = ContentAlignment.MiddleLeft;
            // LabelCenterX
            this.LabelCenterX.Location = new Point(12, 249);
            this.LabelCenterX.Name = "LabelCenterX";
            this.LabelCenterX.Size = new Size(70, 25);
            this.LabelCenterX.TabIndex = 13;
            this.LabelCenterX.AutoSize = false;
            this.LabelCenterX.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelCenterX.Text = "X (%)";
            this.LabelCenterX.TextAlign = ContentAlignment.MiddleLeft;
            // TrackCenterX
            this.TrackCenterX.Location = new Point(83, 248);
            this.TrackCenterX.Name = "TrackCenterX";
            this.TrackCenterX.Size = new Size(142, 26);
            this.TrackCenterX.TabIndex = 14;
            this.TrackCenterX.Cursor = Cursors.Hand;
            this.TrackCenterX.Minimum = 0;
            this.TrackCenterX.Maximum = 100;
            this.TrackCenterX.Value = 50;
            this.TrackCenterX.TrackHeight = 6F;
            this.TrackCenterX.TrackRadius = 3F;
            this.TrackCenterX.ThumbRadius = 8F;
            this.TrackCenterX.ValueChanged += new EventHandler(this.ModeOptionChanged);
            // LabelCenterXValue
            this.LabelCenterXValue.Location = new Point(229, 249);
            this.LabelCenterXValue.Name = "LabelCenterXValue";
            this.LabelCenterXValue.Size = new Size(43, 25);
            this.LabelCenterXValue.TabIndex = 15;
            this.LabelCenterXValue.AutoSize = false;
            this.LabelCenterXValue.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelCenterXValue.Text = "50%";
            this.LabelCenterXValue.TextAlign = ContentAlignment.MiddleRight;
            // LabelCenterY
            this.LabelCenterY.Location = new Point(12, 276);
            this.LabelCenterY.Name = "LabelCenterY";
            this.LabelCenterY.Size = new Size(70, 25);
            this.LabelCenterY.TabIndex = 16;
            this.LabelCenterY.AutoSize = false;
            this.LabelCenterY.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelCenterY.Text = "Y (%)";
            this.LabelCenterY.TextAlign = ContentAlignment.MiddleLeft;
            // TrackCenterY
            this.TrackCenterY.Location = new Point(83, 275);
            this.TrackCenterY.Name = "TrackCenterY";
            this.TrackCenterY.Size = new Size(142, 26);
            this.TrackCenterY.TabIndex = 17;
            this.TrackCenterY.Cursor = Cursors.Hand;
            this.TrackCenterY.Minimum = 0;
            this.TrackCenterY.Maximum = 100;
            this.TrackCenterY.Value = 50;
            this.TrackCenterY.TrackHeight = 6F;
            this.TrackCenterY.TrackRadius = 3F;
            this.TrackCenterY.ThumbRadius = 8F;
            this.TrackCenterY.ValueChanged += new EventHandler(this.ModeOptionChanged);
            // LabelCenterYValue
            this.LabelCenterYValue.Location = new Point(229, 276);
            this.LabelCenterYValue.Name = "LabelCenterYValue";
            this.LabelCenterYValue.Size = new Size(43, 25);
            this.LabelCenterYValue.TabIndex = 18;
            this.LabelCenterYValue.AutoSize = false;
            this.LabelCenterYValue.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelCenterYValue.Text = "50%";
            this.LabelCenterYValue.TextAlign = ContentAlignment.MiddleRight;
            // LabelModePreview
            this.LabelModePreview.Location = new Point(12, 303);
            this.LabelModePreview.Name = "LabelModePreview";
            this.LabelModePreview.Size = new Size(260, 22);
            this.LabelModePreview.TabIndex = 19;
            this.LabelModePreview.AutoSize = false;
            this.LabelModePreview.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
            this.LabelModePreview.Text = "Mod önizleme";
            this.LabelModePreview.TextAlign = ContentAlignment.MiddleLeft;
            // PanelModePreview
            this.PanelModePreview.Location = new Point(12, 327);
            this.PanelModePreview.Name = "PanelModePreview";
            this.PanelModePreview.Size = new Size(260, 65);
            this.PanelModePreview.TabIndex = 20;
            this.PanelModePreview.BorderRadius = 6;
            this.PanelModePreview.BorderSize = 1;
            this.PanelModePreview.BorderColor = Color.LightGray;
            this.PanelModePreview.BackColor = Color.White;
            this.PanelModePreview.Controls.Add(this.PB_ModePreview);
            // PB_ModePreview
            this.PB_ModePreview.Location = new Point(3, 3);
            this.PB_ModePreview.Name = "PB_ModePreview";
            this.PB_ModePreview.Size = new Size(254, 59);
            this.PB_ModePreview.TabIndex = 21;
            this.PB_ModePreview.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) | AnchorStyles.Left) | AnchorStyles.Right)));
            this.PB_ModePreview.BorderStyle = BorderStyle.None;
            this.PB_ModePreview.TabStop = false;
            this.PB_ModePreview.SizeMode = PictureBoxSizeMode.StretchImage;
            this.PB_ModePreview.SizeChanged += new EventHandler(this.ModePreview_SizeChanged);
            // LabelModeHint
            this.LabelModeHint.Location = new Point(12, 397);
            this.LabelModeHint.Name = "LabelModeHint";
            this.LabelModeHint.Size = new Size(260, 34);
            this.LabelModeHint.TabIndex = 22;
            this.LabelModeHint.AutoSize = false;
            this.LabelModeHint.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.LabelModeHint.Text = "Rengi seçip soldan düzenleyin.";
            this.LabelModeHint.TextAlign = ContentAlignment.MiddleLeft;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(936, 461);
            this.Controls.Add(this.PanelMode);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.LabelManual);
            this.Controls.Add(this.LabelPreview);
            this.Controls.Add(this.tsCustomLabel5);
            this.Controls.Add(this.tsCustomLabel4);
            this.Controls.Add(this.tsCustomLabel3);
            this.Controls.Add(this.tsCustomLabel2);
            this.Controls.Add(this.LabelColorPicker);
            this.Controls.Add(this.LabelPreMade);
            this.Controls.Add(this.pictureBox42);
            this.Controls.Add(this.pictureBox43);
            this.Controls.Add(this.pictureBox44);
            this.Controls.Add(this.pictureBox45);
            this.Controls.Add(this.pictureBox46);
            this.Controls.Add(this.pictureBox47);
            this.Controls.Add(this.pictureBox48);
            this.Controls.Add(this.pictureBox49);
            this.Controls.Add(this.pictureBox34);
            this.Controls.Add(this.pictureBox35);
            this.Controls.Add(this.pictureBox36);
            this.Controls.Add(this.pictureBox37);
            this.Controls.Add(this.pictureBox38);
            this.Controls.Add(this.pictureBox39);
            this.Controls.Add(this.pictureBox40);
            this.Controls.Add(this.pictureBox41);
            this.Controls.Add(this.pictureBox26);
            this.Controls.Add(this.pictureBox27);
            this.Controls.Add(this.pictureBox28);
            this.Controls.Add(this.pictureBox29);
            this.Controls.Add(this.pictureBox30);
            this.Controls.Add(this.pictureBox31);
            this.Controls.Add(this.pictureBox32);
            this.Controls.Add(this.pictureBox33);
            this.Controls.Add(this.pictureBox18);
            this.Controls.Add(this.pictureBox19);
            this.Controls.Add(this.pictureBox20);
            this.Controls.Add(this.pictureBox21);
            this.Controls.Add(this.pictureBox22);
            this.Controls.Add(this.pictureBox23);
            this.Controls.Add(this.pictureBox24);
            this.Controls.Add(this.pictureBox25);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.pictureBox11);
            this.Controls.Add(this.pictureBox12);
            this.Controls.Add(this.pictureBox13);
            this.Controls.Add(this.pictureBox14);
            this.Controls.Add(this.pictureBox15);
            this.Controls.Add(this.pictureBox16);
            this.Controls.Add(this.pictureBox17);
            this.Controls.Add(this.pictureBox9);
            this.Controls.Add(this.pictureBox8);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtG);
            this.Controls.Add(this.txtR);
            this.Controls.Add(this.PB_Preview);
            this.Controls.Add(this.txtHex);
            this.Controls.Add(this.pnlGradient);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.WalpaLogo;
            this.MaximizeBox = false;
            this.MinimumSize = new Size(952, 485);
            this.Name = "WalpaColorPicker";
            this.Padding = new Padding(10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "WalpaColorPicker";
            this.Load += new EventHandler(this.WalpaColorPicker_Load);
            ((ISupportInitialize)(this.PB_Preview)).EndInit();
            ((ISupportInitialize)(this.pictureBox2)).EndInit();
            ((ISupportInitialize)(this.pictureBox3)).EndInit();
            ((ISupportInitialize)(this.pictureBox4)).EndInit();
            ((ISupportInitialize)(this.pictureBox5)).EndInit();
            ((ISupportInitialize)(this.pictureBox6)).EndInit();
            ((ISupportInitialize)(this.pictureBox7)).EndInit();
            ((ISupportInitialize)(this.pictureBox8)).EndInit();
            ((ISupportInitialize)(this.pictureBox9)).EndInit();
            ((ISupportInitialize)(this.pictureBox10)).EndInit();
            ((ISupportInitialize)(this.pictureBox11)).EndInit();
            ((ISupportInitialize)(this.pictureBox12)).EndInit();
            ((ISupportInitialize)(this.pictureBox13)).EndInit();
            ((ISupportInitialize)(this.pictureBox14)).EndInit();
            ((ISupportInitialize)(this.pictureBox15)).EndInit();
            ((ISupportInitialize)(this.pictureBox16)).EndInit();
            ((ISupportInitialize)(this.pictureBox17)).EndInit();
            ((ISupportInitialize)(this.pictureBox18)).EndInit();
            ((ISupportInitialize)(this.pictureBox19)).EndInit();
            ((ISupportInitialize)(this.pictureBox20)).EndInit();
            ((ISupportInitialize)(this.pictureBox21)).EndInit();
            ((ISupportInitialize)(this.pictureBox22)).EndInit();
            ((ISupportInitialize)(this.pictureBox23)).EndInit();
            ((ISupportInitialize)(this.pictureBox24)).EndInit();
            ((ISupportInitialize)(this.pictureBox25)).EndInit();
            ((ISupportInitialize)(this.pictureBox26)).EndInit();
            ((ISupportInitialize)(this.pictureBox27)).EndInit();
            ((ISupportInitialize)(this.pictureBox28)).EndInit();
            ((ISupportInitialize)(this.pictureBox29)).EndInit();
            ((ISupportInitialize)(this.pictureBox30)).EndInit();
            ((ISupportInitialize)(this.pictureBox31)).EndInit();
            ((ISupportInitialize)(this.pictureBox32)).EndInit();
            ((ISupportInitialize)(this.pictureBox33)).EndInit();
            ((ISupportInitialize)(this.pictureBox34)).EndInit();
            ((ISupportInitialize)(this.pictureBox35)).EndInit();
            ((ISupportInitialize)(this.pictureBox36)).EndInit();
            ((ISupportInitialize)(this.pictureBox37)).EndInit();
            ((ISupportInitialize)(this.pictureBox38)).EndInit();
            ((ISupportInitialize)(this.pictureBox39)).EndInit();
            ((ISupportInitialize)(this.pictureBox40)).EndInit();
            ((ISupportInitialize)(this.pictureBox41)).EndInit();
            ((ISupportInitialize)(this.pictureBox42)).EndInit();
            ((ISupportInitialize)(this.pictureBox43)).EndInit();
            ((ISupportInitialize)(this.pictureBox44)).EndInit();
            ((ISupportInitialize)(this.pictureBox45)).EndInit();
            ((ISupportInitialize)(this.pictureBox46)).EndInit();
            ((ISupportInitialize)(this.pictureBox47)).EndInit();
            ((ISupportInitialize)(this.pictureBox48)).EndInit();
            ((ISupportInitialize)(this.pictureBox49)).EndInit();
            ((ISupportInitialize)(this.PB_ModePreview)).EndInit();
            this.SwatchFrame1.ResumeLayout(false);
            this.SwatchFrame2.ResumeLayout(false);
            this.SwatchFrame3.ResumeLayout(false);
            this.PanelModePreview.ResumeLayout(false);
            this.PanelMode.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TSCustomPanel PanelMode;
        private TSCustomLabel LabelMode;
        private TSCustomComboBox CmbMode;
        private TSCustomLabel LabelStop;
        private TSCustomComboBox CmbStop;
        private TSCustomPanel SwatchFrame1;
        private TSCustomButton BtnStop1;
        private TSCustomPanel SwatchFrame2;
        private TSCustomButton BtnStop2;
        private TSCustomPanel SwatchFrame3;
        private TSCustomButton BtnStop3;
        private TSCustomCheckBox ChkMidpoint;
        private TSCustomLabel LabelAngle;
        private TSCustomTrackBar TrackAngle;
        private TSCustomLabel LabelAngleValue;
        private TSCustomLabel LabelCenter;
        private TSCustomLabel LabelCenterX;
        private TSCustomTrackBar TrackCenterX;
        private TSCustomLabel LabelCenterXValue;
        private TSCustomLabel LabelCenterY;
        private TSCustomTrackBar TrackCenterY;
        private TSCustomLabel LabelCenterYValue;
        private TSCustomLabel LabelModePreview;
        private TSCustomPanel PanelModePreview;
        private PictureBox PB_ModePreview;
        private TSCustomLabel LabelModeHint;
        private Panel pnlGradient;
        private TextBox txtHex;
        private PictureBox PB_Preview;
        private TextBox txtR;
        private TextBox txtG;
        private TextBox txtB;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;
        private PictureBox pictureBox13;
        private PictureBox pictureBox14;
        private PictureBox pictureBox15;
        private PictureBox pictureBox16;
        private PictureBox pictureBox17;
        private PictureBox pictureBox18;
        private PictureBox pictureBox19;
        private PictureBox pictureBox20;
        private PictureBox pictureBox21;
        private PictureBox pictureBox22;
        private PictureBox pictureBox23;
        private PictureBox pictureBox24;
        private PictureBox pictureBox25;
        private PictureBox pictureBox26;
        private PictureBox pictureBox27;
        private PictureBox pictureBox28;
        private PictureBox pictureBox29;
        private PictureBox pictureBox30;
        private PictureBox pictureBox31;
        private PictureBox pictureBox32;
        private PictureBox pictureBox33;
        private PictureBox pictureBox34;
        private PictureBox pictureBox35;
        private PictureBox pictureBox36;
        private PictureBox pictureBox37;
        private PictureBox pictureBox38;
        private PictureBox pictureBox39;
        private PictureBox pictureBox40;
        private PictureBox pictureBox41;
        private PictureBox pictureBox42;
        private PictureBox pictureBox43;
        private PictureBox pictureBox44;
        private PictureBox pictureBox45;
        private PictureBox pictureBox46;
        private PictureBox pictureBox47;
        private PictureBox pictureBox48;
        private PictureBox pictureBox49;
        private TSCustomLabel LabelPreMade;
        private TSCustomLabel LabelColorPicker;
        private TSCustomLabel tsCustomLabel2;
        private TSCustomLabel tsCustomLabel3;
        private TSCustomLabel tsCustomLabel4;
        private TSCustomLabel tsCustomLabel5;
        private TSCustomLabel LabelPreview;
        private TSCustomLabel LabelManual;
        private TSCustomButton BtnSave;
    }
}