namespace SmartSoft
{
    partial class KontrolaFirma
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
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelUnos = new Panel();
            lblNaziv = new Label();
            txtNaziv = new TextBox();
            lblPIB = new Label();
            txtPIB = new TextBox();
            lblMaticniBroj = new Label();
            txtMaticniBroj = new TextBox();
            lblAdresa = new Label();
            txtAdresa = new TextBox();
            lblMesto = new Label();
            txtMesto = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnSacuvaj = new Button();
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
            panelZaglavlje.Size = new Size(1000, 125);
            panelZaglavlje.TabIndex = 1;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(24, 15);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(260, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Podaci firme";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(900, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Osnovni i kontakt podaci firme SmartSoft.";
            // 
            // panelUnos
            // 
            panelUnos.AutoScroll = true;
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblNaziv);
            panelUnos.Controls.Add(txtNaziv);
            panelUnos.Controls.Add(lblPIB);
            panelUnos.Controls.Add(txtPIB);
            panelUnos.Controls.Add(lblMaticniBroj);
            panelUnos.Controls.Add(txtMaticniBroj);
            panelUnos.Controls.Add(lblAdresa);
            panelUnos.Controls.Add(txtAdresa);
            panelUnos.Controls.Add(lblMesto);
            panelUnos.Controls.Add(txtMesto);
            panelUnos.Controls.Add(lblTelefon);
            panelUnos.Controls.Add(txtTelefon);
            panelUnos.Controls.Add(lblEmail);
            panelUnos.Controls.Add(txtEmail);
            panelUnos.Controls.Add(btnSacuvaj);
            panelUnos.Dock = DockStyle.Fill;
            panelUnos.Location = new Point(0, 125);
            panelUnos.Name = "panelUnos";
            panelUnos.Padding = new Padding(0, 0, 24, 24);
            panelUnos.Size = new Size(1000, 575);
            panelUnos.TabIndex = 0;
            // 
            // lblNaziv
            // 
            lblNaziv.AutoSize = true;
            lblNaziv.BackColor = Color.Transparent;
            lblNaziv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNaziv.ForeColor = Color.White;
            lblNaziv.Location = new Point(28, 25);
            lblNaziv.Name = "lblNaziv";
            lblNaziv.Size = new Size(103, 23);
            lblNaziv.TabIndex = 0;
            lblNaziv.Text = "Naziv firme";
            // 
            // txtNaziv
            // 
            txtNaziv.BackColor = Color.White;
            txtNaziv.Font = new Font("Segoe UI", 11F);
            txtNaziv.ForeColor = Color.FromArgb(24, 32, 73);
            txtNaziv.Location = new Point(32, 60);
            txtNaziv.MaxLength = 200;
            txtNaziv.Name = "txtNaziv";
            txtNaziv.PlaceholderText = "Unesite naziv firme";
            txtNaziv.Size = new Size(728, 32);
            txtNaziv.TabIndex = 0;
            // 
            // lblPIB
            // 
            lblPIB.AutoSize = true;
            lblPIB.BackColor = Color.Transparent;
            lblPIB.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPIB.ForeColor = Color.White;
            lblPIB.Location = new Point(28, 120);
            lblPIB.Name = "lblPIB";
            lblPIB.Size = new Size(36, 23);
            lblPIB.TabIndex = 1;
            lblPIB.Text = "PIB";
            // 
            // txtPIB
            // 
            txtPIB.BackColor = Color.White;
            txtPIB.Font = new Font("Segoe UI", 11F);
            txtPIB.ForeColor = Color.FromArgb(24, 32, 73);
            txtPIB.Location = new Point(32, 155);
            txtPIB.MaxLength = 9;
            txtPIB.Name = "txtPIB";
            txtPIB.PlaceholderText = "Unesite PIB";
            txtPIB.Size = new Size(340, 32);
            txtPIB.TabIndex = 1;
            // 
            // lblMaticniBroj
            // 
            lblMaticniBroj.AutoSize = true;
            lblMaticniBroj.BackColor = Color.Transparent;
            lblMaticniBroj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaticniBroj.ForeColor = Color.White;
            lblMaticniBroj.Location = new Point(408, 120);
            lblMaticniBroj.Name = "lblMaticniBroj";
            lblMaticniBroj.Size = new Size(108, 23);
            lblMaticniBroj.TabIndex = 2;
            lblMaticniBroj.Text = "Matični broj";
            // 
            // txtMaticniBroj
            // 
            txtMaticniBroj.BackColor = Color.White;
            txtMaticniBroj.Font = new Font("Segoe UI", 11F);
            txtMaticniBroj.ForeColor = Color.FromArgb(24, 32, 73);
            txtMaticniBroj.Location = new Point(412, 155);
            txtMaticniBroj.MaxLength = 8;
            txtMaticniBroj.Name = "txtMaticniBroj";
            txtMaticniBroj.PlaceholderText = "Unesite matični broj";
            txtMaticniBroj.Size = new Size(348, 32);
            txtMaticniBroj.TabIndex = 2;
            // 
            // lblAdresa
            // 
            lblAdresa.AutoSize = true;
            lblAdresa.BackColor = Color.Transparent;
            lblAdresa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAdresa.ForeColor = Color.White;
            lblAdresa.Location = new Point(28, 215);
            lblAdresa.Name = "lblAdresa";
            lblAdresa.Size = new Size(65, 23);
            lblAdresa.TabIndex = 3;
            lblAdresa.Text = "Adresa";
            // 
            // txtAdresa
            // 
            txtAdresa.BackColor = Color.White;
            txtAdresa.Font = new Font("Segoe UI", 11F);
            txtAdresa.ForeColor = Color.FromArgb(24, 32, 73);
            txtAdresa.Location = new Point(32, 250);
            txtAdresa.MaxLength = 200;
            txtAdresa.Name = "txtAdresa";
            txtAdresa.PlaceholderText = "Ulica i broj";
            txtAdresa.Size = new Size(340, 32);
            txtAdresa.TabIndex = 3;
            // 
            // lblMesto
            // 
            lblMesto.AutoSize = true;
            lblMesto.BackColor = Color.Transparent;
            lblMesto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMesto.ForeColor = Color.White;
            lblMesto.Location = new Point(408, 215);
            lblMesto.Name = "lblMesto";
            lblMesto.Size = new Size(59, 23);
            lblMesto.TabIndex = 4;
            lblMesto.Text = "Mesto";
            // 
            // txtMesto
            // 
            txtMesto.BackColor = Color.White;
            txtMesto.Font = new Font("Segoe UI", 11F);
            txtMesto.ForeColor = Color.FromArgb(24, 32, 73);
            txtMesto.Location = new Point(412, 250);
            txtMesto.MaxLength = 100;
            txtMesto.Name = "txtMesto";
            txtMesto.PlaceholderText = "Unesite mesto";
            txtMesto.Size = new Size(348, 32);
            txtMesto.TabIndex = 4;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.BackColor = Color.Transparent;
            lblTelefon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTelefon.ForeColor = Color.White;
            lblTelefon.Location = new Point(28, 310);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(68, 23);
            lblTelefon.TabIndex = 5;
            lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.BackColor = Color.White;
            txtTelefon.Font = new Font("Segoe UI", 11F);
            txtTelefon.ForeColor = Color.FromArgb(24, 32, 73);
            txtTelefon.Location = new Point(32, 345);
            txtTelefon.MaxLength = 30;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Unesite broj telefona";
            txtTelefon.Size = new Size(340, 32);
            txtTelefon.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(408, 310);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(24, 32, 73);
            txtEmail.Location = new Point(412, 345);
            txtEmail.MaxLength = 254;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Unesite email adresu";
            txtEmail.Size = new Size(348, 32);
            txtEmail.TabIndex = 6;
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
            btnSacuvaj.Location = new Point(540, 440);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(220, 48);
            btnSacuvaj.TabIndex = 7;
            btnSacuvaj.Text = "Sačuvaj podatke";
            btnSacuvaj.UseVisualStyleBackColor = false;
            // 
            // KontrolaFirma
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 32, 73);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaFirma";
            Size = new Size(1000, 700);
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
        private Label lblNaziv;
        private TextBox txtNaziv;
        private Label lblPIB;
        private TextBox txtPIB;
        private Label lblMaticniBroj;
        private TextBox txtMaticniBroj;
        private Label lblAdresa;
        private TextBox txtAdresa;
        private Label lblMesto;
        private TextBox txtMesto;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSacuvaj;
    }
}