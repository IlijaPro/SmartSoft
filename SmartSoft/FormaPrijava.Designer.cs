namespace SmartSoft
{
    partial class FormaPrijava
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormaPrijava));
            panelPozadina = new Panel();
            lblNazivAplikacije = new Label();
            lblOpisAplikacije = new Label();
            lblPoruka = new Label();
            panelPrijava = new Panel();
            lblNaslovPrijave = new Label();
            lblUputstvo = new Label();
            lblKorisnickoIme = new Label();
            txtKorisnickoIme = new TextBox();
            lblLozinka = new Label();
            txtLozinka = new TextBox();
            btnPrikaziLozinku = new Button();
            btnPrijaviSe = new Button();
            panelPozadina.SuspendLayout();
            panelPrijava.SuspendLayout();
            SuspendLayout();
            // 
            // panelPozadina
            // 
            panelPozadina.BackColor = Color.FromArgb(24, 32, 73);
            panelPozadina.BackgroundImage = (Image)resources.GetObject("panelPozadina.BackgroundImage");
            panelPozadina.BackgroundImageLayout = ImageLayout.Stretch;
            panelPozadina.Controls.Add(lblNazivAplikacije);
            panelPozadina.Controls.Add(lblOpisAplikacije);
            panelPozadina.Controls.Add(lblPoruka);
            panelPozadina.Dock = DockStyle.Fill;
            panelPozadina.Location = new Point(0, 0);
            panelPozadina.Name = "panelPozadina";
            panelPozadina.Size = new Size(550, 600);
            panelPozadina.TabIndex = 1;
            // 
            // lblNazivAplikacije
            // 
            lblNazivAplikacije.AutoSize = true;
            lblNazivAplikacije.BackColor = Color.Transparent;
            lblNazivAplikacije.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            lblNazivAplikacije.ForeColor = Color.White;
            lblNazivAplikacije.Location = new Point(79, 65);
            lblNazivAplikacije.Name = "lblNazivAplikacije";
            lblNazivAplikacije.Size = new Size(305, 76);
            lblNazivAplikacije.TabIndex = 0;
            lblNazivAplikacije.Text = "SmartSoft";
            // 
            // lblOpisAplikacije
            // 
            lblOpisAplikacije.BackColor = Color.Transparent;
            lblOpisAplikacije.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblOpisAplikacije.ForeColor = Color.White;
            lblOpisAplikacije.Location = new Point(87, 162);
            lblOpisAplikacije.Name = "lblOpisAplikacije";
            lblOpisAplikacije.Size = new Size(460, 81);
            lblOpisAplikacije.TabIndex = 1;
            lblOpisAplikacije.Text = "Finansijsko knjigovodstvo\r\nGlavna knjiga";
            // 
            // lblPoruka
            // 
            lblPoruka.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPoruka.BackColor = Color.Transparent;
            lblPoruka.Font = new Font("Segoe UI", 11F);
            lblPoruka.ForeColor = Color.FromArgb(206, 217, 245);
            lblPoruka.Location = new Point(45, 480);
            lblPoruka.Name = "lblPoruka";
            lblPoruka.Size = new Size(455, 70);
            lblPoruka.TabIndex = 2;
            lblPoruka.Text = "Pregledno vođenje poslovnih knjiga\r\nna jednom mestu.";
            // 
            // panelPrijava
            // 
            panelPrijava.BackColor = Color.White;
            panelPrijava.Controls.Add(lblNaslovPrijave);
            panelPrijava.Controls.Add(lblUputstvo);
            panelPrijava.Controls.Add(lblKorisnickoIme);
            panelPrijava.Controls.Add(txtKorisnickoIme);
            panelPrijava.Controls.Add(lblLozinka);
            panelPrijava.Controls.Add(txtLozinka);
            panelPrijava.Controls.Add(btnPrikaziLozinku);
            panelPrijava.Controls.Add(btnPrijaviSe);
            panelPrijava.Dock = DockStyle.Right;
            panelPrijava.Location = new Point(550, 0);
            panelPrijava.Name = "panelPrijava";
            panelPrijava.Size = new Size(450, 600);
            panelPrijava.TabIndex = 0;
            // 
            // lblNaslovPrijave
            // 
            lblNaslovPrijave.AutoSize = true;
            lblNaslovPrijave.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNaslovPrijave.ForeColor = Color.FromArgb(24, 32, 73);
            lblNaslovPrijave.Location = new Point(45, 65);
            lblNaslovPrijave.Name = "lblNaslovPrijave";
            lblNaslovPrijave.Size = new Size(167, 60);
            lblNaslovPrijave.TabIndex = 4;
            lblNaslovPrijave.Text = "Prijava";
            // 
            // lblUputstvo
            // 
            lblUputstvo.Font = new Font("Segoe UI", 10F);
            lblUputstvo.ForeColor = Color.FromArgb(100, 110, 130);
            lblUputstvo.Location = new Point(48, 135);
            lblUputstvo.Name = "lblUputstvo";
            lblUputstvo.Size = new Size(355, 55);
            lblUputstvo.TabIndex = 5;
            lblUputstvo.Text = "Unesite korisničko ime i lozinku.";
            // 
            // lblKorisnickoIme
            // 
            lblKorisnickoIme.AutoSize = true;
            lblKorisnickoIme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKorisnickoIme.ForeColor = Color.FromArgb(24, 32, 73);
            lblKorisnickoIme.Location = new Point(45, 220);
            lblKorisnickoIme.Name = "lblKorisnickoIme";
            lblKorisnickoIme.Size = new Size(128, 23);
            lblKorisnickoIme.TabIndex = 6;
            lblKorisnickoIme.Text = "Korisničko ime";
            // 
            // txtKorisnickoIme
            // 
            txtKorisnickoIme.Font = new Font("Segoe UI", 12F);
            txtKorisnickoIme.Location = new Point(48, 255);
            txtKorisnickoIme.MaxLength = 100;
            txtKorisnickoIme.Name = "txtKorisnickoIme";
            txtKorisnickoIme.PlaceholderText = "Unesite korisničko ime";
            txtKorisnickoIme.Size = new Size(354, 34);
            txtKorisnickoIme.TabIndex = 0;
            // 
            // lblLozinka
            // 
            lblLozinka.AutoSize = true;
            lblLozinka.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLozinka.ForeColor = Color.FromArgb(24, 32, 73);
            lblLozinka.Location = new Point(45, 315);
            lblLozinka.Name = "lblLozinka";
            lblLozinka.Size = new Size(71, 23);
            lblLozinka.TabIndex = 7;
            lblLozinka.Text = "Lozinka";
            // 
            // txtLozinka
            // 
            txtLozinka.Font = new Font("Segoe UI", 12F);
            txtLozinka.Location = new Point(48, 350);
            txtLozinka.Name = "txtLozinka";
            txtLozinka.PlaceholderText = "Unesite lozinku";
            txtLozinka.Size = new Size(302, 34);
            txtLozinka.TabIndex = 1;
            txtLozinka.UseSystemPasswordChar = true;
            // 
            // btnPrikaziLozinku
            // 
            btnPrikaziLozinku.AccessibleName = "Prikaži lozinku";
            btnPrikaziLozinku.BackColor = Color.White;
            btnPrikaziLozinku.Cursor = Cursors.Hand;
            btnPrikaziLozinku.FlatAppearance.BorderSize = 0;
            btnPrikaziLozinku.FlatStyle = FlatStyle.Flat;
            btnPrikaziLozinku.Font = new Font("Segoe UI Symbol", 14F);
            btnPrikaziLozinku.ForeColor = Color.FromArgb(24, 32, 73);
            btnPrikaziLozinku.Location = new Point(358, 347);
            btnPrikaziLozinku.Name = "btnPrikaziLozinku";
            btnPrikaziLozinku.Size = new Size(44, 40);
            btnPrikaziLozinku.TabIndex = 2;
            btnPrikaziLozinku.Text = "👁";
            btnPrikaziLozinku.UseVisualStyleBackColor = false;
            btnPrikaziLozinku.Click += btnPrikaziLozinku_Click;
            // 
            // btnPrijaviSe
            // 
            btnPrijaviSe.BackColor = Color.FromArgb(24, 32, 73);
            btnPrijaviSe.Cursor = Cursors.Hand;
            btnPrijaviSe.FlatAppearance.BorderSize = 0;
            btnPrijaviSe.FlatAppearance.MouseDownBackColor = Color.FromArgb(16, 23, 55);
            btnPrijaviSe.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 57, 112);
            btnPrijaviSe.FlatStyle = FlatStyle.Flat;
            btnPrijaviSe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPrijaviSe.ForeColor = Color.White;
            btnPrijaviSe.Location = new Point(48, 435);
            btnPrijaviSe.Name = "btnPrijaviSe";
            btnPrijaviSe.Size = new Size(354, 52);
            btnPrijaviSe.TabIndex = 3;
            btnPrijaviSe.Text = "Prijavi se";
            btnPrijaviSe.UseVisualStyleBackColor = false;
            btnPrijaviSe.Click += btnPrijaviSe_Click_1;
            // 
            // FormaPrijava
            // 
            AcceptButton = btnPrijaviSe;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(panelPozadina);
            Controls.Add(panelPrijava);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormaPrijava";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartSoft — Finansijsko knjigovodstvo";
            panelPozadina.ResumeLayout(false);
            panelPozadina.PerformLayout();
            panelPrijava.ResumeLayout(false);
            panelPrijava.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelPozadina;
        private Label lblNazivAplikacije;
        private Label lblOpisAplikacije;
        private Label lblPoruka;
        private Panel panelPrijava;
        private Label lblNaslovPrijave;
        private Label lblUputstvo;
        private Label lblKorisnickoIme;
        private TextBox txtKorisnickoIme;
        private Label lblLozinka;
        private TextBox txtLozinka;
        private Button btnPrikaziLozinku;
        private Button btnPrijaviSe;
    }
}