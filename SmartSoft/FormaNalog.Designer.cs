namespace SmartSoft
{
    partial class FormaNalog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormaNalog));
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpisEkrana = new Label();
            panelUnos = new Panel();
            lblBroj = new Label();
            txtBroj = new TextBox();
            lblDatum = new Label();
            dtpDatum = new DateTimePicker();
            lblOpisNaloga = new Label();
            txtOpis = new TextBox();
            btnDodajStavku = new Button();
            btnUkloniStavku = new Button();
            panelTabela = new Panel();
            tabelaStavke = new DataGridView();
            kolonaKonto = new DataGridViewComboBoxColumn();
            kolonaPartner = new DataGridViewComboBoxColumn();
            kolonaOpis = new DataGridViewTextBoxColumn();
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
            btnOtkazi = new Button();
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
            panelZaglavlje.Controls.Add(lblOpisEkrana);
            panelZaglavlje.Dock = DockStyle.Top;
            panelZaglavlje.Location = new Point(0, 0);
            panelZaglavlje.Name = "panelZaglavlje";
            panelZaglavlje.Size = new Size(1100, 110);
            panelZaglavlje.TabIndex = 3;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(24, 10);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(366, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Nalog za knjiženje";
            // 
            // lblOpisEkrana
            // 
            lblOpisEkrana.BackColor = Color.Transparent;
            lblOpisEkrana.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpisEkrana.Location = new Point(28, 72);
            lblOpisEkrana.Name = "lblOpisEkrana";
            lblOpisEkrana.Size = new Size(1000, 30);
            lblOpisEkrana.TabIndex = 1;
            lblOpisEkrana.Text = "Podaci naloga i stavke knjiženja.";
            // 
            // panelUnos
            // 
            panelUnos.AutoScroll = true;
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblBroj);
            panelUnos.Controls.Add(txtBroj);
            panelUnos.Controls.Add(lblDatum);
            panelUnos.Controls.Add(dtpDatum);
            panelUnos.Controls.Add(lblOpisNaloga);
            panelUnos.Controls.Add(txtOpis);
            panelUnos.Controls.Add(btnDodajStavku);
            panelUnos.Controls.Add(btnUkloniStavku);
            panelUnos.Dock = DockStyle.Top;
            panelUnos.Location = new Point(0, 110);
            panelUnos.Name = "panelUnos";
            panelUnos.Size = new Size(1100, 200);
            panelUnos.TabIndex = 0;
            // 
            // lblBroj
            // 
            lblBroj.AutoSize = true;
            lblBroj.BackColor = Color.Transparent;
            lblBroj.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblBroj.ForeColor = Color.White;
            lblBroj.Location = new Point(24, 12);
            lblBroj.Name = "lblBroj";
            lblBroj.Size = new Size(102, 23);
            lblBroj.TabIndex = 0;
            lblBroj.Text = "Broj naloga";
            // 
            // txtBroj
            // 
            txtBroj.BackColor = Color.White;
            txtBroj.ForeColor = Color.FromArgb(24, 32, 73);
            txtBroj.Location = new Point(28, 44);
            txtBroj.MaxLength = 30;
            txtBroj.Name = "txtBroj";
            txtBroj.PlaceholderText = "Unesite broj naloga";
            txtBroj.Size = new Size(220, 30);
            txtBroj.TabIndex = 0;
            // 
            // lblDatum
            // 
            lblDatum.AutoSize = true;
            lblDatum.BackColor = Color.Transparent;
            lblDatum.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblDatum.ForeColor = Color.White;
            lblDatum.Location = new Point(264, 12);
            lblDatum.Name = "lblDatum";
            lblDatum.Size = new Size(141, 23);
            lblDatum.TabIndex = 1;
            lblDatum.Text = "Datum knjiženja";
            // 
            // dtpDatum
            // 
            dtpDatum.CustomFormat = "dd.MM.yyyy.";
            dtpDatum.Format = DateTimePickerFormat.Custom;
            dtpDatum.Location = new Point(268, 44);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(200, 30);
            dtpDatum.TabIndex = 1;
            // 
            // lblOpisNaloga
            // 
            lblOpisNaloga.AutoSize = true;
            lblOpisNaloga.BackColor = Color.Transparent;
            lblOpisNaloga.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblOpisNaloga.ForeColor = Color.White;
            lblOpisNaloga.Location = new Point(484, 12);
            lblOpisNaloga.Name = "lblOpisNaloga";
            lblOpisNaloga.Size = new Size(105, 23);
            lblOpisNaloga.TabIndex = 2;
            lblOpisNaloga.Text = "Opis naloga";
            // 
            // txtOpis
            // 
            txtOpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOpis.BackColor = Color.White;
            txtOpis.ForeColor = Color.FromArgb(24, 32, 73);
            txtOpis.Location = new Point(488, 44);
            txtOpis.MaxLength = 500;
            txtOpis.Multiline = true;
            txtOpis.Name = "txtOpis";
            txtOpis.PlaceholderText = "Unesite opis poslovne promene";
            txtOpis.ScrollBars = ScrollBars.Vertical;
            txtOpis.Size = new Size(580, 65);
            txtOpis.TabIndex = 2;
            // 
            // btnDodajStavku
            // 
            btnDodajStavku.BackColor = Color.White;
            btnDodajStavku.Cursor = Cursors.Hand;
            btnDodajStavku.FlatAppearance.BorderSize = 0;
            btnDodajStavku.FlatStyle = FlatStyle.Flat;
            btnDodajStavku.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnDodajStavku.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodajStavku.Location = new Point(28, 135);
            btnDodajStavku.Name = "btnDodajStavku";
            btnDodajStavku.Size = new Size(170, 44);
            btnDodajStavku.TabIndex = 3;
            btnDodajStavku.Text = "Dodaj stavku";
            btnDodajStavku.UseVisualStyleBackColor = false;
            // 
            // btnUkloniStavku
            // 
            btnUkloniStavku.BackColor = Color.FromArgb(253, 235, 235);
            btnUkloniStavku.Cursor = Cursors.Hand;
            btnUkloniStavku.FlatAppearance.BorderSize = 0;
            btnUkloniStavku.FlatStyle = FlatStyle.Flat;
            btnUkloniStavku.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnUkloniStavku.ForeColor = Color.FromArgb(160, 40, 40);
            btnUkloniStavku.Location = new Point(218, 135);
            btnUkloniStavku.Name = "btnUkloniStavku";
            btnUkloniStavku.Size = new Size(180, 44);
            btnUkloniStavku.TabIndex = 4;
            btnUkloniStavku.Text = "Ukloni stavku";
            btnUkloniStavku.UseVisualStyleBackColor = false;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaStavke);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 310);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1100, 305);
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaStavke.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaStavke.ColumnHeadersHeight = 46;
            tabelaStavke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabelaStavke.Columns.AddRange(new DataGridViewColumn[] { kolonaKonto, kolonaPartner, kolonaOpis, kolonaDuguje, kolonaPotrazuje });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            tabelaStavke.DefaultCellStyle = dataGridViewCellStyle3;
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
            tabelaStavke.Size = new Size(1052, 273);
            tabelaStavke.TabIndex = 0;
            // 
            // kolonaKonto
            // 
            kolonaKonto.FillWeight = 25F;
            kolonaKonto.FlatStyle = FlatStyle.Flat;
            kolonaKonto.HeaderText = "Konto";
            kolonaKonto.MinimumWidth = 160;
            kolonaKonto.Name = "kolonaKonto";
            // 
            // kolonaPartner
            // 
            kolonaPartner.FillWeight = 25F;
            kolonaPartner.FlatStyle = FlatStyle.Flat;
            kolonaPartner.HeaderText = "Poslovni partner";
            kolonaPartner.MinimumWidth = 160;
            kolonaPartner.Name = "kolonaPartner";
            // 
            // kolonaOpis
            // 
            kolonaOpis.FillWeight = 22F;
            kolonaOpis.HeaderText = "Opis stavke";
            kolonaOpis.MaxInputLength = 300;
            kolonaOpis.MinimumWidth = 150;
            kolonaOpis.Name = "kolonaOpis";
            kolonaOpis.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // kolonaDuguje
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = "0,00";
            kolonaDuguje.DefaultCellStyle = dataGridViewCellStyle2;
            kolonaDuguje.FillWeight = 14F;
            kolonaDuguje.HeaderText = "Duguje";
            kolonaDuguje.MinimumWidth = 120;
            kolonaDuguje.Name = "kolonaDuguje";
            kolonaDuguje.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // kolonaPotrazuje
            // 
            kolonaPotrazuje.DefaultCellStyle = dataGridViewCellStyle2;
            kolonaPotrazuje.FillWeight = 14F;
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
            panelZbir.Controls.Add(btnOtkazi);
            panelZbir.Dock = DockStyle.Bottom;
            panelZbir.Location = new Point(0, 615);
            panelZbir.Name = "panelZbir";
            panelZbir.Size = new Size(1100, 145);
            panelZbir.TabIndex = 2;
            // 
            // lblDuguje
            // 
            lblDuguje.AutoSize = true;
            lblDuguje.BackColor = Color.Transparent;
            lblDuguje.ForeColor = Color.White;
            lblDuguje.Location = new Point(24, 16);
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
            lblUkupnoDuguje.Location = new Point(24, 52);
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
            lblPotrazuje.Location = new Point(255, 16);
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
            lblUkupnoPotrazuje.Location = new Point(255, 52);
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
            lblRazlika.Location = new Point(485, 16);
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
            lblIznosRazlike.Location = new Point(485, 52);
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
            btnSacuvaj.Location = new Point(730, 48);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(180, 48);
            btnSacuvaj.TabIndex = 0;
            btnSacuvaj.Text = "Sačuvaj nacrt";
            btnSacuvaj.UseVisualStyleBackColor = false;
            // 
            // btnOtkazi
            // 
            btnOtkazi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOtkazi.BackColor = Color.FromArgb(24, 32, 73);
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.DialogResult = DialogResult.Cancel;
            btnOtkazi.FlatAppearance.BorderColor = Color.White;
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.ForeColor = Color.White;
            btnOtkazi.Location = new Point(930, 48);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(140, 48);
            btnOtkazi.TabIndex = 1;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = false;
            // 
            // FormaNalog
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            CancelButton = btnOtkazi;
            ClientSize = new Size(1100, 760);
            Controls.Add(panelTabela);
            Controls.Add(panelZbir);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            MinimumSize = new Size(1118, 720);
            Name = "FormaNalog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "SmartSoft — Nalog za knjiženje";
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
        private Label lblOpisEkrana;
        private Panel panelUnos;
        private Label lblBroj;
        private TextBox txtBroj;
        private Label lblDatum;
        private DateTimePicker dtpDatum;
        private Label lblOpisNaloga;
        private TextBox txtOpis;
        private Button btnDodajStavku;
        private Button btnUkloniStavku;
        private Panel panelTabela;
        private DataGridView tabelaStavke;
        private DataGridViewComboBoxColumn kolonaKonto;
        private DataGridViewComboBoxColumn kolonaPartner;
        private DataGridViewTextBoxColumn kolonaOpis;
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
        private Button btnOtkazi;
    }
}