namespace SmartSoft
{
    partial class KontrolaDnevnik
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
            lblDatumOd = new Label();
            dtpDatumOd = new DateTimePicker();
            lblDatumDo = new Label();
            dtpDatumDo = new DateTimePicker();
            lblBrojNaloga = new Label();
            txtBrojNaloga = new TextBox();
            lblPartner = new Label();
            cmbPartner = new ComboBox();
            btnPrikazi = new Button();
            btnOtvoriNalog = new Button();
            btnStampaj = new Button();
            panelTabela = new Panel();
            tabelaDnevnik = new DataGridView();
            panelZbir = new Panel();
            lblBrojStavki = new Label();
            lblDuguje = new Label();
            lblUkupnoDuguje = new Label();
            lblPotrazuje = new Label();
            lblUkupnoPotrazuje = new Label();
            panelZaglavlje.SuspendLayout();
            panelFilteri.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaDnevnik).BeginInit();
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
            lblNaslov.Size = new Size(355, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Dnevnik knjiženja";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(1000, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Hronološki pregled proknjiženih poslovnih promena.";
            // 
            // panelFilteri
            // 
            panelFilteri.AutoScroll = true;
            panelFilteri.BackColor = Color.FromArgb(24, 32, 73);
            panelFilteri.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelFilteri.BackgroundImageLayout = ImageLayout.Stretch;
            panelFilteri.Controls.Add(lblDatumOd);
            panelFilteri.Controls.Add(dtpDatumOd);
            panelFilteri.Controls.Add(lblDatumDo);
            panelFilteri.Controls.Add(dtpDatumDo);
            panelFilteri.Controls.Add(lblBrojNaloga);
            panelFilteri.Controls.Add(txtBrojNaloga);
            panelFilteri.Controls.Add(lblPartner);
            panelFilteri.Controls.Add(cmbPartner);
            panelFilteri.Controls.Add(btnPrikazi);
            panelFilteri.Controls.Add(btnOtvoriNalog);
            panelFilteri.Controls.Add(btnStampaj);
            panelFilteri.Dock = DockStyle.Top;
            panelFilteri.Location = new Point(0, 125);
            panelFilteri.Name = "panelFilteri";
            panelFilteri.Size = new Size(1100, 185);
            panelFilteri.TabIndex = 0;
            // 
            // lblDatumOd
            // 
            lblDatumOd.AutoSize = true;
            lblDatumOd.BackColor = Color.Transparent;
            lblDatumOd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblDatumOd.ForeColor = Color.White;
            lblDatumOd.Location = new Point(24, 15);
            lblDatumOd.Name = "lblDatumOd";
            lblDatumOd.Size = new Size(91, 23);
            lblDatumOd.TabIndex = 0;
            lblDatumOd.Text = "Datum od";
            // 
            // dtpDatumOd
            // 
            dtpDatumOd.Checked = false;
            dtpDatumOd.CustomFormat = "dd.MM.yyyy.";
            dtpDatumOd.Format = DateTimePickerFormat.Custom;
            dtpDatumOd.Location = new Point(28, 48);
            dtpDatumOd.Name = "dtpDatumOd";
            dtpDatumOd.ShowCheckBox = true;
            dtpDatumOd.Size = new Size(185, 30);
            dtpDatumOd.TabIndex = 0;
            // 
            // lblDatumDo
            // 
            lblDatumDo.AutoSize = true;
            lblDatumDo.BackColor = Color.Transparent;
            lblDatumDo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblDatumDo.ForeColor = Color.White;
            lblDatumDo.Location = new Point(229, 15);
            lblDatumDo.Name = "lblDatumDo";
            lblDatumDo.Size = new Size(91, 23);
            lblDatumDo.TabIndex = 1;
            lblDatumDo.Text = "Datum do";
            // 
            // dtpDatumDo
            // 
            dtpDatumDo.Checked = false;
            dtpDatumDo.CustomFormat = "dd.MM.yyyy.";
            dtpDatumDo.Format = DateTimePickerFormat.Custom;
            dtpDatumDo.Location = new Point(233, 48);
            dtpDatumDo.Name = "dtpDatumDo";
            dtpDatumDo.ShowCheckBox = true;
            dtpDatumDo.Size = new Size(185, 30);
            dtpDatumDo.TabIndex = 1;
            // 
            // lblBrojNaloga
            // 
            lblBrojNaloga.AutoSize = true;
            lblBrojNaloga.BackColor = Color.Transparent;
            lblBrojNaloga.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblBrojNaloga.ForeColor = Color.White;
            lblBrojNaloga.Location = new Point(434, 15);
            lblBrojNaloga.Name = "lblBrojNaloga";
            lblBrojNaloga.Size = new Size(102, 23);
            lblBrojNaloga.TabIndex = 2;
            lblBrojNaloga.Text = "Broj naloga";
            // 
            // txtBrojNaloga
            // 
            txtBrojNaloga.BackColor = Color.White;
            txtBrojNaloga.ForeColor = Color.FromArgb(24, 32, 73);
            txtBrojNaloga.Location = new Point(438, 48);
            txtBrojNaloga.Name = "txtBrojNaloga";
            txtBrojNaloga.PlaceholderText = "Svi nalozi";
            txtBrojNaloga.Size = new Size(200, 30);
            txtBrojNaloga.TabIndex = 2;
            // 
            // lblPartner
            // 
            lblPartner.AutoSize = true;
            lblPartner.BackColor = Color.Transparent;
            lblPartner.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblPartner.ForeColor = Color.White;
            lblPartner.Location = new Point(654, 15);
            lblPartner.Name = "lblPartner";
            lblPartner.Size = new Size(140, 23);
            lblPartner.TabIndex = 3;
            lblPartner.Text = "Poslovni partner";
            // 
            // cmbPartner
            // 
            cmbPartner.BackColor = Color.White;
            cmbPartner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPartner.ForeColor = Color.FromArgb(24, 32, 73);
            cmbPartner.FormattingEnabled = true;
            cmbPartner.Location = new Point(658, 48);
            cmbPartner.Name = "cmbPartner";
            cmbPartner.Size = new Size(350, 31);
            cmbPartner.TabIndex = 3;
            // 
            // btnPrikazi
            // 
            btnPrikazi.BackColor = Color.White;
            btnPrikazi.Cursor = Cursors.Hand;
            btnPrikazi.FlatAppearance.BorderSize = 0;
            btnPrikazi.FlatStyle = FlatStyle.Flat;
            btnPrikazi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnPrikazi.ForeColor = Color.FromArgb(24, 32, 73);
            btnPrikazi.Location = new Point(28, 115);
            btnPrikazi.Name = "btnPrikazi";
            btnPrikazi.Size = new Size(150, 44);
            btnPrikazi.TabIndex = 4;
            btnPrikazi.Text = "Prikaži";
            btnPrikazi.UseVisualStyleBackColor = false;
            // 
            // btnOtvoriNalog
            // 
            btnOtvoriNalog.BackColor = Color.FromArgb(220, 230, 250);
            btnOtvoriNalog.Cursor = Cursors.Hand;
            btnOtvoriNalog.FlatAppearance.BorderSize = 0;
            btnOtvoriNalog.FlatStyle = FlatStyle.Flat;
            btnOtvoriNalog.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnOtvoriNalog.ForeColor = Color.FromArgb(24, 32, 73);
            btnOtvoriNalog.Location = new Point(198, 115);
            btnOtvoriNalog.Name = "btnOtvoriNalog";
            btnOtvoriNalog.Size = new Size(180, 44);
            btnOtvoriNalog.TabIndex = 5;
            btnOtvoriNalog.Text = "Otvori nalog";
            btnOtvoriNalog.UseVisualStyleBackColor = false;
            // 
            // btnStampaj
            // 
            btnStampaj.BackColor = Color.FromArgb(220, 230, 250);
            btnStampaj.Cursor = Cursors.Hand;
            btnStampaj.FlatAppearance.BorderSize = 0;
            btnStampaj.FlatStyle = FlatStyle.Flat;
            btnStampaj.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnStampaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnStampaj.Location = new Point(398, 115);
            btnStampaj.Name = "btnStampaj";
            btnStampaj.Size = new Size(150, 44);
            btnStampaj.TabIndex = 6;
            btnStampaj.Text = "Štampaj";
            btnStampaj.UseVisualStyleBackColor = false;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaDnevnik);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 310);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1100, 325);
            panelTabela.TabIndex = 1;
            // 
            // tabelaDnevnik
            // 
            tabelaDnevnik.AllowUserToAddRows = false;
            tabelaDnevnik.AllowUserToDeleteRows = false;
            tabelaDnevnik.AllowUserToResizeRows = false;
            tabelaDnevnik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaDnevnik.BackgroundColor = Color.White;
            tabelaDnevnik.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaDnevnik.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaDnevnik.ColumnHeadersHeight = 46;
            tabelaDnevnik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(5, 0, 5, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaDnevnik.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaDnevnik.Dock = DockStyle.Fill;
            tabelaDnevnik.EnableHeadersVisualStyles = false;
            tabelaDnevnik.GridColor = Color.FromArgb(230, 234, 242);
            tabelaDnevnik.Location = new Point(24, 16);
            tabelaDnevnik.MultiSelect = false;
            tabelaDnevnik.Name = "tabelaDnevnik";
            tabelaDnevnik.ReadOnly = true;
            tabelaDnevnik.RowHeadersVisible = false;
            tabelaDnevnik.RowHeadersWidth = 51;
            tabelaDnevnik.RowTemplate.Height = 42;
            tabelaDnevnik.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaDnevnik.Size = new Size(1052, 293);
            tabelaDnevnik.TabIndex = 0;
            // 
            // panelZbir
            // 
            panelZbir.BackColor = Color.FromArgb(24, 32, 73);
            panelZbir.Controls.Add(lblBrojStavki);
            panelZbir.Controls.Add(lblDuguje);
            panelZbir.Controls.Add(lblUkupnoDuguje);
            panelZbir.Controls.Add(lblPotrazuje);
            panelZbir.Controls.Add(lblUkupnoPotrazuje);
            panelZbir.Dock = DockStyle.Bottom;
            panelZbir.Location = new Point(0, 635);
            panelZbir.Name = "panelZbir";
            panelZbir.Size = new Size(1100, 115);
            panelZbir.TabIndex = 2;
            // 
            // lblBrojStavki
            // 
            lblBrojStavki.AutoSize = true;
            lblBrojStavki.BackColor = Color.Transparent;
            lblBrojStavki.ForeColor = Color.White;
            lblBrojStavki.Location = new Point(24, 40);
            lblBrojStavki.Name = "lblBrojStavki";
            lblBrojStavki.Size = new Size(188, 23);
            lblBrojStavki.TabIndex = 0;
            lblBrojStavki.Text = "Broj prikazanih stavki: 0";
            // 
            // lblDuguje
            // 
            lblDuguje.AutoSize = true;
            lblDuguje.BackColor = Color.Transparent;
            lblDuguje.ForeColor = Color.White;
            lblDuguje.Location = new Point(390, 12);
            lblDuguje.Name = "lblDuguje";
            lblDuguje.Size = new Size(128, 23);
            lblDuguje.TabIndex = 1;
            lblDuguje.Text = "Ukupno duguje";
            // 
            // lblUkupnoDuguje
            // 
            lblUkupnoDuguje.BackColor = Color.Transparent;
            lblUkupnoDuguje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoDuguje.ForeColor = Color.White;
            lblUkupnoDuguje.Location = new Point(390, 46);
            lblUkupnoDuguje.Name = "lblUkupnoDuguje";
            lblUkupnoDuguje.Size = new Size(260, 45);
            lblUkupnoDuguje.TabIndex = 2;
            lblUkupnoDuguje.Text = "0,00";
            // 
            // lblPotrazuje
            // 
            lblPotrazuje.AutoSize = true;
            lblPotrazuje.BackColor = Color.Transparent;
            lblPotrazuje.ForeColor = Color.White;
            lblPotrazuje.Location = new Point(730, 12);
            lblPotrazuje.Name = "lblPotrazuje";
            lblPotrazuje.Size = new Size(147, 23);
            lblPotrazuje.TabIndex = 3;
            lblPotrazuje.Text = "Ukupno potražuje";
            // 
            // lblUkupnoPotrazuje
            // 
            lblUkupnoPotrazuje.BackColor = Color.Transparent;
            lblUkupnoPotrazuje.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUkupnoPotrazuje.ForeColor = Color.White;
            lblUkupnoPotrazuje.Location = new Point(730, 46);
            lblUkupnoPotrazuje.Name = "lblUkupnoPotrazuje";
            lblUkupnoPotrazuje.Size = new Size(300, 45);
            lblUkupnoPotrazuje.TabIndex = 4;
            lblUkupnoPotrazuje.Text = "0,00";
            // 
            // KontrolaDnevnik
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelZbir);
            Controls.Add(panelFilteri);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaDnevnik";
            Size = new Size(1100, 750);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelFilteri.ResumeLayout(false);
            panelFilteri.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaDnevnik).EndInit();
            panelZbir.ResumeLayout(false);
            panelZbir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelFilteri;
        private Label lblDatumOd;
        private DateTimePicker dtpDatumOd;
        private Label lblDatumDo;
        private DateTimePicker dtpDatumDo;
        private Label lblBrojNaloga;
        private TextBox txtBrojNaloga;
        private Label lblPartner;
        private ComboBox cmbPartner;
        private Button btnPrikazi;
        private Button btnOtvoriNalog;
        private Button btnStampaj;
        private Panel panelTabela;
        private DataGridView tabelaDnevnik;
        private DataGridViewTextBoxColumn kolonaDatum;
        private DataGridViewTextBoxColumn kolonaBrojNaloga;
        private DataGridViewTextBoxColumn kolonaKonto;
        private DataGridViewTextBoxColumn kolonaPartner;
        private DataGridViewTextBoxColumn kolonaOpis;
        private DataGridViewTextBoxColumn kolonaDuguje;
        private DataGridViewTextBoxColumn kolonaPotrazuje;
        private Panel panelZbir;
        private Label lblBrojStavki;
        private Label lblDuguje;
        private Label lblUkupnoDuguje;
        private Label lblPotrazuje;
        private Label lblUkupnoPotrazuje;
    }
}