namespace SmartSoft
{
    partial class FormaPartner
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormaPartner));
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelUnos = new Panel();
            lblSifra = new Label();
            txtSifra = new TextBox();
            lblVrsta = new Label();
            cmbVrsta = new ComboBox();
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
            panelZaglavlje.Size = new Size(800, 120);
            panelZaglavlje.TabIndex = 1;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(28, 14);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(334, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Poslovni partner";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(32, 78);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(730, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Podaci kupca ili dobavljača.";
            // 
            // panelUnos
            // 
            panelUnos.AutoScroll = true;
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblSifra);
            panelUnos.Controls.Add(txtSifra);
            panelUnos.Controls.Add(lblVrsta);
            panelUnos.Controls.Add(cmbVrsta);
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
            panelUnos.Controls.Add(btnOtkazi);
            panelUnos.Dock = DockStyle.Fill;
            panelUnos.Location = new Point(0, 120);
            panelUnos.Name = "panelUnos";
            panelUnos.Padding = new Padding(0, 0, 0, 24);
            panelUnos.Size = new Size(800, 580);
            panelUnos.TabIndex = 0;
            // 
            // lblSifra
            // 
            lblSifra.AutoSize = true;
            lblSifra.BackColor = Color.Transparent;
            lblSifra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSifra.ForeColor = Color.White;
            lblSifra.Location = new Point(32, 20);
            lblSifra.Name = "lblSifra";
            lblSifra.Size = new Size(122, 23);
            lblSifra.TabIndex = 0;
            lblSifra.Text = "Šifra partnera";
            // 
            // txtSifra
            // 
            txtSifra.BackColor = Color.White;
            txtSifra.Font = new Font("Segoe UI", 11F);
            txtSifra.ForeColor = Color.FromArgb(24, 32, 73);
            txtSifra.Location = new Point(36, 52);
            txtSifra.MaxLength = 20;
            txtSifra.Name = "txtSifra";
            txtSifra.PlaceholderText = "Unesite šifru";
            txtSifra.Size = new Size(340, 32);
            txtSifra.TabIndex = 0;
            // 
            // lblVrsta
            // 
            lblVrsta.AutoSize = true;
            lblVrsta.BackColor = Color.Transparent;
            lblVrsta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVrsta.ForeColor = Color.White;
            lblVrsta.Location = new Point(412, 20);
            lblVrsta.Name = "lblVrsta";
            lblVrsta.Size = new Size(124, 23);
            lblVrsta.TabIndex = 1;
            lblVrsta.Text = "Vrsta partnera";
            // 
            // cmbVrsta
            // 
            cmbVrsta.BackColor = Color.White;
            cmbVrsta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrsta.Font = new Font("Segoe UI", 11F);
            cmbVrsta.ForeColor = Color.FromArgb(24, 32, 73);
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Items.AddRange(new object[] { "Kupac", "Dobavljač", "Kupac i dobavljač" });
            cmbVrsta.Location = new Point(416, 52);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(348, 33);
            cmbVrsta.TabIndex = 1;
            // 
            // lblNaziv
            // 
            lblNaziv.AutoSize = true;
            lblNaziv.BackColor = Color.Transparent;
            lblNaziv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNaziv.ForeColor = Color.White;
            lblNaziv.Location = new Point(32, 110);
            lblNaziv.Name = "lblNaziv";
            lblNaziv.Size = new Size(128, 23);
            lblNaziv.TabIndex = 2;
            lblNaziv.Text = "Naziv partnera";
            // 
            // txtNaziv
            // 
            txtNaziv.BackColor = Color.White;
            txtNaziv.Font = new Font("Segoe UI", 11F);
            txtNaziv.ForeColor = Color.FromArgb(24, 32, 73);
            txtNaziv.Location = new Point(36, 142);
            txtNaziv.MaxLength = 200;
            txtNaziv.Name = "txtNaziv";
            txtNaziv.PlaceholderText = "Unesite naziv partnera";
            txtNaziv.Size = new Size(728, 32);
            txtNaziv.TabIndex = 2;
            // 
            // lblPIB
            // 
            lblPIB.AutoSize = true;
            lblPIB.BackColor = Color.Transparent;
            lblPIB.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPIB.ForeColor = Color.White;
            lblPIB.Location = new Point(32, 200);
            lblPIB.Name = "lblPIB";
            lblPIB.Size = new Size(36, 23);
            lblPIB.TabIndex = 3;
            lblPIB.Text = "PIB";
            // 
            // txtPIB
            // 
            txtPIB.BackColor = Color.White;
            txtPIB.Font = new Font("Segoe UI", 11F);
            txtPIB.ForeColor = Color.FromArgb(24, 32, 73);
            txtPIB.Location = new Point(36, 232);
            txtPIB.MaxLength = 9;
            txtPIB.Name = "txtPIB";
            txtPIB.PlaceholderText = "Unesite PIB";
            txtPIB.Size = new Size(340, 32);
            txtPIB.TabIndex = 3;
            // 
            // lblMaticniBroj
            // 
            lblMaticniBroj.AutoSize = true;
            lblMaticniBroj.BackColor = Color.Transparent;
            lblMaticniBroj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaticniBroj.ForeColor = Color.White;
            lblMaticniBroj.Location = new Point(412, 200);
            lblMaticniBroj.Name = "lblMaticniBroj";
            lblMaticniBroj.Size = new Size(108, 23);
            lblMaticniBroj.TabIndex = 4;
            lblMaticniBroj.Text = "Matični broj";
            // 
            // txtMaticniBroj
            // 
            txtMaticniBroj.BackColor = Color.White;
            txtMaticniBroj.Font = new Font("Segoe UI", 11F);
            txtMaticniBroj.ForeColor = Color.FromArgb(24, 32, 73);
            txtMaticniBroj.Location = new Point(416, 232);
            txtMaticniBroj.MaxLength = 8;
            txtMaticniBroj.Name = "txtMaticniBroj";
            txtMaticniBroj.PlaceholderText = "Unesite matični broj";
            txtMaticniBroj.Size = new Size(348, 32);
            txtMaticniBroj.TabIndex = 4;
            // 
            // lblAdresa
            // 
            lblAdresa.AutoSize = true;
            lblAdresa.BackColor = Color.Transparent;
            lblAdresa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAdresa.ForeColor = Color.White;
            lblAdresa.Location = new Point(32, 290);
            lblAdresa.Name = "lblAdresa";
            lblAdresa.Size = new Size(65, 23);
            lblAdresa.TabIndex = 5;
            lblAdresa.Text = "Adresa";
            // 
            // txtAdresa
            // 
            txtAdresa.BackColor = Color.White;
            txtAdresa.Font = new Font("Segoe UI", 11F);
            txtAdresa.ForeColor = Color.FromArgb(24, 32, 73);
            txtAdresa.Location = new Point(36, 322);
            txtAdresa.MaxLength = 200;
            txtAdresa.Name = "txtAdresa";
            txtAdresa.PlaceholderText = "Ulica i broj";
            txtAdresa.Size = new Size(340, 32);
            txtAdresa.TabIndex = 5;
            // 
            // lblMesto
            // 
            lblMesto.AutoSize = true;
            lblMesto.BackColor = Color.Transparent;
            lblMesto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMesto.ForeColor = Color.White;
            lblMesto.Location = new Point(412, 290);
            lblMesto.Name = "lblMesto";
            lblMesto.Size = new Size(59, 23);
            lblMesto.TabIndex = 6;
            lblMesto.Text = "Mesto";
            // 
            // txtMesto
            // 
            txtMesto.BackColor = Color.White;
            txtMesto.Font = new Font("Segoe UI", 11F);
            txtMesto.ForeColor = Color.FromArgb(24, 32, 73);
            txtMesto.Location = new Point(416, 322);
            txtMesto.MaxLength = 100;
            txtMesto.Name = "txtMesto";
            txtMesto.PlaceholderText = "Unesite mesto";
            txtMesto.Size = new Size(348, 32);
            txtMesto.TabIndex = 6;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.BackColor = Color.Transparent;
            lblTelefon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTelefon.ForeColor = Color.White;
            lblTelefon.Location = new Point(32, 380);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(68, 23);
            lblTelefon.TabIndex = 7;
            lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.BackColor = Color.White;
            txtTelefon.Font = new Font("Segoe UI", 11F);
            txtTelefon.ForeColor = Color.FromArgb(24, 32, 73);
            txtTelefon.Location = new Point(36, 412);
            txtTelefon.MaxLength = 30;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Unesite broj telefona";
            txtTelefon.Size = new Size(340, 32);
            txtTelefon.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(412, 380);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(24, 32, 73);
            txtEmail.Location = new Point(416, 412);
            txtEmail.MaxLength = 254;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Unesite email adresu";
            txtEmail.Size = new Size(348, 32);
            txtEmail.TabIndex = 8;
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
            btnSacuvaj.Location = new Point(444, 500);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(150, 48);
            btnSacuvaj.TabIndex = 9;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.BackColor = Color.FromArgb(24, 32, 73);
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.DialogResult = DialogResult.Cancel;
            btnOtkazi.FlatAppearance.BorderColor = Color.FromArgb(220, 230, 250);
            btnOtkazi.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 67, 130);
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOtkazi.ForeColor = Color.White;
            btnOtkazi.Location = new Point(614, 500);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(150, 48);
            btnOtkazi.TabIndex = 10;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = false;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // FormaPartner
            // 
            AcceptButton = btnSacuvaj;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 32, 73);
            CancelButton = btnOtkazi;
            ClientSize = new Size(800, 700);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormaPartner";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "SmartSoft — Poslovni partner";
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
        private Label lblSifra;
        private TextBox txtSifra;
        private Label lblVrsta;
        private ComboBox cmbVrsta;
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
        private Button btnOtkazi;
    }
}