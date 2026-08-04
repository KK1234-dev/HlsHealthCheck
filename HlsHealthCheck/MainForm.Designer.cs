namespace HlsHealthCheck
{
    partial class MainForm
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
            button1 = new Button();
            labelThruSizeKB = new Label();
            numThruSizeKB = new NumericUpDown();
            labelThruAttempts = new Label();
            numThruAttempts = new NumericUpDown();
            richTextBox1 = new RichTextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            button2 = new Button();
            btnReport = new Button();
            tabMain = new TabControl();
            tabOverview = new TabPage();
            tblOverview = new TableLayoutPanel();
            labelReady = new Label();
            txtReady = new TextBox();
            txtLatency = new TextBox();
            labelStop = new Label();
            labelSpeed = new Label();
            labelCORS = new Label();
            labelRange = new Label();
            labelLatency = new Label();
            tabVariants = new TabPage();
            gridVariants = new DataGridView();
            tabContinuity = new TabPage();
            labelContinuityDepth = new Label();
            numContinuityDepth = new NumericUpDown();
            chkIncludeParts = new CheckBox();
            gridContinuity = new DataGridView();
            tabHeaders = new TabPage();
            labelUA = new Label();
            cmbUserAgent = new ComboBox();
            btnPreflight = new Button();
            labelAuth = new Label();
            txtAuth = new TextBox();
            labelRef = new Label();
            txtReferer = new TextBox();
            labelCookie = new Label();
            txtCookie = new TextBox();
            gridHeaders = new DataGridView();
            tabHistory = new TabPage();
            gridHistory = new DataGridView();
            btnRerun = new Button();
            btnExport = new Button();
            pbRunning = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)numThruSizeKB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThruAttempts).BeginInit();
            tabMain.SuspendLayout();
            tabOverview.SuspendLayout();
            tblOverview.SuspendLayout();
            tabVariants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridVariants).BeginInit();
            tabContinuity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numContinuityDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridContinuity).BeginInit();
            tabHeaders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHeaders).BeginInit();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(809, 29);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(78, 20);
            button1.TabIndex = 0;
            button1.Text = "診断";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelThruSizeKB
            // 
            labelThruSizeKB.AutoSize = true;
            labelThruSizeKB.Location = new Point(8, 108);
            labelThruSizeKB.Name = "labelThruSizeKB";
            labelThruSizeKB.Size = new Size(105, 15);
            labelThruSizeKB.TabIndex = 9;
            labelThruSizeKB.Text = "速度計測サイズ(KB)";
            // 
            // numThruSizeKB
            // 
            numThruSizeKB.Location = new Point(130, 106);
            numThruSizeKB.Margin = new Padding(2);
            numThruSizeKB.Maximum = new decimal(new int[] { 16384, 0, 0, 0 });
            numThruSizeKB.Minimum = new decimal(new int[] { 64, 0, 0, 0 });
            numThruSizeKB.Name = "numThruSizeKB";
            numThruSizeKB.Size = new Size(80, 23);
            numThruSizeKB.TabIndex = 10;
            numThruSizeKB.Value = new decimal(new int[] { 1024, 0, 0, 0 });
            // 
            // labelThruAttempts
            // 
            labelThruAttempts.AutoSize = true;
            labelThruAttempts.Location = new Point(220, 108);
            labelThruAttempts.Name = "labelThruAttempts";
            labelThruAttempts.Size = new Size(75, 15);
            labelThruAttempts.TabIndex = 11;
            labelThruAttempts.Text = "試行回数(回)";
            // 
            // numThruAttempts
            // 
            numThruAttempts.Location = new Point(302, 106);
            numThruAttempts.Margin = new Padding(2);
            numThruAttempts.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numThruAttempts.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThruAttempts.Name = "numThruAttempts";
            numThruAttempts.Size = new Size(60, 23);
            numThruAttempts.TabIndex = 12;
            numThruAttempts.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(24, 31);
            richTextBox1.Margin = new Padding(2);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(760, 33);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // textBox1
            // 
            tblOverview.SetColumnSpan(textBox1, 3);
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(80, 27);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(854, 23);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            tblOverview.SetColumnSpan(textBox2, 3);
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(80, 52);
            textBox2.Margin = new Padding(2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(854, 23);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            tblOverview.SetColumnSpan(textBox3, 3);
            textBox3.Dock = DockStyle.Fill;
            textBox3.Location = new Point(80, 77);
            textBox3.Margin = new Padding(2);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(854, 23);
            textBox3.TabIndex = 9;
            // 
            // textBox4
            // 
            tblOverview.SetColumnSpan(textBox4, 3);
            textBox4.Dock = DockStyle.Fill;
            textBox4.Location = new Point(80, 102);
            textBox4.Margin = new Padding(2);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(854, 23);
            textBox4.TabIndex = 11;
            // 
            // textBox5
            // 
            textBox5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox5.Font = new Font("Consolas", 9F);
            textBox5.Location = new Point(24, 461);
            textBox5.Margin = new Padding(2);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.ScrollBars = ScrollBars.Vertical;
            textBox5.Size = new Size(837, 96);
            textBox5.TabIndex = 4;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Location = new Point(882, 534);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(86, 23);
            button2.TabIndex = 5;
            button2.Text = "結果をコピー";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnReport
            // 
            btnReport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReport.Location = new Point(882, 507);
            btnReport.Margin = new Padding(2);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(86, 23);
            btnReport.TabIndex = 6;
            btnReport.Text = "レポート保存";
            btnReport.UseVisualStyleBackColor = true;
            // 
            // tabMain
            // 
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Controls.Add(tabOverview);
            tabMain.Controls.Add(tabVariants);
            tabMain.Controls.Add(tabContinuity);
            tabMain.Controls.Add(tabHeaders);
            tabMain.Controls.Add(tabHistory);
            tabMain.Location = new Point(24, 72);
            tabMain.Margin = new Padding(2);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(944, 385);
            tabMain.TabIndex = 6;
            // 
            // tabOverview
            // 
            tabOverview.Controls.Add(tblOverview);
            tabOverview.Location = new Point(4, 24);
            tabOverview.Margin = new Padding(2);
            tabOverview.Name = "tabOverview";
            tabOverview.Size = new Size(936, 357);
            tabOverview.TabIndex = 0;
            tabOverview.Text = "概要";
            tabOverview.UseVisualStyleBackColor = true;
            // 
            // tblOverview
            // 
            tblOverview.ColumnCount = 4;
            tblOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            tblOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tblOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
            tblOverview.Controls.Add(labelReady, 0, 0);
            tblOverview.Controls.Add(txtReady, 1, 0);
            tblOverview.Controls.Add(txtLatency, 3, 0);
            tblOverview.Controls.Add(labelStop, 0, 1);
            tblOverview.Controls.Add(textBox1, 1, 1);
            tblOverview.Controls.Add(labelSpeed, 0, 2);
            tblOverview.Controls.Add(textBox2, 1, 2);
            tblOverview.Controls.Add(labelCORS, 0, 3);
            tblOverview.Controls.Add(textBox3, 1, 3);
            tblOverview.Controls.Add(labelRange, 0, 4);
            tblOverview.Controls.Add(textBox4, 1, 4);
            tblOverview.Controls.Add(labelLatency, 2, 0);
            tblOverview.Dock = DockStyle.Fill;
            tblOverview.Location = new Point(0, 0);
            tblOverview.Margin = new Padding(2);
            tblOverview.Name = "tblOverview";
            tblOverview.RowCount = 5;
            tblOverview.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblOverview.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblOverview.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblOverview.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblOverview.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblOverview.Size = new Size(936, 357);
            tblOverview.TabIndex = 0;
            // 
            // labelReady
            // 
            labelReady.AutoSize = true;
            labelReady.Location = new Point(2, 0);
            labelReady.Margin = new Padding(2, 0, 2, 0);
            labelReady.Name = "labelReady";
            labelReady.Size = new Size(43, 15);
            labelReady.TabIndex = 0;
            labelReady.Text = "READY";
            // 
            // txtReady
            // 
            txtReady.Dock = DockStyle.Fill;
            txtReady.Location = new Point(80, 2);
            txtReady.Margin = new Padding(2);
            txtReady.Name = "txtReady";
            txtReady.ReadOnly = true;
            txtReady.Size = new Size(686, 23);
            txtReady.TabIndex = 1;
            // 
            // txtLatency
            // 
            txtLatency.Dock = DockStyle.Fill;
            txtLatency.Location = new Point(840, 2);
            txtLatency.Margin = new Padding(2);
            txtLatency.Name = "txtLatency";
            txtLatency.ReadOnly = true;
            txtLatency.Size = new Size(94, 23);
            txtLatency.TabIndex = 3;
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(2, 25);
            labelStop.Margin = new Padding(2, 0, 2, 0);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(55, 15);
            labelStop.TabIndex = 4;
            labelStop.Text = "停止検知";
            // 
            // labelSpeed
            // 
            labelSpeed.AutoSize = true;
            labelSpeed.Location = new Point(2, 50);
            labelSpeed.Margin = new Padding(2, 0, 2, 0);
            labelSpeed.Name = "labelSpeed";
            labelSpeed.Size = new Size(31, 15);
            labelSpeed.TabIndex = 6;
            labelSpeed.Text = "速度";
            // 
            // labelCORS
            // 
            labelCORS.AutoSize = true;
            labelCORS.Location = new Point(2, 75);
            labelCORS.Margin = new Padding(2, 0, 2, 0);
            labelCORS.Name = "labelCORS";
            labelCORS.Size = new Size(36, 15);
            labelCORS.TabIndex = 8;
            labelCORS.Text = "CORS";
            // 
            // labelRange
            // 
            labelRange.AutoSize = true;
            labelRange.Location = new Point(2, 100);
            labelRange.Margin = new Padding(2, 0, 2, 0);
            labelRange.Name = "labelRange";
            labelRange.Size = new Size(40, 15);
            labelRange.TabIndex = 10;
            labelRange.Text = "Range";
            // 
            // labelLatency
            // 
            labelLatency.AutoSize = true;
            labelLatency.Location = new Point(770, 0);
            labelLatency.Margin = new Padding(2, 0, 2, 0);
            labelLatency.Name = "labelLatency";
            labelLatency.Size = new Size(63, 15);
            labelLatency.TabIndex = 2;
            labelLatency.Text = "遅延(推定)";
            // 
            // tabVariants
            // 
            tabVariants.Controls.Add(gridVariants);
            tabVariants.Location = new Point(4, 24);
            tabVariants.Margin = new Padding(2);
            tabVariants.Name = "tabVariants";
            tabVariants.Size = new Size(936, 357);
            tabVariants.TabIndex = 1;
            tabVariants.Text = "ABRラダー";
            tabVariants.UseVisualStyleBackColor = true;
            // 
            // gridVariants
            // 
            gridVariants.AllowUserToAddRows = false;
            gridVariants.AllowUserToDeleteRows = false;
            gridVariants.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridVariants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVariants.Location = new Point(8, 7);
            gridVariants.Margin = new Padding(2);
            gridVariants.Name = "gridVariants";
            gridVariants.ReadOnly = true;
            gridVariants.RowHeadersVisible = false;
            gridVariants.Size = new Size(884, 288);
            gridVariants.TabIndex = 0;
            // 
            // tabContinuity
            // 
            tabContinuity.Controls.Add(labelContinuityDepth);
            tabContinuity.Controls.Add(numContinuityDepth);
            tabContinuity.Controls.Add(chkIncludeParts);
            tabContinuity.Controls.Add(gridContinuity);
            tabContinuity.Location = new Point(4, 24);
            tabContinuity.Margin = new Padding(2);
            tabContinuity.Name = "tabContinuity";
            tabContinuity.Size = new Size(936, 357);
            tabContinuity.TabIndex = 2;
            tabContinuity.Text = "セグメント連続性";
            tabContinuity.UseVisualStyleBackColor = true;
            // 
            // labelContinuityDepth
            // 
            labelContinuityDepth.AutoSize = true;
            labelContinuityDepth.Location = new Point(8, 10);
            labelContinuityDepth.Margin = new Padding(2, 0, 2, 0);
            labelContinuityDepth.Name = "labelContinuityDepth";
            labelContinuityDepth.Size = new Size(85, 15);
            labelContinuityDepth.TabIndex = 0;
            labelContinuityDepth.Text = "直近セグメント数";
            // 
            // numContinuityDepth
            // 
            numContinuityDepth.Location = new Point(97, 8);
            numContinuityDepth.Margin = new Padding(2);
            numContinuityDepth.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numContinuityDepth.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numContinuityDepth.Name = "numContinuityDepth";
            numContinuityDepth.Size = new Size(84, 23);
            numContinuityDepth.TabIndex = 1;
            numContinuityDepth.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // chkIncludeParts
            // 
            chkIncludeParts.AutoSize = true;
            chkIncludeParts.Location = new Point(189, 9);
            chkIncludeParts.Margin = new Padding(2);
            chkIncludeParts.Name = "chkIncludeParts";
            chkIncludeParts.Size = new Size(140, 19);
            chkIncludeParts.TabIndex = 2;
            chkIncludeParts.Text = "PARTを含める(LL-HLS)";
            // 
            // gridContinuity
            // 
            gridContinuity.AllowUserToAddRows = false;
            gridContinuity.AllowUserToDeleteRows = false;
            gridContinuity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridContinuity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridContinuity.Location = new Point(8, 36);
            gridContinuity.Margin = new Padding(2);
            gridContinuity.Name = "gridContinuity";
            gridContinuity.ReadOnly = true;
            gridContinuity.RowHeadersVisible = false;
            gridContinuity.Size = new Size(884, 266);
            gridContinuity.TabIndex = 3;
            // 
            // tabHeaders
            // 
            tabHeaders.Controls.Add(labelUA);
            tabHeaders.Controls.Add(cmbUserAgent);
            tabHeaders.Controls.Add(btnPreflight);
            tabHeaders.Controls.Add(labelAuth);
            tabHeaders.Controls.Add(txtAuth);
            tabHeaders.Controls.Add(labelRef);
            tabHeaders.Controls.Add(txtReferer);
            tabHeaders.Controls.Add(labelCookie);
            tabHeaders.Controls.Add(txtCookie);
            tabHeaders.Controls.Add(gridHeaders);
            tabHeaders.Controls.Add(labelThruAttempts);
            tabHeaders.Controls.Add(numThruAttempts);
            tabHeaders.Controls.Add(labelThruSizeKB);
            tabHeaders.Controls.Add(numThruSizeKB);
            tabHeaders.Location = new Point(4, 24);
            tabHeaders.Margin = new Padding(2);
            tabHeaders.Name = "tabHeaders";
            tabHeaders.Size = new Size(936, 357);
            tabHeaders.TabIndex = 3;
            tabHeaders.Text = "HTTPヘッダー";
            tabHeaders.UseVisualStyleBackColor = true;
            // 
            // labelUA
            // 
            labelUA.AutoSize = true;
            labelUA.Location = new Point(8, 10);
            labelUA.Margin = new Padding(2, 0, 2, 0);
            labelUA.Name = "labelUA";
            labelUA.Size = new Size(67, 15);
            labelUA.TabIndex = 0;
            labelUA.Text = "User-Agent";
            // 
            // cmbUserAgent
            // 
            cmbUserAgent.Location = new Point(90, 7);
            cmbUserAgent.Margin = new Padding(2);
            cmbUserAgent.Name = "cmbUserAgent";
            cmbUserAgent.Size = new Size(183, 23);
            cmbUserAgent.TabIndex = 1;
            // 
            // btnPreflight
            // 
            btnPreflight.Location = new Point(277, 7);
            btnPreflight.Margin = new Padding(2);
            btnPreflight.Name = "btnPreflight";
            btnPreflight.Size = new Size(70, 23);
            btnPreflight.TabIndex = 2;
            btnPreflight.Text = "プリフライト";
            // 
            // labelAuth
            // 
            labelAuth.AutoSize = true;
            labelAuth.Location = new Point(8, 34);
            labelAuth.Name = "labelAuth";
            labelAuth.Size = new Size(79, 15);
            labelAuth.TabIndex = 3;
            labelAuth.Text = "Authorization";
            // 
            // txtAuth
            // 
            txtAuth.Location = new Point(90, 31);
            txtAuth.Name = "txtAuth";
            txtAuth.Size = new Size(450, 23);
            txtAuth.TabIndex = 4;
            // 
            // labelRef
            // 
            labelRef.AutoSize = true;
            labelRef.Location = new Point(8, 59);
            labelRef.Name = "labelRef";
            labelRef.Size = new Size(44, 15);
            labelRef.TabIndex = 5;
            labelRef.Text = "Referer";
            // 
            // txtReferer
            // 
            txtReferer.Location = new Point(90, 56);
            txtReferer.Name = "txtReferer";
            txtReferer.Size = new Size(450, 23);
            txtReferer.TabIndex = 6;
            // 
            // labelCookie
            // 
            labelCookie.AutoSize = true;
            labelCookie.Location = new Point(8, 84);
            labelCookie.Name = "labelCookie";
            labelCookie.Size = new Size(43, 15);
            labelCookie.TabIndex = 7;
            labelCookie.Text = "Cookie";
            // 
            // txtCookie
            // 
            txtCookie.Location = new Point(90, 81);
            txtCookie.Name = "txtCookie";
            txtCookie.Size = new Size(450, 23);
            txtCookie.TabIndex = 8;
            // 
            // gridHeaders
            // 
            gridHeaders.AllowUserToAddRows = false;
            gridHeaders.AllowUserToDeleteRows = false;
            gridHeaders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHeaders.Location = new Point(8, 162);
            gridHeaders.Margin = new Padding(2);
            gridHeaders.Name = "gridHeaders";
            gridHeaders.ReadOnly = true;
            gridHeaders.RowHeadersVisible = false;
            gridHeaders.Size = new Size(884, 200);
            gridHeaders.TabIndex = 3;
            // 
            // tabHistory
            // 
            tabHistory.Controls.Add(gridHistory);
            tabHistory.Controls.Add(btnRerun);
            tabHistory.Controls.Add(btnExport);
            tabHistory.Location = new Point(4, 24);
            tabHistory.Margin = new Padding(2);
            tabHistory.Name = "tabHistory";
            tabHistory.Size = new Size(936, 357);
            tabHistory.TabIndex = 4;
            tabHistory.Text = "履歴";
            tabHistory.UseVisualStyleBackColor = true;
            // 
            // gridHistory
            // 
            gridHistory.AllowUserToAddRows = false;
            gridHistory.AllowUserToDeleteRows = false;
            gridHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHistory.Location = new Point(8, 7);
            gridHistory.Margin = new Padding(2);
            gridHistory.Name = "gridHistory";
            gridHistory.ReadOnly = true;
            gridHistory.RowHeadersVisible = false;
            gridHistory.Size = new Size(920, 312);
            gridHistory.TabIndex = 0;
            // 
            // btnRerun
            // 
            btnRerun.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRerun.Location = new Point(8, 326);
            btnRerun.Margin = new Padding(2);
            btnRerun.Name = "btnRerun";
            btnRerun.Size = new Size(70, 23);
            btnRerun.TabIndex = 1;
            btnRerun.Text = "再実行";
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExport.Location = new Point(83, 326);
            btnExport.Margin = new Padding(2);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(86, 23);
            btnExport.TabIndex = 2;
            btnExport.Text = "エクスポート";
            // 
            // pbRunning
            // 
            pbRunning.Location = new Point(0, 0);
            pbRunning.Name = "pbRunning";
            pbRunning.Size = new Size(100, 23);
            pbRunning.TabIndex = 0;
            // 
            // MainForm
            // 
            ClientSize = new Size(998, 576);
            Controls.Add(pbRunning);
            Controls.Add(btnReport);
            Controls.Add(tabMain);
            Controls.Add(button2);
            Controls.Add(textBox5);
            Controls.Add(richTextBox1);
            Controls.Add(button1);
            Margin = new Padding(2);
            MinimumSize = new Size(620, 380);
            Name = "MainForm";
            Text = "HLS診断ツール";
            ((System.ComponentModel.ISupportInitialize)numThruSizeKB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThruAttempts).EndInit();
            tabMain.ResumeLayout(false);
            tabOverview.ResumeLayout(false);
            tblOverview.ResumeLayout(false);
            tblOverview.PerformLayout();
            tabVariants.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridVariants).EndInit();
            tabContinuity.ResumeLayout(false);
            tabContinuity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numContinuityDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridContinuity).EndInit();
            tabHeaders.ResumeLayout(false);
            tabHeaders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridHeaders).EndInit();
            tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox richTextBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button button2;
        private TabControl tabMain;
        private TabPage tabOverview;
        private TabPage tabVariants;
        private TabPage tabContinuity;
        private TabPage tabHeaders;
        private TabPage tabHistory;
        private Label labelReady;
        private TableLayoutPanel tblOverview;
        private TextBox txtReady;
        private Label labelLatency;
        private TextBox txtLatency;
        private Label labelStop;
        private Label labelSpeed;
        private Label labelCORS;
        private Label labelRange;
        private DataGridView gridVariants;
        private DataGridView gridContinuity;
        private Label labelContinuityDepth;
        private NumericUpDown numContinuityDepth;
        private CheckBox chkIncludeParts;
        private DataGridView gridHeaders;
        private Label labelAuth;
        private TextBox txtAuth;
        private Label labelRef;
        private TextBox txtReferer;
        private Label labelCookie;
        private TextBox txtCookie;
        private Label labelUA;
        private ComboBox cmbUserAgent;
        private Button btnPreflight;
        private DataGridView gridHistory;
        private Button btnRerun;
        private Button btnExport;
        private Button btnReport;
        private ProgressBar pbRunning;
        private Label labelThruSizeKB;
        private NumericUpDown numThruSizeKB;
        private Label labelThruAttempts;
        private NumericUpDown numThruAttempts;
    }
}
