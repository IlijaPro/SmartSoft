namespace SmartSoft
{
    partial class KontrolaBrutoBilans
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
            lblGodina = new Label();
            cmbGodina = new ComboBox();
            lblDatumOd = new Label();
            dtpDatumOd = new DateTimePicker();
            lblDatumDo = new Label();
            dtpDatumDo = new DateTimePicker();
            btnPrikazi = new Button();
            btnOtvoriKarticu = new Button();
            btnStampaj = new Button();
            panelTabela = new Panel();
            tabelaBilans = new DataGridView();
            panelZbir = new Panel();
            lblPocetno = new Label();
            lblPocetnoIznosi = new Label();
            lblPromet = new Label();
            lblPrometIznosi = new Label();
            lblSaldo = new Label();
            lblSaldoIznosi = new Label();
            panelZaglavlje.SuspendLayout();
            panelFilteri.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaBilans).BeginInit();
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
            lblNaslov.Size = new Size(251, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Bruto bilans";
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
            lblOpis.Text = "Zbirni pregled početnog stanja, prometa i završnog salda po kontima.";
            // 
            // panelFilteri
            // 
            panelFilteri.AutoScroll = true;
            panelFilteri.BackColor = Color.FromArgb(24, 32, 73);
            panelFilteri.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelFilteri.BackgroundImageLayout = ImageLayout.Stretch;
            panelFilteri.Controls.Add(lblGodina);
            panelFilteri.Controls.Add(cmbGodina);
            panelFilteri.Controls.Add(lblDatumOd);
            panelFilteri.Controls.Add(dtpDatumOd);
            panelFilteri.Controls.Add(lblDatumDo);
            panelFilteri.Controls.Add(dtpDatumDo);
            panelFilteri.Controls.Add(btnPrikazi);
            panelFilteri.Controls.Add(btnOtvoriKarticu);
            panelFilteri.Controls.Add(btnStampaj);
            panelFilteri.Dock = DockStyle.Top;
            panelFilteri.Location = new Point(0, 125);
            panelFilteri.Name = "panelFilteri";
            panelFilteri.Size = new Size(1100, 185);
            panelFilteri.TabIndex = 0;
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
            cmbGodina.ForeColor = Color.FromArgb(24, 32, 73);
            cmbGodina.FormattingEnabled = true;
            cmbGodina.Location = new Point(28, 48);
            cmbGodina.Name = "cmbGodina";
            cmbGodina.Size = new Size(240, 31);
            cmbGodina.TabIndex = 0;
            // 
            // lblDatumOd
            // 
            lblDatumOd.AutoSize = true;
            lblDatumOd.BackColor = Color.Transparent;
            lblDatumOd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDatumOd.ForeColor = Color.White;
            lblDatumOd.Location = new Point(294, 15);
            lblDatumOd.Name = "lblDatumOd";
            lblDatumOd.Size = new Size(91, 23);
            lblDatumOd.TabIndex = 1;
            lblDatumOd.Text = "Datum od";
            // 
            // dtpDatumOd
            // 
            dtpDatumOd.CustomFormat = "dd.MM.yyyy.";
            dtpDatumOd.Format = DateTimePickerFormat.Custom;
            dtpDatumOd.Location = new Point(298, 48);
            dtpDatumOd.Name = "dtpDatumOd";
            dtpDatumOd.Size = new Size(200, 30);
            dtpDatumOd.TabIndex = 1;
            // 
            // lblDatumDo
            // 
            lblDatumDo.AutoSize = true;
            lblDatumDo.BackColor = Color.Transparent;
            lblDatumDo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDatumDo.ForeColor = Color.White;
            lblDatumDo.Location = new Point(524, 15);
            lblDatumDo.Name = "lblDatumDo";
            lblDatumDo.Size = new Size(91, 23);
            lblDatumDo.TabIndex = 2;
            lblDatumDo.Text = "Datum do";
            // 
            // dtpDatumDo
            // 
            dtpDatumDo.CustomFormat = "dd.MM.yyyy.";
            dtpDatumDo.Format = DateTimePickerFormat.Custom;
            dtpDatumDo.Location = new Point(528, 48);
            dtpDatumDo.Name = "dtpDatumDo";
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
            // btnOtvoriKarticu
            // 
            btnOtvoriKarticu.BackColor = Color.FromArgb(220, 230, 250);
            btnOtvoriKarticu.Cursor = Cursors.Hand;
            btnOtvoriKarticu.FlatAppearance.BorderSize = 0;
            btnOtvoriKarticu.FlatStyle = FlatStyle.Flat;
            btnOtvoriKarticu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOtvoriKarticu.ForeColor = Color.FromArgb(24, 32, 73);
            btnOtvoriKarticu.Location = new Point(198, 115);
            btnOtvoriKarticu.Name = "btnOtvoriKarticu";
            btnOtvoriKarticu.Size = new Size(210, 44);
            btnOtvoriKarticu.TabIndex = 4;
            btnOtvoriKarticu.Text = "Otvori karticu konta";
            btnOtvoriKarticu.UseVisualStyleBackColor = false;
            // 
            // btnStampaj
            // 
            btnStampaj.BackColor = Color.FromArgb(220, 230, 250);
            btnStampaj.Cursor = Cursors.Hand;
            btnStampaj.FlatAppearance.BorderSize = 0;
            btnStampaj.FlatStyle = FlatStyle.Flat;
            btnStampaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStampaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnStampaj.Location = new Point(428, 115);
            btnStampaj.Name = "btnStampaj";
            btnStampaj.Size = new Size(150, 44);
            btnStampaj.TabIndex = 5;
            btnStampaj.Text = "Štampaj";
            btnStampaj.UseVisualStyleBackColor = false;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaBilans);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 310);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1100, 295);
            panelTabela.TabIndex = 1;
            // 
            // tabelaBilans
            // 
            tabelaBilans.AllowUserToAddRows = false;
            tabelaBilans.AllowUserToDeleteRows = false;
            tabelaBilans.AllowUserToResizeRows = false;
            tabelaBilans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaBilans.BackgroundColor = Color.White;
            tabelaBilans.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabelaBilans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaBilans.ColumnHeadersHeight = 70;
            tabelaBilans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(5, 0, 5, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaBilans.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaBilans.Dock = DockStyle.Fill;
            tabelaBilans.EnableHeadersVisualStyles = false;
            tabelaBilans.GridColor = Color.FromArgb(230, 234, 242);
            tabelaBilans.Location = new Point(24, 16);
            tabelaBilans.MultiSelect = false;
            tabelaBilans.Name = "tabelaBilans";
            tabelaBilans.ReadOnly = true;
            tabelaBilans.RowHeadersVisible = false;
            tabelaBilans.RowHeadersWidth = 51;
            tabelaBilans.RowTemplate.Height = 42;
            tabelaBilans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaBilans.Size = new Size(1052, 263);
            tabelaBilans.TabIndex = 0;
            // 
            // panelZbir
            // 
            panelZbir.AutoScroll = true;
            panelZbir.BackColor = Color.FromArgb(24, 32, 73);
            panelZbir.Controls.Add(lblPocetno);
            panelZbir.Controls.Add(lblPocetnoIznosi);
            panelZbir.Controls.Add(lblPromet);
            panelZbir.Controls.Add(lblPrometIznosi);
            panelZbir.Controls.Add(lblSaldo);
            panelZbir.Controls.Add(lblSaldoIznosi);
            panelZbir.Dock = DockStyle.Bottom;
            panelZbir.Location = new Point(0, 605);
            panelZbir.Name = "panelZbir";
            panelZbir.Size = new Size(1100, 145);
            panelZbir.TabIndex = 2;
            // 
            // lblPocetno
            // 
            lblPocetno.AutoSize = true;
            lblPocetno.BackColor = Color.Transparent;
            lblPocetno.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPocetno.ForeColor = Color.White;
            lblPocetno.Location = new Point(24, 15);
            lblPocetno.Name = "lblPocetno";
            lblPocetno.Size = new Size(195, 23);
            lblPocetno.TabIndex = 0;
            lblPocetno.Text = "Ukupno početno stanje";
            // 
            // lblPocetnoIznosi
            // 
            lblPocetnoIznosi.BackColor = Color.Transparent;
            lblPocetnoIznosi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPocetnoIznosi.ForeColor = Color.White;
            lblPocetnoIznosi.Location = new Point(24, 50);
            lblPocetnoIznosi.Name = "lblPocetnoIznosi";
            lblPocetnoIznosi.Size = new Size(325, 70);
            lblPocetnoIznosi.TabIndex = 1;
            lblPocetnoIznosi.Text = "Duguje: 0,00\r\nPotražuje: 0,00";
            // 
            // lblPromet
            // 
            lblPromet.AutoSize = true;
            lblPromet.BackColor = Color.Transparent;
            lblPromet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPromet.ForeColor = Color.White;
            lblPromet.Location = new Point(375, 15);
            lblPromet.Name = "lblPromet";
            lblPromet.Size = new Size(137, 23);
            lblPromet.TabIndex = 2;
            lblPromet.Text = "Ukupan promet";
            // 
            // lblPrometIznosi
            // 
            lblPrometIznosi.BackColor = Color.Transparent;
            lblPrometIznosi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrometIznosi.ForeColor = Color.White;
            lblPrometIznosi.Location = new Point(375, 50);
            lblPrometIznosi.Name = "lblPrometIznosi";
            lblPrometIznosi.Size = new Size(325, 70);
            lblPrometIznosi.TabIndex = 3;
            lblPrometIznosi.Text = "Duguje: 0,00\r\nPotražuje: 0,00";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.BackColor = Color.Transparent;
            lblSaldo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSaldo.ForeColor = Color.White;
            lblSaldo.Location = new Point(730, 15);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(179, 23);
            lblSaldo.TabIndex = 4;
            lblSaldo.Text = "Ukupan završni saldo";
            // 
            // lblSaldoIznosi
            // 
            lblSaldoIznosi.BackColor = Color.Transparent;
            lblSaldoIznosi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSaldoIznosi.ForeColor = Color.White;
            lblSaldoIznosi.Location = new Point(730, 50);
            lblSaldoIznosi.Name = "lblSaldoIznosi";
            lblSaldoIznosi.Size = new Size(325, 70);
            lblSaldoIznosi.TabIndex = 5;
            lblSaldoIznosi.Text = "Duguje: 0,00\r\nPotražuje: 0,00";
            // 
            // KontrolaBrutoBilans
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelZbir);
            Controls.Add(panelFilteri);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaBrutoBilans";
            Size = new Size(1100, 750);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelFilteri.ResumeLayout(false);
            panelFilteri.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaBilans).EndInit();
            panelZbir.ResumeLayout(false);
            panelZbir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelFilteri;
        private Label lblGodina;
        private ComboBox cmbGodina;
        private Label lblDatumOd;
        private DateTimePicker dtpDatumOd;
        private Label lblDatumDo;
        private DateTimePicker dtpDatumDo;
        private Button btnPrikazi;
        private Button btnOtvoriKarticu;
        private Button btnStampaj;
        private Panel panelTabela;
        private DataGridView tabelaBilans;
        private DataGridViewTextBoxColumn kolonaSifra;
        private DataGridViewTextBoxColumn kolonaNaziv;
        private DataGridViewTextBoxColumn kolonaPocetnoDuguje;
        private DataGridViewTextBoxColumn kolonaPocetnoPotrazuje;
        private DataGridViewTextBoxColumn kolonaPrometDuguje;
        private DataGridViewTextBoxColumn kolonaPrometPotrazuje;
        private DataGridViewTextBoxColumn kolonaSaldoDuguje;
        private DataGridViewTextBoxColumn kolonaSaldoPotrazuje;
        private Panel panelZbir;
        private Label lblPocetno;
        private Label lblPocetnoIznosi;
        private Label lblPromet;
        private Label lblPrometIznosi;
        private Label lblSaldo;
        private Label lblSaldoIznosi;
    }
}