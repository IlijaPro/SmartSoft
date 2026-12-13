namespace SmartSoft
{
    partial class FormaKorisnik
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormaKorisnik));
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelUnos = new Panel();
            lblIme = new Label();
            txtIme = new TextBox();
            lblPrezime = new Label();
            txtPrezime = new TextBox();
            lblKorisnickoIme = new Label();
            txtKorisnickoIme = new TextBox();
            lblUloga = new Label();
            cmbUloga = new ComboBox();
            lblLozinka = new Label();
            txtLozinka = new TextBox();
            lblPotvrdaLozinke = new Label();
            txtPotvrdaLozinke = new TextBox();
            chkAktivan = new CheckBox();
            lblNapomena = new Label();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();
            panelZaglavlje.SuspendLayout();
            panelUnos.SuspendLayout();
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
            panelZaglavlje.Size = new Size(800, 125);
            panelZaglavlje.TabIndex = 1;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(28, 15);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(322, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Korisnički nalog";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(32, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(730, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Podaci korisnika i prava pristupa aplikaciji.";
            // 
            // panelUnos
            // 
            panelUnos.AutoScroll = true;
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblIme);
            panelUnos.Controls.Add(txtIme);
            panelUnos.Controls.Add(lblPrezime);
            panelUnos.Controls.Add(txtPrezime);
            panelUnos.Controls.Add(lblKorisnickoIme);
            panelUnos.Controls.Add(txtKorisnickoIme);
            panelUnos.Controls.Add(lblUloga);
            panelUnos.Controls.Add(cmbUloga);
            panelUnos.Controls.Add(lblLozinka);
            panelUnos.Controls.Add(txtLozinka);
            panelUnos.Controls.Add(lblPotvrdaLozinke);
            panelUnos.Controls.Add(txtPotvrdaLozinke);
            panelUnos.Controls.Add(chkAktivan);
            panelUnos.Controls.Add(lblNapomena);
            panelUnos.Controls.Add(btnSacuvaj);
            panelUnos.Controls.Add(btnOtkazi);
            panelUnos.Dock = DockStyle.Fill;
            panelUnos.Location = new Point(0, 125);
            panelUnos.Name = "panelUnos";
            panelUnos.Padding = new Padding(0, 0, 0, 24);
            panelUnos.Size = new Size(800, 545);
            panelUnos.TabIndex = 0;
            // 
            // lblIme
            // 
            lblIme.AutoSize = true;
            lblIme.BackColor = Color.Transparent;
            lblIme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIme.ForeColor = Color.White;
            lblIme.Location = new Point(32, 25);
            lblIme.Name = "lblIme";
            lblIme.Size = new Size(40, 23);
            lblIme.TabIndex = 0;
            lblIme.Text = "Ime";
            // 
            // txtIme
            // 
            txtIme.BackColor = Color.White;
            txtIme.Font = new Font("Segoe UI", 11F);
            txtIme.ForeColor = Color.FromArgb(24, 32, 73);
            txtIme.Location = new Point(36, 60);
            txtIme.MaxLength = 100;
            txtIme.Name = "txtIme";
            txtIme.PlaceholderText = "Unesite ime";
            txtIme.Size = new Size(340, 32);
            txtIme.TabIndex = 0;
            // 
            // lblPrezime
            // 
            lblPrezime.AutoSize = true;
            lblPrezime.BackColor = Color.Transparent;
            lblPrezime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrezime.ForeColor = Color.White;
            lblPrezime.Location = new Point(412, 25);
            lblPrezime.Name = "lblPrezime";
            lblPrezime.Size = new Size(74, 23);
            lblPrezime.TabIndex = 1;
            lblPrezime.Text = "Prezime";
            // 
            // txtPrezime
            // 
            txtPrezime.BackColor = Color.White;
            txtPrezime.Font = new Font("Segoe UI", 11F);
            txtPrezime.ForeColor = Color.FromArgb(24, 32, 73);
            txtPrezime.Location = new Point(416, 60);
            txtPrezime.MaxLength = 100;
            txtPrezime.Name = "txtPrezime";
            txtPrezime.PlaceholderText = "Unesite prezime";
            txtPrezime.Size = new Size(348, 32);
            txtPrezime.TabIndex = 1;
            // 
            // lblKorisnickoIme
            // 
            lblKorisnickoIme.AutoSize = true;
            lblKorisnickoIme.BackColor = Color.Transparent;
            lblKorisnickoIme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKorisnickoIme.ForeColor = Color.White;
            lblKorisnickoIme.Location = new Point(32, 125);
            lblKorisnickoIme.Name = "lblKorisnickoIme";
            lblKorisnickoIme.Size = new Size(128, 23);
            lblKorisnickoIme.TabIndex = 2;
            lblKorisnickoIme.Text = "Korisničko ime";
            // 
            // txtKorisnickoIme
            // 
            txtKorisnickoIme.BackColor = Color.White;
            txtKorisnickoIme.Font = new Font("Segoe UI", 11F);
            txtKorisnickoIme.ForeColor = Color.FromArgb(24, 32, 73);
            txtKorisnickoIme.Location = new Point(36, 160);
            txtKorisnickoIme.MaxLength = 100;
            txtKorisnickoIme.Name = "txtKorisnickoIme";
            txtKorisnickoIme.PlaceholderText = "Unesite korisničko ime";
            txtKorisnickoIme.Size = new Size(340, 32);
            txtKorisnickoIme.TabIndex = 2;
            // 
            // lblUloga
            // 
            lblUloga.AutoSize = true;
            lblUloga.BackColor = Color.Transparent;
            lblUloga.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUloga.ForeColor = Color.White;
            lblUloga.Location = new Point(412, 125);
            lblUloga.Name = "lblUloga";
            lblUloga.Size = new Size(57, 23);
            lblUloga.TabIndex = 3;
            lblUloga.Text = "Uloga";
            // 
            // cmbUloga
            // 
            cmbUloga.BackColor = Color.White;
            cmbUloga.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUloga.Font = new Font("Segoe UI", 11F);
            cmbUloga.ForeColor = Color.FromArgb(24, 32, 73);
            cmbUloga.FormattingEnabled = true;
            cmbUloga.Items.AddRange(new object[] { "Administrator", "Knjigovođa" });
            cmbUloga.Location = new Point(416, 160);
            cmbUloga.Name = "cmbUloga";
            cmbUloga.Size = new Size(348, 33);
            cmbUloga.TabIndex = 3;
            // 
            // lblLozinka
            // 
            lblLozinka.AutoSize = true;
            lblLozinka.BackColor = Color.Transparent;
            lblLozinka.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLozinka.ForeColor = Color.White;
            lblLozinka.Location = new Point(32, 225);
            lblLozinka.Name = "lblLozinka";
            lblLozinka.Size = new Size(71, 23);
            lblLozinka.TabIndex = 4;
            lblLozinka.Text = "Lozinka";
            // 
            // txtLozinka
            // 
            txtLozinka.BackColor = Color.White;
            txtLozinka.Font = new Font("Segoe UI", 11F);
            txtLozinka.ForeColor = Color.FromArgb(24, 32, 73);
            txtLozinka.Location = new Point(36, 260);
            txtLozinka.Name = "txtLozinka";
            txtLozinka.PlaceholderText = "Unesite lozinku";
            txtLozinka.Size = new Size(340, 32);
            txtLozinka.TabIndex = 4;
            txtLozinka.UseSystemPasswordChar = true;
            // 
            // lblPotvrdaLozinke
            // 
            lblPotvrdaLozinke.AutoSize = true;
            lblPotvrdaLozinke.BackColor = Color.Transparent;
            lblPotvrdaLozinke.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPotvrdaLozinke.ForeColor = Color.White;
            lblPotvrdaLozinke.Location = new Point(412, 225);
            lblPotvrdaLozinke.Name = "lblPotvrdaLozinke";
            lblPotvrdaLozinke.Size = new Size(134, 23);
            lblPotvrdaLozinke.TabIndex = 5;
            lblPotvrdaLozinke.Text = "Potvrda lozinke";
            // 
            // txtPotvrdaLozinke
            // 
            txtPotvrdaLozinke.BackColor = Color.White;
            txtPotvrdaLozinke.Font = new Font("Segoe UI", 11F);
            txtPotvrdaLozinke.ForeColor = Color.FromArgb(24, 32, 73);
            txtPotvrdaLozinke.Location = new Point(416, 260);
            txtPotvrdaLozinke.Name = "txtPotvrdaLozinke";
            txtPotvrdaLozinke.PlaceholderText = "Ponovite lozinku";
            txtPotvrdaLozinke.Size = new Size(348, 32);
            txtPotvrdaLozinke.TabIndex = 5;
            txtPotvrdaLozinke.UseSystemPasswordChar = true;
            // 
            // chkAktivan
            // 
            chkAktivan.AutoSize = true;
            chkAktivan.BackColor = Color.Transparent;
            chkAktivan.Checked = true;
            chkAktivan.CheckState = CheckState.Checked;
            chkAktivan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkAktivan.ForeColor = Color.White;
            chkAktivan.Location = new Point(36, 325);
            chkAktivan.Name = "chkAktivan";
            chkAktivan.Size = new Size(144, 27);
            chkAktivan.TabIndex = 6;
            chkAktivan.Text = "Aktivan nalog";
            chkAktivan.UseVisualStyleBackColor = false;
            // 
            // lblNapomena
            // 
            lblNapomena.BackColor = Color.Transparent;
            lblNapomena.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNapomena.ForeColor = Color.FromArgb(220, 230, 250);
            lblNapomena.Location = new Point(36, 375);
            lblNapomena.Name = "lblNapomena";
            lblNapomena.Size = new Size(728, 60);
            lblNapomena.TabIndex = 7;
            lblNapomena.Text = "Pri izmeni korisnika ostavite oba polja lozinke prazna\r\nako postojeću lozinku ne želite da menjate.";
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.BackColor = Color.White;
            btnSacuvaj.Cursor = Cursors.Hand;
            btnSacuvaj.FlatAppearance.BorderSize = 0;
            btnSacuvaj.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 230, 250);
            btnSacuvaj.FlatStyle = FlatStyle.Flat;
            btnSacuvaj.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSacuvaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnSacuvaj.Location = new Point(444, 465);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(150, 48);
            btnSacuvaj.TabIndex = 7;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = false;
            // 
            // btnOtkazi
            // 
            btnOtkazi.BackColor = Color.FromArgb(24, 32, 73);
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.DialogResult = DialogResult.Cancel;
            btnOtkazi.FlatAppearance.BorderColor = Color.White;
            btnOtkazi.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 67, 130);
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOtkazi.ForeColor = Color.White;
            btnOtkazi.Location = new Point(614, 465);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(150, 48);
            btnOtkazi.TabIndex = 8;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = false;
            // 
            // FormaKorisnik
            // 
            AcceptButton = btnSacuvaj;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 32, 73);
            CancelButton = btnOtkazi;
            ClientSize = new Size(800, 670);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormaKorisnik";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "SmartSoft — Korisnički nalog";
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelUnos.ResumeLayout(false);
            panelUnos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelUnos;
        private Label lblIme;
        private TextBox txtIme;
        private Label lblPrezime;
        private TextBox txtPrezime;
        private Label lblKorisnickoIme;
        private TextBox txtKorisnickoIme;
        private Label lblUloga;
        private ComboBox cmbUloga;
        private Label lblLozinka;
        private TextBox txtLozinka;
        private Label lblPotvrdaLozinke;
        private TextBox txtPotvrdaLozinke;
        private CheckBox chkAktivan;
        private Label lblNapomena;
        private Button btnSacuvaj;
        private Button btnOtkazi;
    }
}