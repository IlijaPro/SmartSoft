namespace SmartSoft
{
    partial class KontrolaNalozi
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelFilteri = new Panel();
            lblPretraga = new Label();
            txtPretraga = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblDatumOd = new Label();
            dtpDatumOd = new DateTimePicker();
            lblDatumDo = new Label();
            dtpDatumDo = new DateTimePicker();
            btnPretrazi = new Button();
            btnDodaj = new Button();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            btnProknjizi = new Button();
            btnStorniraj = new Button();
            btnStampaj = new Button();
            panelTabela = new Panel();
            tabelaNalozi = new DataGridView();
            panelDno = new Panel();
            lblBrojNaloga = new Label();
            panelZaglavlje.SuspendLayout();
            panelFilteri.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaNalozi).BeginInit();
            panelDno.SuspendLayout();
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
            lblNaslov.Size = new Size(371, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Nalozi za knjiženje";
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
            lblOpis.Text = "Pregled nacrta, knjiženje i storniranje naloga.";
            // 
            // panelFilteri
            // 
            panelFilteri.AutoScroll = true;
            panelFilteri.BackColor = Color.FromArgb(24, 32, 73);
            panelFilteri.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelFilteri.BackgroundImageLayout = ImageLayout.Stretch;
            panelFilteri.Controls.Add(lblPretraga);
            panelFilteri.Controls.Add(txtPretraga);
            panelFilteri.Controls.Add(lblStatus);
            panelFilteri.Controls.Add(cmbStatus);
            panelFilteri.Controls.Add(lblDatumOd);
            panelFilteri.Controls.Add(dtpDatumOd);
            panelFilteri.Controls.Add(lblDatumDo);
            panelFilteri.Controls.Add(dtpDatumDo);
            panelFilteri.Controls.Add(btnPretrazi);
            panelFilteri.Controls.Add(btnDodaj);
            panelFilteri.Controls.Add(btnIzmeni);
            panelFilteri.Controls.Add(btnObrisi);
            panelFilteri.Controls.Add(btnProknjizi);
            panelFilteri.Controls.Add(btnStorniraj);
            panelFilteri.Controls.Add(btnStampaj);
            panelFilteri.Dock = DockStyle.Top;
            panelFilteri.Location = new Point(0, 125);
            panelFilteri.Name = "panelFilteri";
            panelFilteri.Size = new Size(1100, 190);
            panelFilteri.TabIndex = 0;
            // 
            // lblPretraga
            // 
            lblPretraga.AutoSize = true;
            lblPretraga.BackColor = Color.Transparent;
            lblPretraga.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblPretraga.ForeColor = Color.White;
            lblPretraga.Location = new Point(24, 15);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Size = new Size(160, 23);
            lblPretraga.TabIndex = 0;
            lblPretraga.Text = "Broj ili opis naloga";
            // 
            // txtPretraga
            // 
            txtPretraga.BackColor = Color.White;
            txtPretraga.ForeColor = Color.FromArgb(24, 32, 73);
            txtPretraga.Location = new Point(28, 48);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Unesite broj ili opis";
            txtPretraga.Size = new Size(240, 30);
            txtPretraga.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(284, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 23);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.ForeColor = Color.FromArgb(24, 32, 73);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Svi statusi", "Nacrt", "Proknjižen", "Storniran" });
            cmbStatus.Location = new Point(288, 48);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(180, 31);
            cmbStatus.TabIndex = 1;
            // 
            // lblDatumOd
            // 
            lblDatumOd.AutoSize = true;
            lblDatumOd.BackColor = Color.Transparent;
            lblDatumOd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblDatumOd.ForeColor = Color.White;
            lblDatumOd.Location = new Point(484, 15);
            lblDatumOd.Name = "lblDatumOd";
            lblDatumOd.Size = new Size(91, 23);
            lblDatumOd.TabIndex = 2;
            lblDatumOd.Text = "Datum od";
            // 
            // dtpDatumOd
            // 
            dtpDatumOd.Checked = false;
            dtpDatumOd.CustomFormat = "dd.MM.yyyy.";
            dtpDatumOd.Format = DateTimePickerFormat.Custom;
            dtpDatumOd.Location = new Point(488, 48);
            dtpDatumOd.Name = "dtpDatumOd";
            dtpDatumOd.ShowCheckBox = true;
            dtpDatumOd.Size = new Size(180, 30);
            dtpDatumOd.TabIndex = 2;
            // 
            // lblDatumDo
            // 
            lblDatumDo.AutoSize = true;
            lblDatumDo.BackColor = Color.Transparent;
            lblDatumDo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblDatumDo.ForeColor = Color.White;
            lblDatumDo.Location = new Point(684, 15);
            lblDatumDo.Name = "lblDatumDo";
            lblDatumDo.Size = new Size(91, 23);
            lblDatumDo.TabIndex = 3;
            lblDatumDo.Text = "Datum do";
            // 
            // dtpDatumDo
            // 
            dtpDatumDo.Checked = false;
            dtpDatumDo.CustomFormat = "dd.MM.yyyy.";
            dtpDatumDo.Format = DateTimePickerFormat.Custom;
            dtpDatumDo.Location = new Point(688, 48);
            dtpDatumDo.Name = "dtpDatumDo";
            dtpDatumDo.ShowCheckBox = true;
            dtpDatumDo.Size = new Size(180, 30);
            dtpDatumDo.TabIndex = 3;
            // 
            // btnPretrazi
            // 
            btnPretrazi.BackColor = Color.FromArgb(220, 230, 250);
            btnPretrazi.Cursor = Cursors.Hand;
            btnPretrazi.FlatAppearance.BorderSize = 0;
            btnPretrazi.FlatStyle = FlatStyle.Flat;
            btnPretrazi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnPretrazi.ForeColor = Color.FromArgb(24, 32, 73);
            btnPretrazi.Location = new Point(888, 43);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(140, 40);
            btnPretrazi.TabIndex = 4;
            btnPretrazi.Text = "Pretraži";
            btnPretrazi.UseVisualStyleBackColor = false;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.White;
            btnDodaj.Cursor = Cursors.Hand;
            btnDodaj.FlatAppearance.BorderSize = 0;
            btnDodaj.FlatStyle = FlatStyle.Flat;
            btnDodaj.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnDodaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodaj.Location = new Point(28, 118);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(130, 44);
            btnDodaj.TabIndex = 5;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.BackColor = Color.FromArgb(220, 230, 250);
            btnIzmeni.Cursor = Cursors.Hand;
            btnIzmeni.FlatAppearance.BorderSize = 0;
            btnIzmeni.FlatStyle = FlatStyle.Flat;
            btnIzmeni.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnIzmeni.ForeColor = Color.FromArgb(24, 32, 73);
            btnIzmeni.Location = new Point(174, 118);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(130, 44);
            btnIzmeni.TabIndex = 6;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = false;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.FromArgb(253, 235, 235);
            btnObrisi.Cursor = Cursors.Hand;
            btnObrisi.FlatAppearance.BorderSize = 0;
            btnObrisi.FlatStyle = FlatStyle.Flat;
            btnObrisi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnObrisi.ForeColor = Color.FromArgb(160, 40, 40);
            btnObrisi.Location = new Point(320, 118);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(130, 44);
            btnObrisi.TabIndex = 7;
            btnObrisi.Text = "Obriši";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnProknjizi
            // 
            btnProknjizi.BackColor = Color.FromArgb(219, 241, 230);
            btnProknjizi.Cursor = Cursors.Hand;
            btnProknjizi.FlatAppearance.BorderSize = 0;
            btnProknjizi.FlatStyle = FlatStyle.Flat;
            btnProknjizi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnProknjizi.ForeColor = Color.FromArgb(25, 100, 65);
            btnProknjizi.Location = new Point(466, 118);
            btnProknjizi.Name = "btnProknjizi";
            btnProknjizi.Size = new Size(150, 44);
            btnProknjizi.TabIndex = 8;
            btnProknjizi.Text = "Proknjiži";
            btnProknjizi.UseVisualStyleBackColor = false;
            btnProknjizi.Click += btnProknjizi_Click;
            // 
            // btnStorniraj
            // 
            btnStorniraj.BackColor = Color.FromArgb(255, 237, 205);
            btnStorniraj.Cursor = Cursors.Hand;
            btnStorniraj.FlatAppearance.BorderSize = 0;
            btnStorniraj.FlatStyle = FlatStyle.Flat;
            btnStorniraj.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnStorniraj.ForeColor = Color.FromArgb(125, 75, 10);
            btnStorniraj.Location = new Point(632, 118);
            btnStorniraj.Name = "btnStorniraj";
            btnStorniraj.Size = new Size(150, 44);
            btnStorniraj.TabIndex = 9;
            btnStorniraj.Text = "Storniraj";
            btnStorniraj.UseVisualStyleBackColor = false;
            btnStorniraj.Click += btnStorniraj_Click;
            // 
            // btnStampaj
            // 
            btnStampaj.BackColor = Color.FromArgb(220, 230, 250);
            btnStampaj.Cursor = Cursors.Hand;
            btnStampaj.FlatAppearance.BorderSize = 0;
            btnStampaj.FlatStyle = FlatStyle.Flat;
            btnStampaj.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnStampaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnStampaj.Location = new Point(798, 118);
            btnStampaj.Name = "btnStampaj";
            btnStampaj.Size = new Size(150, 44);
            btnStampaj.TabIndex = 10;
            btnStampaj.Text = "Štampaj";
            btnStampaj.UseVisualStyleBackColor = false;
            btnStampaj.Click += btnStampaj_Click;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaNalozi);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 315);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 8);
            panelTabela.Size = new Size(1100, 387);
            panelTabela.TabIndex = 1;
            // 
            // tabelaNalozi
            // 
            tabelaNalozi.AllowUserToAddRows = false;
            tabelaNalozi.AllowUserToDeleteRows = false;
            tabelaNalozi.AllowUserToResizeRows = false;
            tabelaNalozi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaNalozi.BackgroundColor = Color.White;
            tabelaNalozi.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            tabelaNalozi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            tabelaNalozi.ColumnHeadersHeight = 46;
            tabelaNalozi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle10.Padding = new Padding(5, 0, 5, 0);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            tabelaNalozi.DefaultCellStyle = dataGridViewCellStyle10;
            tabelaNalozi.Dock = DockStyle.Fill;
            tabelaNalozi.EnableHeadersVisualStyles = false;
            tabelaNalozi.GridColor = Color.FromArgb(230, 234, 242);
            tabelaNalozi.Location = new Point(24, 16);
            tabelaNalozi.MultiSelect = false;
            tabelaNalozi.Name = "tabelaNalozi";
            tabelaNalozi.ReadOnly = true;
            tabelaNalozi.RowHeadersVisible = false;
            tabelaNalozi.RowHeadersWidth = 51;
            tabelaNalozi.RowTemplate.Height = 42;
            tabelaNalozi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaNalozi.Size = new Size(1052, 363);
            tabelaNalozi.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.Controls.Add(lblBrojNaloga);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 702);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1100, 48);
            panelDno.TabIndex = 2;
            // 
            // lblBrojNaloga
            // 
            lblBrojNaloga.AutoSize = true;
            lblBrojNaloga.BackColor = Color.Transparent;
            lblBrojNaloga.ForeColor = Color.FromArgb(100, 110, 130);
            lblBrojNaloga.Location = new Point(24, 10);
            lblBrojNaloga.Name = "lblBrojNaloga";
            lblBrojNaloga.Size = new Size(198, 23);
            lblBrojNaloga.TabIndex = 0;
            lblBrojNaloga.Text = "Broj prikazanih naloga: 0";
            // 
            // KontrolaNalozi
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelFilteri);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaNalozi";
            Size = new Size(1100, 750);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelFilteri.ResumeLayout(false);
            panelFilteri.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaNalozi).EndInit();
            panelDno.ResumeLayout(false);
            panelDno.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelFilteri;
        private Label lblPretraga;
        private TextBox txtPretraga;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblDatumOd;
        private DateTimePicker dtpDatumOd;
        private Label lblDatumDo;
        private DateTimePicker dtpDatumDo;
        private Button btnPretrazi;
        private Button btnDodaj;
        private Button btnIzmeni;
        private Button btnObrisi;
        private Button btnProknjizi;
        private Button btnStorniraj;
        private Button btnStampaj;
        private Panel panelTabela;
        private DataGridView tabelaNalozi;
        private DataGridViewTextBoxColumn kolonaBroj;
        private DataGridViewTextBoxColumn kolonaDatum;
        private DataGridViewTextBoxColumn kolonaOpis;
        private DataGridViewTextBoxColumn kolonaStatus;
        private DataGridViewTextBoxColumn kolonaDuguje;
        private DataGridViewTextBoxColumn kolonaPotrazuje;
        private Panel panelDno;
        private Label lblBrojNaloga;
    }
}