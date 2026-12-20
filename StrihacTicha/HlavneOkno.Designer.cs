namespace StrihacTicha
{
    partial class HlavneOkno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Tento kód popisuje rozloženie okna (pozície, veľkosti a texty komponentov).
        // Dá sa upravovať aj vizuálne v návrhári Visual Studia (dvojklik na HlavneOkno.cs).
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuSubor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOtvorit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExportovat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOddelovac = new System.Windows.Forms.ToolStripSeparator();
            this.menuKoniec = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPomoc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAkoToFunguje = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOAplikacii = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStav = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnOtvorit = new System.Windows.Forms.Button();
            this.lblSubor = new System.Windows.Forms.Label();
            this.pbVlna = new System.Windows.Forms.PictureBox();
            this.grpNastavenia = new System.Windows.Forms.GroupBox();
            this.lblPrah = new System.Windows.Forms.Label();
            this.tbPrah = new System.Windows.Forms.TrackBar();
            this.btnAuto = new System.Windows.Forms.Button();
            this.lblAnalyza = new System.Windows.Forms.Label();
            this.lblMinTicho = new System.Windows.Forms.Label();
            this.nudMinTicho = new System.Windows.Forms.NumericUpDown();
            this.lblRezerva = new System.Windows.Forms.Label();
            this.nudRezerva = new System.Windows.Forms.NumericUpDown();
            this.grpVysledok = new System.Windows.Forms.GroupBox();
            this.lblPovodna = new System.Windows.Forms.Label();
            this.lblNova = new System.Windows.Forms.Label();
            this.lblUspora = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.lblUseky = new System.Windows.Forms.Label();
            this.dgvUseky = new System.Windows.Forms.DataGridView();
            this.colVystrihnut = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colOd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDlzka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblKvalita = new System.Windows.Forms.Label();
            this.cmbKvalita = new System.Windows.Forms.ComboBox();
            this.chkOtvoritPriecinok = new System.Windows.Forms.CheckBox();
            this.chkHlasitost = new System.Windows.Forms.CheckBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnExport = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.bwNacitanie = new System.ComponentModel.BackgroundWorker();
            this.bwExport = new System.ComponentModel.BackgroundWorker();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbVlna)).BeginInit();
            this.grpNastavenia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbPrah)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinTicho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRezerva)).BeginInit();
            this.grpVysledok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUseky)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSubor,
            this.menuPomoc});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1000, 24);
            this.menuStrip.TabIndex = 0;
            //
            // menuSubor
            //
            this.menuSubor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOtvorit,
            this.menuExportovat,
            this.menuOddelovac,
            this.menuKoniec});
            this.menuSubor.Name = "menuSubor";
            this.menuSubor.Size = new System.Drawing.Size(50, 20);
            this.menuSubor.Text = "&Súbor";
            //
            // menuOtvorit
            //
            this.menuOtvorit.Name = "menuOtvorit";
            this.menuOtvorit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.menuOtvorit.Size = new System.Drawing.Size(220, 22);
            this.menuOtvorit.Text = "&Otvoriť video...";
            this.menuOtvorit.Click += new System.EventHandler(this.menuOtvorit_Click);
            //
            // menuExportovat
            //
            this.menuExportovat.Name = "menuExportovat";
            this.menuExportovat.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.menuExportovat.Size = new System.Drawing.Size(220, 22);
            this.menuExportovat.Text = "&Exportovať video...";
            this.menuExportovat.Click += new System.EventHandler(this.menuExportovat_Click);
            //
            // menuOddelovac
            //
            this.menuOddelovac.Name = "menuOddelovac";
            this.menuOddelovac.Size = new System.Drawing.Size(217, 6);
            //
            // menuKoniec
            //
            this.menuKoniec.Name = "menuKoniec";
            this.menuKoniec.Size = new System.Drawing.Size(220, 22);
            this.menuKoniec.Text = "&Koniec";
            this.menuKoniec.Click += new System.EventHandler(this.menuKoniec_Click);
            //
            // menuPomoc
            //
            this.menuPomoc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAkoToFunguje,
            this.menuOAplikacii});
            this.menuPomoc.Name = "menuPomoc";
            this.menuPomoc.Size = new System.Drawing.Size(57, 20);
            this.menuPomoc.Text = "&Pomoc";
            //
            // menuAkoToFunguje
            //
            this.menuAkoToFunguje.Name = "menuAkoToFunguje";
            this.menuAkoToFunguje.Size = new System.Drawing.Size(180, 22);
            this.menuAkoToFunguje.Text = "Ako to funguje";
            this.menuAkoToFunguje.Click += new System.EventHandler(this.menuAkoToFunguje_Click);
            //
            // menuOAplikacii
            //
            this.menuOAplikacii.Name = "menuOAplikacii";
            this.menuOAplikacii.Size = new System.Drawing.Size(180, 22);
            this.menuOAplikacii.Text = "O aplikácii";
            this.menuOAplikacii.Click += new System.EventHandler(this.menuOAplikacii_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStav});
            this.statusStrip.Location = new System.Drawing.Point(0, 668);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.TabIndex = 20;
            //
            // lblStav
            //
            this.lblStav.Name = "lblStav";
            this.lblStav.Size = new System.Drawing.Size(985, 17);
            this.lblStav.Spring = true;
            this.lblStav.Text = "Spúšťam...";
            this.lblStav.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnOtvorit
            //
            this.btnOtvorit.Location = new System.Drawing.Point(12, 34);
            this.btnOtvorit.Name = "btnOtvorit";
            this.btnOtvorit.Size = new System.Drawing.Size(160, 34);
            this.btnOtvorit.TabIndex = 1;
            this.btnOtvorit.Text = "Otvoriť video...";
            this.toolTip.SetToolTip(this.btnOtvorit, "Vyber video (MP4, MOV, MKV, AVI, WEBM). Video môžeš aj pretiahnuť do okna.");
            this.btnOtvorit.UseVisualStyleBackColor = true;
            this.btnOtvorit.Click += new System.EventHandler(this.btnOtvorit_Click);
            //
            // lblSubor
            //
            this.lblSubor.AutoSize = true;
            this.lblSubor.Location = new System.Drawing.Point(185, 43);
            this.lblSubor.Name = "lblSubor";
            this.lblSubor.Size = new System.Drawing.Size(300, 15);
            this.lblSubor.TabIndex = 2;
            this.lblSubor.Text = "Žiadne video - otvor súbor alebo ho pretiahni do okna";
            //
            // pbVlna
            //
            this.pbVlna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(34)))));
            this.pbVlna.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbVlna.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbVlna.Location = new System.Drawing.Point(12, 76);
            this.pbVlna.Name = "pbVlna";
            this.pbVlna.Size = new System.Drawing.Size(976, 190);
            this.pbVlna.TabIndex = 3;
            this.pbVlna.TabStop = false;
            this.toolTip.SetToolTip(this.pbVlna, "Červené = vystrihne sa. Klik = vyber miesto, dvojklik = prepni strih.");
            this.pbVlna.Paint += new System.Windows.Forms.PaintEventHandler(this.pbVlna_Paint);
            this.pbVlna.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbVlna_MouseClick);
            this.pbVlna.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pbVlna_MouseDoubleClick);
            //
            // grpNastavenia
            //
            this.grpNastavenia.Controls.Add(this.lblPrah);
            this.grpNastavenia.Controls.Add(this.tbPrah);
            this.grpNastavenia.Controls.Add(this.btnAuto);
            this.grpNastavenia.Controls.Add(this.lblAnalyza);
            this.grpNastavenia.Controls.Add(this.lblMinTicho);
            this.grpNastavenia.Controls.Add(this.nudMinTicho);
            this.grpNastavenia.Controls.Add(this.lblRezerva);
            this.grpNastavenia.Controls.Add(this.nudRezerva);
            this.grpNastavenia.Location = new System.Drawing.Point(12, 280);
            this.grpNastavenia.Name = "grpNastavenia";
            this.grpNastavenia.Size = new System.Drawing.Size(400, 230);
            this.grpNastavenia.TabIndex = 4;
            this.grpNastavenia.TabStop = false;
            this.grpNastavenia.Text = "Nastavenia hľadania ticha";
            //
            // lblPrah
            //
            this.lblPrah.AutoSize = true;
            this.lblPrah.Location = new System.Drawing.Point(15, 28);
            this.lblPrah.Name = "lblPrah";
            this.lblPrah.Size = new System.Drawing.Size(250, 15);
            this.lblPrah.TabIndex = 0;
            this.lblPrah.Text = "Prah ticha:";
            //
            // tbPrah
            //
            this.tbPrah.LargeChange = 5;
            this.tbPrah.Location = new System.Drawing.Point(12, 50);
            this.tbPrah.Maximum = -15;
            this.tbPrah.Minimum = -60;
            this.tbPrah.Name = "tbPrah";
            this.tbPrah.Size = new System.Drawing.Size(360, 45);
            this.tbPrah.TabIndex = 1;
            this.tbPrah.TickFrequency = 5;
            this.toolTip.SetToolTip(this.tbPrah, "Doľava = za ticho sa berie len úplné ticho. Doprava = aj tichšie zvuky a šum.");
            this.tbPrah.Value = -35;
            this.tbPrah.ValueChanged += new System.EventHandler(this.tbPrah_ValueChanged);
            //
            // btnAuto
            // 
            this.btnAuto.Location = new System.Drawing.Point(15, 98);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(170, 32);
            this.btnAuto.TabIndex = 2;
            this.btnAuto.Text = "Zistiť prah automaticky";
            this.toolTip.SetToolTip(this.btnAuto, "Aplikácia zanalyzuje zvuk, zistí hladinu šumu a reči a nastaví prah medzi ne.");
            this.btnAuto.UseVisualStyleBackColor = true;
            this.btnAuto.Click += new System.EventHandler(this.btnAuto_Click);
            // 
            // lblAnalyza
            // 
            this.lblAnalyza.ForeColor = System.Drawing.Color.DimGray;
            this.lblAnalyza.Location = new System.Drawing.Point(195, 96);
            this.lblAnalyza.Name = "lblAnalyza";
            this.lblAnalyza.Size = new System.Drawing.Size(195, 36);
            this.lblAnalyza.TabIndex = 3;
            // 
            // lblMinTicho
            //
            this.lblMinTicho.AutoSize = true;
            this.lblMinTicho.Location = new System.Drawing.Point(15, 145);
            this.lblMinTicho.Name = "lblMinTicho";
            this.lblMinTicho.Size = new System.Drawing.Size(180, 15);
            this.lblMinTicho.TabIndex = 4;
            this.lblMinTicho.Text = "Minimálna dĺžka ticha (s):";
            //
            // nudMinTicho
            //
            this.nudMinTicho.DecimalPlaces = 1;
            this.nudMinTicho.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudMinTicho.Location = new System.Drawing.Point(250, 142);
            this.nudMinTicho.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudMinTicho.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            this.nudMinTicho.Name = "nudMinTicho";
            this.nudMinTicho.Size = new System.Drawing.Size(80, 23);
            this.nudMinTicho.TabIndex = 5;
            this.toolTip.SetToolTip(this.nudMinTicho, "Kratšie pauzy (napr. medzi slovami) sa nestrihajú.");
            this.nudMinTicho.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudMinTicho.ValueChanged += new System.EventHandler(this.nastavenie_ValueChanged);
            //
            // lblRezerva
            //
            this.lblRezerva.AutoSize = true;
            this.lblRezerva.Location = new System.Drawing.Point(15, 185);
            this.lblRezerva.Name = "lblRezerva";
            this.lblRezerva.Size = new System.Drawing.Size(180, 15);
            this.lblRezerva.TabIndex = 6;
            this.lblRezerva.Text = "Rezerva okolo reči (s):";
            //
            // nudRezerva
            //
            this.nudRezerva.DecimalPlaces = 2;
            this.nudRezerva.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.nudRezerva.Location = new System.Drawing.Point(250, 182);
            this.nudRezerva.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRezerva.Name = "nudRezerva";
            this.nudRezerva.Size = new System.Drawing.Size(80, 23);
            this.nudRezerva.TabIndex = 7;
            this.toolTip.SetToolTip(this.nudRezerva, "Koľko ticha nechať pred a po reči, aby strih neodsekol začiatok alebo koniec slova.");
            this.nudRezerva.Value = new decimal(new int[] {
            10,
            0,
            0,
            131072});
            this.nudRezerva.ValueChanged += new System.EventHandler(this.nastavenie_ValueChanged);
            //
            // grpVysledok
            //
            this.grpVysledok.Controls.Add(this.lblPovodna);
            this.grpVysledok.Controls.Add(this.lblNova);
            this.grpVysledok.Controls.Add(this.lblUspora);
            this.grpVysledok.Location = new System.Drawing.Point(12, 518);
            this.grpVysledok.Name = "grpVysledok";
            this.grpVysledok.Size = new System.Drawing.Size(400, 105);
            this.grpVysledok.TabIndex = 5;
            this.grpVysledok.TabStop = false;
            this.grpVysledok.Text = "Výsledok";
            //
            // lblPovodna
            //
            this.lblPovodna.AutoSize = true;
            this.lblPovodna.Location = new System.Drawing.Point(15, 25);
            this.lblPovodna.Name = "lblPovodna";
            this.lblPovodna.Size = new System.Drawing.Size(100, 15);
            this.lblPovodna.TabIndex = 0;
            this.lblPovodna.Text = "Pôvodná dĺžka: -";
            //
            // lblNova
            //
            this.lblNova.AutoSize = true;
            this.lblNova.Location = new System.Drawing.Point(15, 50);
            this.lblNova.Name = "lblNova";
            this.lblNova.Size = new System.Drawing.Size(80, 15);
            this.lblNova.TabIndex = 1;
            this.lblNova.Text = "Po strihu: -";
            //
            // lblUspora
            //
            this.lblUspora.AutoSize = true;
            this.lblUspora.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUspora.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblUspora.Location = new System.Drawing.Point(15, 75);
            this.lblUspora.Name = "lblUspora";
            this.lblUspora.Size = new System.Drawing.Size(80, 19);
            this.lblUspora.TabIndex = 2;
            this.lblUspora.Text = "Ušetríš: -";
            //
            // lblTip
            //
            this.lblTip.ForeColor = System.Drawing.Color.Gray;
            this.lblTip.Location = new System.Drawing.Point(12, 630);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(400, 34);
            this.lblTip.TabIndex = 6;
            this.lblTip.Text = "Tip: klik na vlnu = výber miesta, dvojklik = vystrihnúť / nechať.";
            //
            // lblUseky
            //
            this.lblUseky.Location = new System.Drawing.Point(430, 282);
            this.lblUseky.Name = "lblUseky";
            this.lblUseky.Size = new System.Drawing.Size(558, 18);
            this.lblUseky.TabIndex = 7;
            this.lblUseky.Text = "Tiché miesta:";
            //
            // dgvUseky
            //
            this.dgvUseky.AllowUserToAddRows = false;
            this.dgvUseky.AllowUserToDeleteRows = false;
            this.dgvUseky.AllowUserToResizeRows = false;
            this.dgvUseky.BackgroundColor = System.Drawing.Color.White;
            this.dgvUseky.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUseky.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVystrihnut,
            this.colOd,
            this.colDo,
            this.colDlzka});
            this.dgvUseky.Location = new System.Drawing.Point(430, 305);
            this.dgvUseky.MultiSelect = false;
            this.dgvUseky.Name = "dgvUseky";
            this.dgvUseky.RowHeadersVisible = false;
            this.dgvUseky.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUseky.Size = new System.Drawing.Size(558, 228);
            this.dgvUseky.TabIndex = 8;
            this.dgvUseky.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUseky_CellValueChanged);
            this.dgvUseky.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvUseky_CurrentCellDirtyStateChanged);
            this.dgvUseky.SelectionChanged += new System.EventHandler(this.dgvUseky_SelectionChanged);
            //
            // colVystrihnut
            //
            this.colVystrihnut.HeaderText = "Vystrihnúť";
            this.colVystrihnut.Name = "colVystrihnut";
            this.colVystrihnut.Width = 90;
            //
            // colOd
            //
            this.colOd.HeaderText = "Od";
            this.colOd.Name = "colOd";
            this.colOd.ReadOnly = true;
            this.colOd.Width = 140;
            //
            // colDo
            //
            this.colDo.HeaderText = "Do";
            this.colDo.Name = "colDo";
            this.colDo.ReadOnly = true;
            this.colDo.Width = 140;
            //
            // colDlzka
            //
            this.colDlzka.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDlzka.HeaderText = "Dĺžka ticha";
            this.colDlzka.Name = "colDlzka";
            this.colDlzka.ReadOnly = true;
            //
            // lblKvalita
            //
            this.lblKvalita.AutoSize = true;
            this.lblKvalita.Location = new System.Drawing.Point(430, 549);
            this.lblKvalita.Name = "lblKvalita";
            this.lblKvalita.Size = new System.Drawing.Size(95, 15);
            this.lblKvalita.TabIndex = 9;
            this.lblKvalita.Text = "Kvalita exportu:";
            //
            // cmbKvalita
            //
            this.cmbKvalita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKvalita.Items.AddRange(new object[] {
            "Rýchly export (nižšia kvalita)",
            "Štandardný",
            "Vysoká kvalita (pomalší)"});
            this.cmbKvalita.Location = new System.Drawing.Point(535, 545);
            this.cmbKvalita.Name = "cmbKvalita";
            this.cmbKvalita.Size = new System.Drawing.Size(210, 23);
            this.cmbKvalita.TabIndex = 10;
            this.toolTip.SetToolTip(this.cmbKvalita, "Vyššia kvalita = krajší obraz, ale export trvá dlhšie.");
            //
            // chkOtvoritPriecinok
            //
            this.chkOtvoritPriecinok.AutoSize = true;
            this.chkOtvoritPriecinok.Checked = true;
            this.chkOtvoritPriecinok.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOtvoritPriecinok.Location = new System.Drawing.Point(765, 547);
            this.chkOtvoritPriecinok.Name = "chkOtvoritPriecinok";
            this.chkOtvoritPriecinok.Size = new System.Drawing.Size(190, 19);
            this.chkOtvoritPriecinok.TabIndex = 11;
            this.chkOtvoritPriecinok.Text = "Po exporte otvoriť priečinok";
            this.chkOtvoritPriecinok.UseVisualStyleBackColor = true;
            //
            // chkHlasitost
            // 
            this.chkHlasitost.AutoSize = true;
            this.chkHlasitost.Checked = true;
            this.chkHlasitost.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHlasitost.Location = new System.Drawing.Point(430, 578);
            this.chkHlasitost.Name = "chkHlasitost";
            this.chkHlasitost.Size = new System.Drawing.Size(260, 19);
            this.chkHlasitost.TabIndex = 14;
            this.chkHlasitost.Text = "Vyrovnať hlasitosť (ako YouTube, -14 LUFS)";
            this.toolTip.SetToolTip(this.chkHlasitost, "Tiché video zosilní a príliš hlasné stíši na štandardnú hlasitosť.");
            this.chkHlasitost.UseVisualStyleBackColor = true;
            // 
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(430, 612);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(400, 30);
            this.progressBar.TabIndex = 12;
            //
            // btnExport
            //
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExport.Location = new System.Drawing.Point(845, 606);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(143, 42);
            this.btnExport.TabIndex = 13;
            this.btnExport.Text = "Exportovať video";
            this.toolTip.SetToolTip(this.btnExport, "Vytvorí nové video bez červených (tichých) miest.");
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // openFileDialog
            //
            this.openFileDialog.Filter = "Videá|*.mp4;*.mov;*.mkv;*.avi;*.webm;*.m4v|Všetky súbory|*.*";
            this.openFileDialog.Title = "Vyber video";
            //
            // saveFileDialog
            //
            this.saveFileDialog.DefaultExt = "mp4";
            this.saveFileDialog.Filter = "Video MP4|*.mp4";
            this.saveFileDialog.Title = "Uložiť video bez ticha";
            //
            // bwNacitanie
            //
            this.bwNacitanie.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bwNacitanie_DoWork);
            this.bwNacitanie.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bwNacitanie_RunWorkerCompleted);
            //
            // bwExport
            //
            this.bwExport.WorkerReportsProgress = true;
            this.bwExport.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bwExport_DoWork);
            this.bwExport.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bwExport_ProgressChanged);
            this.bwExport.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bwExport_RunWorkerCompleted);
            //
            // errorProvider
            //
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // HlavneOkno
            //
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 690);
            this.Controls.Add(this.btnOtvorit);
            this.Controls.Add(this.lblSubor);
            this.Controls.Add(this.pbVlna);
            this.Controls.Add(this.grpNastavenia);
            this.Controls.Add(this.grpVysledok);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.lblUseky);
            this.Controls.Add(this.dgvUseky);
            this.Controls.Add(this.lblKvalita);
            this.Controls.Add(this.cmbKvalita);
            this.Controls.Add(this.chkOtvoritPriecinok);
            this.Controls.Add(this.chkHlasitost);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.Name = "HlavneOkno";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Strihač ticha - automatické vystrihovanie tichých miest z videa";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HlavneOkno_FormClosing);
            this.Shown += new System.EventHandler(this.HlavneOkno_Shown);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.HlavneOkno_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.HlavneOkno_DragEnter);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbVlna)).EndInit();
            this.grpNastavenia.ResumeLayout(false);
            this.grpNastavenia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbPrah)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinTicho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRezerva)).EndInit();
            this.grpVysledok.ResumeLayout(false);
            this.grpVysledok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUseky)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuSubor;
        private System.Windows.Forms.ToolStripMenuItem menuOtvorit;
        private System.Windows.Forms.ToolStripMenuItem menuExportovat;
        private System.Windows.Forms.ToolStripSeparator menuOddelovac;
        private System.Windows.Forms.ToolStripMenuItem menuKoniec;
        private System.Windows.Forms.ToolStripMenuItem menuPomoc;
        private System.Windows.Forms.ToolStripMenuItem menuAkoToFunguje;
        private System.Windows.Forms.ToolStripMenuItem menuOAplikacii;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStav;
        private System.Windows.Forms.Button btnOtvorit;
        private System.Windows.Forms.Label lblSubor;
        private System.Windows.Forms.PictureBox pbVlna;
        private System.Windows.Forms.GroupBox grpNastavenia;
        private System.Windows.Forms.Label lblPrah;
        private System.Windows.Forms.TrackBar tbPrah;
        private System.Windows.Forms.Button btnAuto;
        private System.Windows.Forms.Label lblAnalyza;
        private System.Windows.Forms.Label lblMinTicho;
        private System.Windows.Forms.NumericUpDown nudMinTicho;
        private System.Windows.Forms.Label lblRezerva;
        private System.Windows.Forms.NumericUpDown nudRezerva;
        private System.Windows.Forms.GroupBox grpVysledok;
        private System.Windows.Forms.Label lblPovodna;
        private System.Windows.Forms.Label lblNova;
        private System.Windows.Forms.Label lblUspora;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Label lblUseky;
        private System.Windows.Forms.DataGridView dgvUseky;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colVystrihnut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDlzka;
        private System.Windows.Forms.Label lblKvalita;
        private System.Windows.Forms.ComboBox cmbKvalita;
        private System.Windows.Forms.CheckBox chkOtvoritPriecinok;
        private System.Windows.Forms.CheckBox chkHlasitost;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.ComponentModel.BackgroundWorker bwNacitanie;
        private System.ComponentModel.BackgroundWorker bwExport;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
