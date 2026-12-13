namespace SmartSoft
{
    partial class KontrolaKorisnici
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
            lblPretraga = new Label();
            txtPretraga = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnPretrazi = new Button();
            btnDodaj = new Button();
            btnIzmeni = new Button();
            btnPromeniStatus = new Button();
            panelTabela = new Panel();
            tabelaKorisnici = new DataGridView();
            panelDno = new Panel();
            lblBrojKorisnika = new Label();
            panelZaglavlje.SuspendLayout();
            panelFilteri.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaKorisnici).BeginInit();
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
            panelZaglavlje.Size = new Size(1000, 125);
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
            lblNaslov.Size = new Size(327, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Korisnički nalozi";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(930, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Pregled korisnika, njihovih uloga i statusa naloga.";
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
            panelFilteri.Controls.Add(btnPretrazi);
            panelFilteri.Controls.Add(btnDodaj);
            panelFilteri.Controls.Add(btnIzmeni);
            panelFilteri.Controls.Add(btnPromeniStatus);
            panelFilteri.Dock = DockStyle.Top;
            panelFilteri.Location = new Point(0, 125);
            panelFilteri.Name = "panelFilteri";
            panelFilteri.Size = new Size(1000, 185);
            panelFilteri.TabIndex = 0;
            // 
            // lblPretraga
            // 
            lblPretraga.AutoSize = true;
            lblPretraga.BackColor = Color.Transparent;
            lblPretraga.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPretraga.ForeColor = Color.White;
            lblPretraga.Location = new Point(24, 15);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Size = new Size(157, 23);
            lblPretraga.TabIndex = 0;
            lblPretraga.Text = "Pretraga korisnika";
            // 
            // txtPretraga
            // 
            txtPretraga.BackColor = Color.White;
            txtPretraga.ForeColor = Color.FromArgb(24, 32, 73);
            txtPretraga.Location = new Point(28, 48);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Korisničko ime, ime ili prezime";
            txtPretraga.Size = new Size(350, 30);
            txtPretraga.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(394, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(119, 23);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status naloga";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.White;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.ForeColor = Color.FromArgb(24, 32, 73);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Svi nalozi", "Aktivni", "Neaktivni" });
            cmbStatus.Location = new Point(398, 48);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(220, 31);
            cmbStatus.TabIndex = 1;
            // 
            // btnPretrazi
            // 
            btnPretrazi.BackColor = Color.FromArgb(220, 230, 250);
            btnPretrazi.Cursor = Cursors.Hand;
            btnPretrazi.FlatAppearance.BorderSize = 0;
            btnPretrazi.FlatStyle = FlatStyle.Flat;
            btnPretrazi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPretrazi.ForeColor = Color.FromArgb(24, 32, 73);
            btnPretrazi.Location = new Point(640, 43);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(150, 42);
            btnPretrazi.TabIndex = 2;
            btnPretrazi.Text = "Pretraži";
            btnPretrazi.UseVisualStyleBackColor = false;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.White;
            btnDodaj.Cursor = Cursors.Hand;
            btnDodaj.FlatAppearance.BorderSize = 0;
            btnDodaj.FlatStyle = FlatStyle.Flat;
            btnDodaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDodaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodaj.Location = new Point(28, 115);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(150, 44);
            btnDodaj.TabIndex = 3;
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
            btnIzmeni.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIzmeni.ForeColor = Color.FromArgb(24, 32, 73);
            btnIzmeni.Location = new Point(198, 115);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(150, 44);
            btnIzmeni.TabIndex = 4;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = false;
            // 
            // btnPromeniStatus
            // 
            btnPromeniStatus.BackColor = Color.FromArgb(255, 237, 205);
            btnPromeniStatus.Cursor = Cursors.Hand;
            btnPromeniStatus.FlatAppearance.BorderSize = 0;
            btnPromeniStatus.FlatStyle = FlatStyle.Flat;
            btnPromeniStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPromeniStatus.ForeColor = Color.FromArgb(125, 75, 10);
            btnPromeniStatus.Location = new Point(368, 115);
            btnPromeniStatus.Name = "btnPromeniStatus";
            btnPromeniStatus.Size = new Size(290, 44);
            btnPromeniStatus.TabIndex = 5;
            btnPromeniStatus.Text = "Aktiviraj / Deaktiviraj";
            btnPromeniStatus.UseVisualStyleBackColor = false;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaKorisnici);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 310);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1000, 325);
            panelTabela.TabIndex = 1;
            // 
            // tabelaKorisnici
            // 
            tabelaKorisnici.AllowUserToAddRows = false;
            tabelaKorisnici.AllowUserToDeleteRows = false;
            tabelaKorisnici.AllowUserToResizeRows = false;
            tabelaKorisnici.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaKorisnici.BackgroundColor = Color.White;
            tabelaKorisnici.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaKorisnici.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaKorisnici.ColumnHeadersHeight = 46;
            tabelaKorisnici.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaKorisnici.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaKorisnici.Dock = DockStyle.Fill;
            tabelaKorisnici.EnableHeadersVisualStyles = false;
            tabelaKorisnici.GridColor = Color.FromArgb(230, 234, 242);
            tabelaKorisnici.Location = new Point(24, 16);
            tabelaKorisnici.MultiSelect = false;
            tabelaKorisnici.Name = "tabelaKorisnici";
            tabelaKorisnici.ReadOnly = true;
            tabelaKorisnici.RowHeadersVisible = false;
            tabelaKorisnici.RowHeadersWidth = 51;
            tabelaKorisnici.RowTemplate.Height = 42;
            tabelaKorisnici.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaKorisnici.Size = new Size(952, 293);
            tabelaKorisnici.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.BackColor = Color.FromArgb(24, 32, 73);
            panelDno.Controls.Add(lblBrojKorisnika);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 635);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1000, 65);
            panelDno.TabIndex = 2;
            // 
            // lblBrojKorisnika
            // 
            lblBrojKorisnika.AutoSize = true;
            lblBrojKorisnika.BackColor = Color.Transparent;
            lblBrojKorisnika.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBrojKorisnika.ForeColor = Color.White;
            lblBrojKorisnika.Location = new Point(24, 20);
            lblBrojKorisnika.Name = "lblBrojKorisnika";
            lblBrojKorisnika.Size = new Size(230, 23);
            lblBrojKorisnika.TabIndex = 0;
            lblBrojKorisnika.Text = "Broj prikazanih korisnika: 0";
            // 
            // KontrolaKorisnici
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelFilteri);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaKorisnici";
            Size = new Size(1000, 700);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelFilteri.ResumeLayout(false);
            panelFilteri.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaKorisnici).EndInit();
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
        private Button btnPretrazi;
        private Button btnDodaj;
        private Button btnIzmeni;
        private Button btnPromeniStatus;
        private Panel panelTabela;
        private DataGridView tabelaKorisnici;
        private DataGridViewTextBoxColumn kolonaKorisnickoIme;
        private DataGridViewTextBoxColumn kolonaIme;
        private DataGridViewTextBoxColumn kolonaPrezime;
        private DataGridViewTextBoxColumn kolonaUloga;
        private DataGridViewCheckBoxColumn kolonaAktivan;
        private Panel panelDno;
        private Label lblBrojKorisnika;
    }
}