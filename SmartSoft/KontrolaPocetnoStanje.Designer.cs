namespace SmartSoft
{
    partial class KontrolaPocetnoStanje
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelUnos = new Panel();
            lblGodina = new Label();
            cmbGodina = new ComboBox();
            btnUcitaj = new Button();
            lblStatus = new Label();
            btnDodajStavku = new Button();
            btnUkloniStavku = new Button();
            panelTabela = new Panel();
            tabelaStavke = new DataGridView();
            kolonaKonto = new DataGridViewComboBoxColumn();// kreiranje celije padajuce liste..... 
            kolonaPartner = new DataGridViewComboBoxColumn();// kreiranje celije padajuce liste.... 
            kolonaDuguje = new DataGridViewTextBoxColumn();
            kolonaPotrazuje = new DataGridViewTextBoxColumn();
            panelZbir = new Panel();
            lblDuguje = new Label();
            lblUkupnoDuguje = new Label();
            lblPotrazuje = new Label();
            lblUkupnoPotrazuje = new Label();
            lblRazlika = new Label();
            lblIznosRazlike = new Label();
            btnSacuvaj = new Button();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelZaglavlje.SuspendLayout();
            panelUnos.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaStavke).BeginInit();
            panelZbir.SuspendLayout();
            SuspendLayout();
            // 
            // panelZaglavlje
            // 
            panelZaglavlje.BackColor = Color.FromArgb(24, 32, 73);
            panelZaglavlje.Controls.Add(lblNaslov);
            panelZaglavlje.Controls.Add(lblOpis);
            panelZaglavlje.Dock = DockStyle.Top;
            panelZaglavlje.Location = new Point(0, 0);
            panelZaglavlje.Name = "panelZaglavlje";
            panelZaglavlje.Size = new Size(982, 125);
            panelZaglavlje.TabIndex = 3;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(24, 15);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(300, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Početno stanje";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(900, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Unos početnih stanja po kontima i poslovnim partnerima.";
            // 
            // panelUnos
            // 
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblGodina);
            panelUnos.Controls.Add(cmbGodina);
            panelUnos.Controls.Add(btnUcitaj);
            panelUnos.Controls.Add(lblStatus);
            panelUnos.Controls.Add(btnDodajStavku);
            panelUnos.Controls.Add(btnUkloniStavku);
            panelUnos.Dock = DockStyle.Top;
            panelUnos.Location = new Point(0, 125);
            panelUnos.Name = "panelUnos";
            panelUnos.Size = new Size(982, 180);
            panelUnos.TabIndex = 0;
            // 
            // lblGodina
            // 
            lblGodina.AutoSize = true;
            lblGodina.BackColor = Color.Transparent;
            lblGodina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGodina.ForeColor = Color.White;
            lblGodina.Location = new Point(24, 15);
            lblGodina.Name = "lblGodina";
            lblGodina.Size = new Size(140, 23);
            lblGodina.TabIndex = 0;
            lblGodina.Text = "Poslovna godina";
            // 
            // cmbGodina
            // 
            cmbGodina.BackColor = Color.White;
            cmbGodina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGodina.Font = new Font("Segoe UI", 11F);
            cmbGodina.ForeColor = Color.FromArgb(24, 32, 73);
            cmbGodina.FormattingEnabled = true;
            cmbGodina.Location = new Point(28, 48);
            cmbGodina.Name = "cmbGodina";
            cmbGodina.Size = new Size(220, 33);
            cmbGodina.TabIndex = 0;
            cmbGodina.SelectedIndexChanged += cmbGodina_SelectedIndexChanged;
            // 
            // btnUcitaj
            // 
            btnUcitaj.BackColor = Color.FromArgb(220, 230, 250);
            btnUcitaj.Cursor = Cursors.Hand;
            btnUcitaj.FlatAppearance.BorderSize = 0;
            btnUcitaj.FlatStyle = FlatStyle.Flat;
            btnUcitaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUcitaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnUcitaj.Location = new Point(268, 45);
            btnUcitaj.Name = "btnUcitaj";
            btnUcitaj.Size = new Size(130, 40);
            btnUcitaj.TabIndex = 1;
            btnUcitaj.Text = "Učitaj";
            btnUcitaj.UseVisualStyleBackColor = false;
            btnUcitaj.Click += btnUcitaj_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(425, 53);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(213, 23);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Izaberite poslovnu godinu.";
            // 
            // btnDodajStavku
            // 
            btnDodajStavku.BackColor = Color.White;
            btnDodajStavku.Cursor = Cursors.Hand;
            btnDodajStavku.FlatAppearance.BorderSize = 0;
            btnDodajStavku.FlatStyle = FlatStyle.Flat;
            btnDodajStavku.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDodajStavku.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodajStavku.Location = new Point(28, 112);
            btnDodajStavku.Name = "btnDodajStavku";
            btnDodajStavku.Size = new Size(170, 44);
            btnDodajStavku.TabIndex = 2;
            btnDodajStavku.Text = "Dodaj stavku";
            btnDodajStavku.UseVisualStyleBackColor = false;
            btnDodajStavku.Click += btnDodajStavku_Click;
            // 
            // btnUkloniStavku
            // 
            btnUkloniStavku.BackColor = Color.FromArgb(253, 235, 235);
            btnUkloniStavku.Cursor = Cursors.Hand;
            btnUkloniStavku.FlatAppearance.BorderSize = 0;
            btnUkloniStavku.FlatStyle = FlatStyle.Flat;
            btnUkloniStavku.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUkloniStavku.ForeColor = Color.FromArgb(160, 40, 40);
            btnUkloniStavku.Location = new Point(218, 112);
            btnUkloniStavku.Name = "btnUkloniStavku";
            btnUkloniStavku.Size = new Size(180, 44);
            btnUkloniStavku.TabIndex = 3;
            btnUkloniStavku.Text = "Ukloni stavku";
            btnUkloniStavku.UseVisualStyleBackColor = false;
            btnUkloniStavku.Click += btnUkloniStavku_Click;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaStavke);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 305);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(982, 258);
            panelTabela.TabIndex = 1;
            // 
            // tabelaStavke
            // 
            tabelaStavke.AllowUserToAddRows = false;
            tabelaStavke.AllowUserToDeleteRows = false;
            tabelaStavke.AllowUserToResizeRows = false;
            tabelaStavke.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaStavke.BackgroundColor = Color.White;
            tabelaStavke.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            tabelaStavke.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            tabelaStavke.ColumnHeadersHeight = 46;
            tabelaStavke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabelaStavke.Columns.AddRange(new DataGridViewColumn[] { kolonaKonto, kolonaPartner, kolonaDuguje, kolonaPotrazuje }); // DODAVANJE KOLONA U TABELU
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle12.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            tabelaStavke.DefaultCellStyle = dataGridViewCellStyle12;
            tabelaStavke.Dock = DockStyle.Fill;
            tabelaStavke.EditMode = DataGridViewEditMode.EditOnEnter;
            tabelaStavke.EnableHeadersVisualStyles = false;
            tabelaStavke.GridColor = Color.FromArgb(230, 234, 242);
            tabelaStavke.Location = new Point(24, 16);
            tabelaStavke.MultiSelect = false;
            tabelaStavke.Name = "tabelaStavke";
            tabelaStavke.RowHeadersVisible = false;
            tabelaStavke.RowHeadersWidth = 51;
            tabelaStavke.RowTemplate.Height = 42;
            tabelaStavke.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaStavke.Size = new Size(934, 226);
            tabelaStavke.TabIndex = 0;
            tabelaStavke.CellValueChanged += tabelaStavke_CellValueChanged;
            tabelaStavke.CurrentCellDirtyStateChanged += tabelaStavke_CurrentCellDirtyStateChanged;
            tabelaStavke.DataError += tabelaStavke_DataError;
            // 
            // kolonaKonto
            // 
            kolonaKonto.FillWeight = 35F;
            kolonaKonto.FlatStyle = FlatStyle.Flat;
            kolonaKonto.HeaderText = "Konto";
            kolonaKonto.MinimumWidth = 180;
            kolonaKonto.Name = "kolonaKonto";
            // 
            // kolonaPartner
            // 
            kolonaPartner.FillWeight = 35F;
            kolonaPartner.FlatStyle = FlatStyle.Flat;
            kolonaPartner.HeaderText = "Poslovni partner";
            kolonaPartner.MinimumWidth = 180;
            kolonaPartner.Name = "kolonaPartner";
            // 
            // kolonaDuguje
            // 
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.Format = "N2";
            dataGridViewCellStyle11.NullValue = "0,00";
            kolonaDuguje.DefaultCellStyle = dataGridViewCellStyle11;
            kolonaDuguje.FillWeight = 15F;
            kolonaDuguje.HeaderText = "Duguje";
            kolonaDuguje.MinimumWidth = 120;
            kolonaDuguje.Name = "kolonaDuguje";
            kolonaDuguje.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // kolonaPotrazuje
            // 
            kolonaPotrazuje.DefaultCellStyle = dataGridViewCellStyle2;
            kolonaPotrazuje.FillWeight = 15F;
            kolonaPotrazuje.HeaderText = "Potražuje";
            kolonaPotrazuje.MinimumWidth = 120;
            kolonaPotrazuje.Name = "kolonaPotrazuje";
            kolonaPotrazuje.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panelZbir
            // 
            panelZbir.BackColor = Color.FromArgb(24, 32, 73);
            panelZbir.Controls.Add(lblDuguje);
            panelZbir.Controls.Add(lblUkupnoDuguje);
            panelZbir.Controls.Add(lblPotrazuje);
            panelZbir.Controls.Add(lblUkupnoPotrazuje);
            panelZbir.Controls.Add(lblRazlika);
            panelZbir.Controls.Add(lblIznosRazlike);
            panelZbir.Controls.Add(btnSacuvaj);
            panelZbir.Dock = DockStyle.Bottom;
            panelZbir.Location = new Point(0, 563);
            panelZbir.Name = "panelZbir";
            panelZbir.Size = new Size(982, 140);
            panelZbir.TabIndex = 2;
            // 
            // lblDuguje
            // 
            lblDuguje.AutoSize = true;
            lblDuguje.BackColor = Color.Transparent;
            lblDuguje.ForeColor = Color.White;
            lblDuguje.Location = new Point(24, 15);
            lblDuguje.Name = "lblDuguje";
            lblDuguje.Size = new Size(128, 23);
            lblDuguje.TabIndex = 0;
            lblDuguje.Text = "Ukupno duguje";
            // 
            // lblUkupnoDuguje
            // 
            lblUkupnoDuguje.BackColor = Color.Transparent;
            lblUkupnoDuguje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoDuguje.ForeColor = Color.White;
            lblUkupnoDuguje.Location = new Point(24, 48);
            lblUkupnoDuguje.Name = "lblUkupnoDuguje";
            lblUkupnoDuguje.Size = new Size(210, 45);
            lblUkupnoDuguje.TabIndex = 1;
            lblUkupnoDuguje.Text = "0,00";
            // 
            // lblPotrazuje
            // 
            lblPotrazuje.AutoSize = true;
            lblPotrazuje.BackColor = Color.Transparent;
            lblPotrazuje.ForeColor = Color.White;
            lblPotrazuje.Location = new Point(255, 15);
            lblPotrazuje.Name = "lblPotrazuje";
            lblPotrazuje.Size = new Size(147, 23);
            lblPotrazuje.TabIndex = 2;
            lblPotrazuje.Text = "Ukupno potražuje";
            // 
            // lblUkupnoPotrazuje
            // 
            lblUkupnoPotrazuje.BackColor = Color.Transparent;
            lblUkupnoPotrazuje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoPotrazuje.ForeColor = Color.White;
            lblUkupnoPotrazuje.Location = new Point(255, 48);
            lblUkupnoPotrazuje.Name = "lblUkupnoPotrazuje";
            lblUkupnoPotrazuje.Size = new Size(210, 45);
            lblUkupnoPotrazuje.TabIndex = 3;
            lblUkupnoPotrazuje.Text = "0,00";
            // 
            // lblRazlika
            // 
            lblRazlika.AutoSize = true;
            lblRazlika.BackColor = Color.Transparent;
            lblRazlika.ForeColor = Color.White;
            lblRazlika.Location = new Point(490, 15);
            lblRazlika.Name = "lblRazlika";
            lblRazlika.Size = new Size(62, 23);
            lblRazlika.TabIndex = 4;
            lblRazlika.Text = "Razlika";
            // 
            // lblIznosRazlike
            // 
            lblIznosRazlike.BackColor = Color.Transparent;
            lblIznosRazlike.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblIznosRazlike.ForeColor = Color.White;
            lblIznosRazlike.Location = new Point(490, 48);
            lblIznosRazlike.Name = "lblIznosRazlike";
            lblIznosRazlike.Size = new Size(210, 45);
            lblIznosRazlike.TabIndex = 5;
            lblIznosRazlike.Text = "0,00";
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSacuvaj.BackColor = Color.White;
            btnSacuvaj.Cursor = Cursors.Hand;
            btnSacuvaj.FlatAppearance.BorderSize = 0;
            btnSacuvaj.FlatStyle = FlatStyle.Flat;
            btnSacuvaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSacuvaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnSacuvaj.Location = new Point(702, 42);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(250, 48);
            btnSacuvaj.TabIndex = 0;
            btnSacuvaj.Text = "Sačuvaj početno stanje";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // KontrolaPocetnoStanje
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelZbir);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaPocetnoStanje";
            Size = new Size(982, 703);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelUnos.ResumeLayout(false);
            panelUnos.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaStavke).EndInit();
            panelZbir.ResumeLayout(false);
            panelZbir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelUnos;
        private Label lblGodina;
        private ComboBox cmbGodina;
        private Button btnUcitaj;
        private Label lblStatus;
        private Button btnDodajStavku;
        private Button btnUkloniStavku;
        private Panel panelTabela;
        private DataGridView tabelaStavke;
        private DataGridViewComboBoxColumn kolonaKonto;
        private DataGridViewComboBoxColumn kolonaPartner;
        private DataGridViewTextBoxColumn kolonaDuguje;
        private DataGridViewTextBoxColumn kolonaPotrazuje;
        private Panel panelZbir;
        private Label lblDuguje;
        private Label lblUkupnoDuguje;
        private Label lblPotrazuje;
        private Label lblUkupnoPotrazuje;
        private Label lblRazlika;
        private Label lblIznosRazlike;
        private Button btnSacuvaj;
    }
}