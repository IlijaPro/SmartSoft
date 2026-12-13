namespace SmartSoft
{
    partial class KontrolaKarticaKonta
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelFilteri = new Panel();
            lblKonto = new Label();
            cmbKonto = new ComboBox();
            lblDatumOd = new Label();
            dtpDatumOd = new DateTimePicker();
            lblDatumDo = new Label();
            dtpDatumDo = new DateTimePicker();
            btnPrikazi = new Button();
            btnOtvoriNalog = new Button();
            btnStampaj = new Button();
            lblPocetnoStanje = new Label();
            lblIznosPocetnogStanja = new Label();
            panelTabela = new Panel();
            tabelaKartica = new DataGridView();
            panelZbir = new Panel();
            lblPrometDuguje = new Label();
            lblUkupnoDuguje = new Label();
            lblPrometPotrazuje = new Label();
            lblUkupnoPotrazuje = new Label();
            lblZavrsniSaldo = new Label();
            lblIznosSalda = new Label();
            panelZaglavlje.SuspendLayout();
            panelFilteri.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaKartica).BeginInit();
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
            panelZaglavlje.Size = new Size(1100, 125);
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
            lblNaslov.Size = new Size(274, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Kartica konta";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(1000, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Pregled početnog stanja, prometa i salda izabranog konta.";
            // 
            // panelFilteri
            // 
            panelFilteri.AutoScroll = true;
            panelFilteri.BackColor = Color.FromArgb(24, 32, 73);
            panelFilteri.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelFilteri.BackgroundImageLayout = ImageLayout.Stretch;
            panelFilteri.Controls.Add(lblKonto);
            panelFilteri.Controls.Add(cmbKonto);
            panelFilteri.Controls.Add(lblDatumOd);
            panelFilteri.Controls.Add(dtpDatumOd);
            panelFilteri.Controls.Add(lblDatumDo);
            panelFilteri.Controls.Add(dtpDatumDo);
            panelFilteri.Controls.Add(btnPrikazi);
            panelFilteri.Controls.Add(btnOtvoriNalog);
            panelFilteri.Controls.Add(btnStampaj);
            panelFilteri.Controls.Add(lblPocetnoStanje);
            panelFilteri.Controls.Add(lblIznosPocetnogStanja);
            panelFilteri.Dock = DockStyle.Top;
            panelFilteri.Location = new Point(0, 125);
            panelFilteri.Name = "panelFilteri";
            panelFilteri.Size = new Size(1100, 195);
            panelFilteri.TabIndex = 0;
            // 
            // lblKonto
            // 
            lblKonto.AutoSize = true;
            lblKonto.BackColor = Color.Transparent;
            lblKonto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKonto.ForeColor = Color.White;
            lblKonto.Location = new Point(24, 15);
            lblKonto.Name = "lblKonto";
            lblKonto.Size = new Size(58, 23);
            lblKonto.TabIndex = 0;
            lblKonto.Text = "Konto";
            // 
            // cmbKonto
            // 
            cmbKonto.BackColor = Color.White;
            cmbKonto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKonto.ForeColor = Color.FromArgb(24, 32, 73);
            cmbKonto.FormattingEnabled = true;
            cmbKonto.Location = new Point(28, 48);
            cmbKonto.Name = "cmbKonto";
            cmbKonto.Size = new Size(400, 31);
            cmbKonto.TabIndex = 0;
            // 
            // lblDatumOd
            // 
            lblDatumOd.AutoSize = true;
            lblDatumOd.BackColor = Color.Transparent;
            lblDatumOd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDatumOd.ForeColor = Color.White;
            lblDatumOd.Location = new Point(444, 15);
            lblDatumOd.Name = "lblDatumOd";
            lblDatumOd.Size = new Size(91, 23);
            lblDatumOd.TabIndex = 1;
            lblDatumOd.Text = "Datum od";
            // 
            // dtpDatumOd
            // 
            dtpDatumOd.Checked = false;
            dtpDatumOd.CustomFormat = "dd.MM.yyyy.";
            dtpDatumOd.Format = DateTimePickerFormat.Custom;
            dtpDatumOd.Location = new Point(448, 48);
            dtpDatumOd.Name = "dtpDatumOd";
            dtpDatumOd.ShowCheckBox = true;
            dtpDatumOd.Size = new Size(200, 30);
            dtpDatumOd.TabIndex = 1;
            // 
            // lblDatumDo
            // 
            lblDatumDo.AutoSize = true;
            lblDatumDo.BackColor = Color.Transparent;
            lblDatumDo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDatumDo.ForeColor = Color.White;
            lblDatumDo.Location = new Point(664, 15);
            lblDatumDo.Name = "lblDatumDo";
            lblDatumDo.Size = new Size(91, 23);
            lblDatumDo.TabIndex = 2;
            lblDatumDo.Text = "Datum do";
            // 
            // dtpDatumDo
            // 
            dtpDatumDo.Checked = false;
            dtpDatumDo.CustomFormat = "dd.MM.yyyy.";
            dtpDatumDo.Format = DateTimePickerFormat.Custom;
            dtpDatumDo.Location = new Point(668, 48);
            dtpDatumDo.Name = "dtpDatumDo";
            dtpDatumDo.ShowCheckBox = true;
            dtpDatumDo.Size = new Size(200, 30);
            dtpDatumDo.TabIndex = 2;
            // 
            // btnPrikazi
            // 
            btnPrikazi.BackColor = Color.White;
            btnPrikazi.Cursor = Cursors.Hand;
            btnPrikazi.FlatAppearance.BorderSize = 0;
            btnPrikazi.FlatStyle = FlatStyle.Flat;
            btnPrikazi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrikazi.ForeColor = Color.FromArgb(24, 32, 73);
            btnPrikazi.Location = new Point(28, 115);
            btnPrikazi.Name = "btnPrikazi";
            btnPrikazi.Size = new Size(150, 44);
            btnPrikazi.TabIndex = 3;
            btnPrikazi.Text = "Prikaži";
            btnPrikazi.UseVisualStyleBackColor = false;
            // 
            // btnOtvoriNalog
            // 
            btnOtvoriNalog.BackColor = Color.FromArgb(220, 230, 250);
            btnOtvoriNalog.Cursor = Cursors.Hand;
            btnOtvoriNalog.FlatAppearance.BorderSize = 0;
            btnOtvoriNalog.FlatStyle = FlatStyle.Flat;
            btnOtvoriNalog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOtvoriNalog.ForeColor = Color.FromArgb(24, 32, 73);
            btnOtvoriNalog.Location = new Point(198, 115);
            btnOtvoriNalog.Name = "btnOtvoriNalog";
            btnOtvoriNalog.Size = new Size(180, 44);
            btnOtvoriNalog.TabIndex = 4;
            btnOtvoriNalog.Text = "Otvori nalog";
            btnOtvoriNalog.UseVisualStyleBackColor = false;
            // 
            // btnStampaj
            // 
            btnStampaj.BackColor = Color.FromArgb(220, 230, 250);
            btnStampaj.Cursor = Cursors.Hand;
            btnStampaj.FlatAppearance.BorderSize = 0;
            btnStampaj.FlatStyle = FlatStyle.Flat;
            btnStampaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStampaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnStampaj.Location = new Point(398, 115);
            btnStampaj.Name = "btnStampaj";
            btnStampaj.Size = new Size(150, 44);
            btnStampaj.TabIndex = 5;
            btnStampaj.Text = "Štampaj";
            btnStampaj.UseVisualStyleBackColor = false;
            // 
            // lblPocetnoStanje
            // 
            lblPocetnoStanje.AutoSize = true;
            lblPocetnoStanje.BackColor = Color.Transparent;
            lblPocetnoStanje.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPocetnoStanje.ForeColor = Color.White;
            lblPocetnoStanje.Location = new Point(620, 100);
            lblPocetnoStanje.Name = "lblPocetnoStanje";
            lblPocetnoStanje.Size = new Size(244, 23);
            lblPocetnoStanje.TabIndex = 6;
            lblPocetnoStanje.Text = "Stanje pre izabranog perioda";
            // 
            // lblIznosPocetnogStanja
            // 
            lblIznosPocetnogStanja.BackColor = Color.Transparent;
            lblIznosPocetnogStanja.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblIznosPocetnogStanja.ForeColor = Color.White;
            lblIznosPocetnogStanja.Location = new Point(620, 133);
            lblIznosPocetnogStanja.Name = "lblIznosPocetnogStanja";
            lblIznosPocetnogStanja.Size = new Size(400, 45);
            lblIznosPocetnogStanja.TabIndex = 7;
            lblIznosPocetnogStanja.Text = "0,00";
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaKartica);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 320);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1100, 315);
            panelTabela.TabIndex = 1;
            // 
            // tabelaKartica
            // 
            tabelaKartica.AllowUserToAddRows = false;
            tabelaKartica.AllowUserToDeleteRows = false;
            tabelaKartica.AllowUserToResizeRows = false;
            tabelaKartica.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaKartica.BackgroundColor = Color.White;
            tabelaKartica.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaKartica.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaKartica.ColumnHeadersHeight = 46;
            tabelaKartica.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(5, 0, 5, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaKartica.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaKartica.Dock = DockStyle.Fill;
            tabelaKartica.EnableHeadersVisualStyles = false;
            tabelaKartica.GridColor = Color.FromArgb(230, 234, 242);
            tabelaKartica.Location = new Point(24, 16);
            tabelaKartica.MultiSelect = false;
            tabelaKartica.Name = "tabelaKartica";
            tabelaKartica.ReadOnly = true;
            tabelaKartica.RowHeadersVisible = false;
            tabelaKartica.RowHeadersWidth = 51;
            tabelaKartica.RowTemplate.Height = 42;
            tabelaKartica.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaKartica.Size = new Size(1052, 283);
            tabelaKartica.TabIndex = 0;
            // 
            // panelZbir
            // 
            panelZbir.BackColor = Color.FromArgb(24, 32, 73);
            panelZbir.Controls.Add(lblPrometDuguje);
            panelZbir.Controls.Add(lblUkupnoDuguje);
            panelZbir.Controls.Add(lblPrometPotrazuje);
            panelZbir.Controls.Add(lblUkupnoPotrazuje);
            panelZbir.Controls.Add(lblZavrsniSaldo);
            panelZbir.Controls.Add(lblIznosSalda);
            panelZbir.Dock = DockStyle.Bottom;
            panelZbir.Location = new Point(0, 635);
            panelZbir.Name = "panelZbir";
            panelZbir.Size = new Size(1100, 115);
            panelZbir.TabIndex = 2;
            // 
            // lblPrometDuguje
            // 
            lblPrometDuguje.AutoSize = true;
            lblPrometDuguje.BackColor = Color.Transparent;
            lblPrometDuguje.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrometDuguje.ForeColor = Color.White;
            lblPrometDuguje.Location = new Point(24, 12);
            lblPrometDuguje.Name = "lblPrometDuguje";
            lblPrometDuguje.Size = new Size(130, 23);
            lblPrometDuguje.TabIndex = 0;
            lblPrometDuguje.Text = "Promet duguje";
            // 
            // lblUkupnoDuguje
            // 
            lblUkupnoDuguje.BackColor = Color.Transparent;
            lblUkupnoDuguje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoDuguje.ForeColor = Color.White;
            lblUkupnoDuguje.Location = new Point(24, 46);
            lblUkupnoDuguje.Name = "lblUkupnoDuguje";
            lblUkupnoDuguje.Size = new Size(300, 45);
            lblUkupnoDuguje.TabIndex = 1;
            lblUkupnoDuguje.Text = "0,00";
            // 
            // lblPrometPotrazuje
            // 
            lblPrometPotrazuje.AutoSize = true;
            lblPrometPotrazuje.BackColor = Color.Transparent;
            lblPrometPotrazuje.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrometPotrazuje.ForeColor = Color.White;
            lblPrometPotrazuje.Location = new Point(370, 12);
            lblPrometPotrazuje.Name = "lblPrometPotrazuje";
            lblPrometPotrazuje.Size = new Size(150, 23);
            lblPrometPotrazuje.TabIndex = 2;
            lblPrometPotrazuje.Text = "Promet potražuje";
            // 
            // lblUkupnoPotrazuje
            // 
            lblUkupnoPotrazuje.BackColor = Color.Transparent;
            lblUkupnoPotrazuje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoPotrazuje.ForeColor = Color.White;
            lblUkupnoPotrazuje.Location = new Point(370, 46);
            lblUkupnoPotrazuje.Name = "lblUkupnoPotrazuje";
            lblUkupnoPotrazuje.Size = new Size(300, 45);
            lblUkupnoPotrazuje.TabIndex = 3;
            lblUkupnoPotrazuje.Text = "0,00";
            // 
            // lblZavrsniSaldo
            // 
            lblZavrsniSaldo.AutoSize = true;
            lblZavrsniSaldo.BackColor = Color.Transparent;
            lblZavrsniSaldo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblZavrsniSaldo.ForeColor = Color.White;
            lblZavrsniSaldo.Location = new Point(720, 12);
            lblZavrsniSaldo.Name = "lblZavrsniSaldo";
            lblZavrsniSaldo.Size = new Size(114, 23);
            lblZavrsniSaldo.TabIndex = 4;
            lblZavrsniSaldo.Text = "Završni saldo";
            // 
            // lblIznosSalda
            // 
            lblIznosSalda.BackColor = Color.Transparent;
            lblIznosSalda.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblIznosSalda.ForeColor = Color.White;
            lblIznosSalda.Location = new Point(720, 46);
            lblIznosSalda.Name = "lblIznosSalda";
            lblIznosSalda.Size = new Size(330, 45);
            lblIznosSalda.TabIndex = 5;
            lblIznosSalda.Text = "0,00";
            // 
            // KontrolaKarticaKonta
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelZbir);
            Controls.Add(panelFilteri);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaKarticaKonta";
            Size = new Size(1100, 750);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelFilteri.ResumeLayout(false);
            panelFilteri.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaKartica).EndInit();
            panelZbir.ResumeLayout(false);
            panelZbir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelFilteri;
        private Label lblKonto;
        private ComboBox cmbKonto;
        private Label lblDatumOd;
        private DateTimePicker dtpDatumOd;
        private Label lblDatumDo;
        private DateTimePicker dtpDatumDo;
        private Button btnPrikazi;
        private Button btnOtvoriNalog;
        private Button btnStampaj;
        private Label lblPocetnoStanje;
        private Label lblIznosPocetnogStanja;
        private Panel panelTabela;
        private DataGridView tabelaKartica;
        private DataGridViewTextBoxColumn kolonaDatum;
        private DataGridViewTextBoxColumn kolonaBrojNaloga;
        private DataGridViewTextBoxColumn kolonaPartner;
        private DataGridViewTextBoxColumn kolonaOpis;
        private DataGridViewTextBoxColumn kolonaDuguje;
        private DataGridViewTextBoxColumn kolonaPotrazuje;
        private DataGridViewTextBoxColumn kolonaSaldo;
        private Panel panelZbir;
        private Label lblPrometDuguje;
        private Label lblUkupnoDuguje;
        private Label lblPrometPotrazuje;
        private Label lblUkupnoPotrazuje;
        private Label lblZavrsniSaldo;
        private Label lblIznosSalda;
    }
}