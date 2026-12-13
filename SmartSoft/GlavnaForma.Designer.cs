namespace SmartSoft
{
    partial class GlavnaForma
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
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(
                    typeof(GlavnaForma));

            panelMeni = new Panel();
            panelBrend = new Panel();
            lblNaziv = new Label();
            lblOpis = new Label();
            meniNavigacija = new FlowLayoutPanel();
            btnPocetna = new Button();
            btnKontniPlan = new Button();
            btnPartneri = new Button();
            btnPocetnoStanje = new Button();
            btnNalozi = new Button();
            btnDnevnik = new Button();
            btnKarticaKonta = new Button();
            btnBrutoBilans = new Button();
            btnPeriodi = new Button();
            btnFirma = new Button();
            btnPoslovneGodine = new Button();
            btnKorisnici = new Button();
            btnOdjava = new Button();
            panelRadniProstor = new Panel();
            panelZaglavlje = new Panel();
            lblNaslovEkrana = new Label();
            lblFirma = new Label();
            lblKorisnik = new Label();
            panelSadrzaj = new Panel();
            lblDobrodoslica = new Label();
            lblUvod = new Label();
            lblNapomena = new Label();

            panelMeni.SuspendLayout();
            panelBrend.SuspendLayout();
            meniNavigacija.SuspendLayout();
            panelRadniProstor.SuspendLayout();
            panelZaglavlje.SuspendLayout();
            panelSadrzaj.SuspendLayout();
            SuspendLayout();

            // Levi panel
            panelMeni.BackColor = Color.FromArgb(24, 32, 73);
            panelMeni.Controls.Add(meniNavigacija);
            panelMeni.Controls.Add(btnOdjava);
            panelMeni.Controls.Add(panelBrend);
            panelMeni.Dock = DockStyle.Left;
            panelMeni.Location = new Point(0, 0);
            panelMeni.Name = "panelMeni";
            panelMeni.Size = new Size(270, 800);
            panelMeni.TabIndex = 0;

            // Naziv aplikacije
            panelBrend.BackColor = Color.Transparent;
            panelBrend.Controls.Add(lblNaziv);
            panelBrend.Controls.Add(lblOpis);
            panelBrend.Dock = DockStyle.Top;
            panelBrend.Location = new Point(0, 0);
            panelBrend.Name = "panelBrend";
            panelBrend.Size = new Size(270, 125);

            lblNaziv.AutoSize = true;
            lblNaziv.BackColor = Color.Transparent;
            lblNaziv.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNaziv.ForeColor = Color.White;
            lblNaziv.Location = new Point(20, 20);
            lblNaziv.Name = "lblNaziv";
            lblNaziv.Text = "SmartSoft";

            lblOpis.AutoSize = true;
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(24, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Text = "Finansijsko knjigovodstvo";

            // Navigacija
            meniNavigacija.AutoScroll = true;
            meniNavigacija.BackColor = Color.Transparent;
            meniNavigacija.Controls.Add(btnPocetna);
            meniNavigacija.Controls.Add(btnKontniPlan);
            meniNavigacija.Controls.Add(btnPartneri);
            meniNavigacija.Controls.Add(btnPocetnoStanje);
            meniNavigacija.Controls.Add(btnNalozi);
            meniNavigacija.Controls.Add(btnDnevnik);
            meniNavigacija.Controls.Add(btnKarticaKonta);
            meniNavigacija.Controls.Add(btnBrutoBilans);
            meniNavigacija.Controls.Add(btnPeriodi);
            meniNavigacija.Controls.Add(btnFirma);
            meniNavigacija.Controls.Add(btnPoslovneGodine);
            meniNavigacija.Controls.Add(btnKorisnici);
            meniNavigacija.Dock = DockStyle.Fill;
            meniNavigacija.FlowDirection = FlowDirection.TopDown;
            meniNavigacija.Location = new Point(0, 125);
            meniNavigacija.Name = "meniNavigacija";
            meniNavigacija.Padding = new Padding(12, 5, 0, 5);
            meniNavigacija.Size = new Size(270, 617);
            meniNavigacija.TabIndex = 0;
            meniNavigacija.WrapContents = false;

            // Početna
            btnPocetna.BackColor = Color.FromArgb(49, 67, 130);
            btnPocetna.Cursor = Cursors.Hand;
            btnPocetna.FlatAppearance.BorderSize = 0;
            btnPocetna.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnPocetna.FlatStyle = FlatStyle.Flat;
            btnPocetna.ForeColor = Color.White;
            btnPocetna.Margin = new Padding(0, 0, 0, 4);
            btnPocetna.Name = "btnPocetna";
            btnPocetna.Padding = new Padding(12, 0, 0, 0);
            btnPocetna.Size = new Size(224, 42);
            btnPocetna.TabIndex = 0;
            btnPocetna.Text = "Početna";
            btnPocetna.TextAlign = ContentAlignment.MiddleLeft;
            btnPocetna.UseVisualStyleBackColor = false;

            // Kontni plan
            btnKontniPlan.BackColor = Color.Transparent;
            btnKontniPlan.Cursor = Cursors.Hand;
            btnKontniPlan.FlatAppearance.BorderSize = 0;
            btnKontniPlan.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnKontniPlan.FlatStyle = FlatStyle.Flat;
            btnKontniPlan.ForeColor = Color.White;
            btnKontniPlan.Margin = new Padding(0, 0, 0, 4);
            btnKontniPlan.Name = "btnKontniPlan";
            btnKontniPlan.Padding = new Padding(12, 0, 0, 0);
            btnKontniPlan.Size = new Size(224, 42);
            btnKontniPlan.TabIndex = 1;
            btnKontniPlan.Text = "Kontni plan";
            btnKontniPlan.TextAlign = ContentAlignment.MiddleLeft;
            btnKontniPlan.UseVisualStyleBackColor = false;

            // Partneri
            btnPartneri.BackColor = Color.Transparent;
            btnPartneri.Cursor = Cursors.Hand;
            btnPartneri.FlatAppearance.BorderSize = 0;
            btnPartneri.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnPartneri.FlatStyle = FlatStyle.Flat;
            btnPartneri.ForeColor = Color.White;
            btnPartneri.Margin = new Padding(0, 0, 0, 4);
            btnPartneri.Name = "btnPartneri";
            btnPartneri.Padding = new Padding(12, 0, 0, 0);
            btnPartneri.Size = new Size(224, 42);
            btnPartneri.TabIndex = 2;
            btnPartneri.Text = "Poslovni partneri";
            btnPartneri.TextAlign = ContentAlignment.MiddleLeft;
            btnPartneri.UseVisualStyleBackColor = false;

            // Početno stanje
            btnPocetnoStanje.BackColor = Color.Transparent;
            btnPocetnoStanje.Cursor = Cursors.Hand;
            btnPocetnoStanje.FlatAppearance.BorderSize = 0;
            btnPocetnoStanje.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnPocetnoStanje.FlatStyle = FlatStyle.Flat;
            btnPocetnoStanje.ForeColor = Color.White;
            btnPocetnoStanje.Margin = new Padding(0, 0, 0, 4);
            btnPocetnoStanje.Name = "btnPocetnoStanje";
            btnPocetnoStanje.Padding = new Padding(12, 0, 0, 0);
            btnPocetnoStanje.Size = new Size(224, 42);
            btnPocetnoStanje.TabIndex = 3;
            btnPocetnoStanje.Text = "Početno stanje";
            btnPocetnoStanje.TextAlign = ContentAlignment.MiddleLeft;
            btnPocetnoStanje.UseVisualStyleBackColor = false;

            // Nalozi
            btnNalozi.BackColor = Color.Transparent;
            btnNalozi.Cursor = Cursors.Hand;
            btnNalozi.FlatAppearance.BorderSize = 0;
            btnNalozi.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnNalozi.FlatStyle = FlatStyle.Flat;
            btnNalozi.ForeColor = Color.White;
            btnNalozi.Margin = new Padding(0, 0, 0, 4);
            btnNalozi.Name = "btnNalozi";
            btnNalozi.Padding = new Padding(12, 0, 0, 0);
            btnNalozi.Size = new Size(224, 42);
            btnNalozi.TabIndex = 4;
            btnNalozi.Text = "Nalozi za knjiženje";
            btnNalozi.TextAlign = ContentAlignment.MiddleLeft;
            btnNalozi.UseVisualStyleBackColor = false;

            // Dnevnik
            btnDnevnik.BackColor = Color.Transparent;
            btnDnevnik.Cursor = Cursors.Hand;
            btnDnevnik.FlatAppearance.BorderSize = 0;
            btnDnevnik.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnDnevnik.FlatStyle = FlatStyle.Flat;
            btnDnevnik.ForeColor = Color.White;
            btnDnevnik.Margin = new Padding(0, 0, 0, 4);
            btnDnevnik.Name = "btnDnevnik";
            btnDnevnik.Padding = new Padding(12, 0, 0, 0);
            btnDnevnik.Size = new Size(224, 42);
            btnDnevnik.TabIndex = 5;
            btnDnevnik.Text = "Dnevnik knjiženja";
            btnDnevnik.TextAlign = ContentAlignment.MiddleLeft;
            btnDnevnik.UseVisualStyleBackColor = false;

            // Kartica konta
            btnKarticaKonta.BackColor = Color.Transparent;
            btnKarticaKonta.Cursor = Cursors.Hand;
            btnKarticaKonta.FlatAppearance.BorderSize = 0;
            btnKarticaKonta.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnKarticaKonta.FlatStyle = FlatStyle.Flat;
            btnKarticaKonta.ForeColor = Color.White;
            btnKarticaKonta.Margin = new Padding(0, 0, 0, 4);
            btnKarticaKonta.Name = "btnKarticaKonta";
            btnKarticaKonta.Padding = new Padding(12, 0, 0, 0);
            btnKarticaKonta.Size = new Size(224, 42);
            btnKarticaKonta.TabIndex = 6;
            btnKarticaKonta.Text = "Kartica konta";
            btnKarticaKonta.TextAlign = ContentAlignment.MiddleLeft;
            btnKarticaKonta.UseVisualStyleBackColor = false;

            // Bruto bilans
            btnBrutoBilans.BackColor = Color.Transparent;
            btnBrutoBilans.Cursor = Cursors.Hand;
            btnBrutoBilans.FlatAppearance.BorderSize = 0;
            btnBrutoBilans.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnBrutoBilans.FlatStyle = FlatStyle.Flat;
            btnBrutoBilans.ForeColor = Color.White;
            btnBrutoBilans.Margin = new Padding(0, 0, 0, 4);
            btnBrutoBilans.Name = "btnBrutoBilans";
            btnBrutoBilans.Padding = new Padding(12, 0, 0, 0);
            btnBrutoBilans.Size = new Size(224, 42);
            btnBrutoBilans.TabIndex = 7;
            btnBrutoBilans.Text = "Bruto bilans";
            btnBrutoBilans.TextAlign = ContentAlignment.MiddleLeft;
            btnBrutoBilans.UseVisualStyleBackColor = false;

            // Periodi
            btnPeriodi.BackColor = Color.Transparent;
            btnPeriodi.Cursor = Cursors.Hand;
            btnPeriodi.FlatAppearance.BorderSize = 0;
            btnPeriodi.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnPeriodi.FlatStyle = FlatStyle.Flat;
            btnPeriodi.ForeColor = Color.White;
            btnPeriodi.Margin = new Padding(0, 0, 0, 4);
            btnPeriodi.Name = "btnPeriodi";
            btnPeriodi.Padding = new Padding(12, 0, 0, 0);
            btnPeriodi.Size = new Size(224, 42);
            btnPeriodi.TabIndex = 8;
            btnPeriodi.Text = "Poslovni periodi";
            btnPeriodi.TextAlign = ContentAlignment.MiddleLeft;
            btnPeriodi.UseVisualStyleBackColor = false;

            // Firma
            btnFirma.BackColor = Color.Transparent;
            btnFirma.Cursor = Cursors.Hand;
            btnFirma.FlatAppearance.BorderSize = 0;
            btnFirma.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnFirma.FlatStyle = FlatStyle.Flat;
            btnFirma.ForeColor = Color.White;
            btnFirma.Margin = new Padding(0, 0, 0, 4);
            btnFirma.Name = "btnFirma";
            btnFirma.Padding = new Padding(12, 0, 0, 0);
            btnFirma.Size = new Size(224, 42);
            btnFirma.TabIndex = 9;
            btnFirma.Text = "Podaci firme";
            btnFirma.TextAlign = ContentAlignment.MiddleLeft;
            btnFirma.UseVisualStyleBackColor = false;

            // Poslovne godine
            btnPoslovneGodine.BackColor = Color.Transparent;
            btnPoslovneGodine.Cursor = Cursors.Hand;
            btnPoslovneGodine.FlatAppearance.BorderSize = 0;
            btnPoslovneGodine.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnPoslovneGodine.FlatStyle = FlatStyle.Flat;
            btnPoslovneGodine.ForeColor = Color.White;
            btnPoslovneGodine.Margin = new Padding(0, 0, 0, 4);
            btnPoslovneGodine.Name = "btnPoslovneGodine";
            btnPoslovneGodine.Padding = new Padding(12, 0, 0, 0);
            btnPoslovneGodine.Size = new Size(224, 42);
            btnPoslovneGodine.TabIndex = 10;
            btnPoslovneGodine.Text = "Poslovne godine";
            btnPoslovneGodine.TextAlign = ContentAlignment.MiddleLeft;
            btnPoslovneGodine.UseVisualStyleBackColor = false;

            // Korisnici
            btnKorisnici.BackColor = Color.Transparent;
            btnKorisnici.Cursor = Cursors.Hand;
            btnKorisnici.FlatAppearance.BorderSize = 0;
            btnKorisnici.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnKorisnici.FlatStyle = FlatStyle.Flat;
            btnKorisnici.ForeColor = Color.White;
            btnKorisnici.Margin = new Padding(0, 0, 0, 4);
            btnKorisnici.Name = "btnKorisnici";
            btnKorisnici.Padding = new Padding(12, 0, 0, 0);
            btnKorisnici.Size = new Size(224, 42);
            btnKorisnici.TabIndex = 11;
            btnKorisnici.Text = "Korisnički nalozi";
            btnKorisnici.TextAlign = ContentAlignment.MiddleLeft;
            btnKorisnici.UseVisualStyleBackColor = false;

            // Odjava
            btnOdjava.BackColor = Color.Transparent;
            btnOdjava.Cursor = Cursors.Hand;
            btnOdjava.Dock = DockStyle.Bottom;
            btnOdjava.FlatAppearance.BorderSize = 0;
            btnOdjava.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(49, 67, 130);
            btnOdjava.FlatStyle = FlatStyle.Flat;
            btnOdjava.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOdjava.ForeColor = Color.White;
            btnOdjava.Name = "btnOdjava";
            btnOdjava.Padding = new Padding(24, 0, 0, 0);
            btnOdjava.Size = new Size(270, 58);
            btnOdjava.TabIndex = 1;
            btnOdjava.Text = "Odjavi se";
            btnOdjava.TextAlign = ContentAlignment.MiddleLeft;
            btnOdjava.UseVisualStyleBackColor = false;

            // Radni prostor
            panelRadniProstor.Controls.Add(panelSadrzaj);
            panelRadniProstor.Controls.Add(panelZaglavlje);
            panelRadniProstor.Dock = DockStyle.Fill;
            panelRadniProstor.Location = new Point(270, 0);
            panelRadniProstor.Name = "panelRadniProstor";
            panelRadniProstor.Size = new Size(1030, 800);
            panelRadniProstor.TabIndex = 1;

            // Zaglavlje
            panelZaglavlje.BackColor = Color.White;
            panelZaglavlje.Controls.Add(lblNaslovEkrana);
            panelZaglavlje.Controls.Add(lblFirma);
            panelZaglavlje.Controls.Add(lblKorisnik);
            panelZaglavlje.Dock = DockStyle.Top;
            panelZaglavlje.Location = new Point(0, 0);
            panelZaglavlje.Name = "panelZaglavlje";
            panelZaglavlje.Size = new Size(1030, 100);

            lblNaslovEkrana.AutoSize = true;
            lblNaslovEkrana.BackColor = Color.Transparent;
            lblNaslovEkrana.Font =
                new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNaslovEkrana.ForeColor = Color.FromArgb(24, 32, 73);
            lblNaslovEkrana.Location = new Point(30, 25);
            lblNaslovEkrana.Name = "lblNaslovEkrana";
            lblNaslovEkrana.Text = "Početna";

            lblFirma.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFirma.BackColor = Color.Transparent;
            lblFirma.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFirma.ForeColor = Color.FromArgb(24, 32, 73);
            lblFirma.Location = new Point(680, 20);
            lblFirma.Name = "lblFirma";
            lblFirma.Size = new Size(320, 28);
            lblFirma.Text = "SmartSoft";
            lblFirma.TextAlign = ContentAlignment.MiddleRight;

            lblKorisnik.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKorisnik.BackColor = Color.Transparent;
            lblKorisnik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKorisnik.ForeColor = Color.FromArgb(100, 110, 130);
            lblKorisnik.Location = new Point(516, 52);
            lblKorisnik.Name = "lblKorisnik";
            lblKorisnik.Size = new Size(320, 28);
            lblKorisnik.Text = "Korisnik: —";
            lblKorisnik.TextAlign = ContentAlignment.MiddleRight;

            // Početni ekran
            panelSadrzaj.BackColor = Color.FromArgb(24, 32, 73);
            panelSadrzaj.BackgroundImage =
                Properties.Resources.EKONOMSKA_POZADINA;
            panelSadrzaj.BackgroundImageLayout = ImageLayout.Stretch;
            panelSadrzaj.Controls.Add(lblDobrodoslica);
            panelSadrzaj.Controls.Add(lblUvod);
            panelSadrzaj.Controls.Add(lblNapomena);
            panelSadrzaj.Dock = DockStyle.Fill;
            panelSadrzaj.Location = new Point(0, 100);
            panelSadrzaj.Name = "panelSadrzaj";
            panelSadrzaj.Padding = new Padding(30);
            panelSadrzaj.Size = new Size(1030, 700);

            lblDobrodoslica.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDobrodoslica.BackColor = Color.Transparent;
            lblDobrodoslica.Font =
                new Font("Segoe UI", 24F, FontStyle.Bold);
            lblDobrodoslica.ForeColor = Color.White;
            lblDobrodoslica.Location = new Point(122, 14);
            lblDobrodoslica.Name = "lblDobrodoslica";
            lblDobrodoslica.Size = new Size(800, 104);
            lblDobrodoslica.Text = "Dobro došli u SmartSoft";

            lblUvod.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblUvod.BackColor = Color.Transparent;
            lblUvod.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUvod.ForeColor = Color.White;
            lblUvod.Location = new Point(122, 144);
            lblUvod.Name = "lblUvod";
            lblUvod.Size = new Size(676, 110);
            lblUvod.Text =
                "Finansijsko knjigovodstvo — Glavna knjiga\r\n" +
                "Evidencija knjiženja i pregled poslovnih izveštaja.";

            lblNapomena.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNapomena.BackColor = Color.Transparent;
            lblNapomena.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNapomena.ForeColor = Color.FromArgb(206, 217, 245);
            lblNapomena.Location = new Point(77, 444);
            lblNapomena.Name = "lblNapomena";
            lblNapomena.Size = new Size(814, 88);
            lblNapomena.Text =
                "Izaberite željeni pregled ili unos iz menija sa leve strane.";

            // GlavnaForma
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            ClientSize = new Size(1300, 800);
            Controls.Add(panelRadniProstor);
            Controls.Add(panelMeni);
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1100, 700);
            Name = "GlavnaForma";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartSoft — Glavna knjiga";

            panelMeni.ResumeLayout(false);
            panelBrend.ResumeLayout(false);
            panelBrend.PerformLayout();
            meniNavigacija.ResumeLayout(false);
            panelRadniProstor.ResumeLayout(false);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelSadrzaj.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMeni;
        private Panel panelBrend;
        private Label lblNaziv;
        private Label lblOpis;
        private FlowLayoutPanel meniNavigacija;
        private Button btnPocetna;
        private Button btnKontniPlan;
        private Button btnPartneri;
        private Button btnPocetnoStanje;
        private Button btnNalozi;
        private Button btnDnevnik;
        private Button btnKarticaKonta;
        private Button btnBrutoBilans;
        private Button btnPeriodi;
        private Button btnFirma;
        private Button btnPoslovneGodine;
        private Button btnKorisnici;
        private Button btnOdjava;
        private Panel panelRadniProstor;
        private Panel panelZaglavlje;
        private Label lblNaslovEkrana;
        private Label lblFirma;
        private Label lblKorisnik;
        private Panel panelSadrzaj;
        private Label lblDobrodoslica;
        private Label lblUvod;
        private Label lblNapomena;
    }
}