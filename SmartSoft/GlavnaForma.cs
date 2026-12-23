using SmartSoft.PoslovnaLogika;

namespace SmartSoft
{
    public partial class GlavnaForma : Form
    {
        private KontrolaKontniPlan? ekranKontnogPlana; // definisanje kontroli koje su povezane sa glavnom formom...
        private KontrolaPartneri? ekranPartnera;
        private KontrolaPocetnoStanje? ekranPocetnogStanja;

        private Padding pocetniRazmak;

        private int prijavljeniKorisnikId;

        public GlavnaForma(string punoIme, string uloga)
        {
            InitializeComponent();

            pocetniRazmak = panelSadrzaj.Padding;

            lblKorisnik.Text =
                "Korisnik: " + punoIme + " | Uloga: " + uloga;

            btnKorisnici.Visible = uloga == "Administrator";// OPCIJA ZA KORISNIKE I NJIHOVE NALOGE JE VIDLJIVA AKO JE uloga="Administrator" 

            btnPocetna.BackColor = Color.FromArgb(49, 67, 130);
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.Transparent;
            btnPocetnoStanje.BackColor = Color.Transparent;
        }

        public GlavnaForma(
            string punoIme, string uloga, int korisnikId)
            : this(punoIme, uloga)
        {
            prijavljeniKorisnikId = korisnikId;
        }

        private void btnOdjava_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnKontniPlan_Click(object sender, EventArgs e)
        {
            lblDobrodoslica.Visible = false;
            lblUvod.Visible = false;
            lblNapomena.Visible = false;

            panelSadrzaj.Padding = new Padding(0);

            if (ekranPartnera != null)
            {
                ekranPartnera.Visible = false;
            }

            if (ekranPocetnogStanja != null)
            {
                ekranPocetnogStanja.Visible = false;
            }

            if (ekranKontnogPlana == null)
            {
                ekranKontnogPlana = new KontrolaKontniPlan();
                ekranKontnogPlana.Dock = DockStyle.Fill;

                panelSadrzaj.Controls.Add(ekranKontnogPlana);
            }

            ekranKontnogPlana.Visible = true;
            ekranKontnogPlana.BringToFront();

            lblNaslovEkrana.Text = "Kontni plan";

            btnPocetna.BackColor = Color.Transparent;
            btnKontniPlan.BackColor = Color.FromArgb(49, 67, 130);
            btnPartneri.BackColor = Color.Transparent;
            btnPocetnoStanje.BackColor = Color.Transparent;
        }

        private void btnPartneri_Click(object sender, EventArgs e)
        {
            lblDobrodoslica.Visible = false;
            lblUvod.Visible = false;
            lblNapomena.Visible = false;

            panelSadrzaj.Padding = new Padding(0);

            if (ekranKontnogPlana != null)
            {
                ekranKontnogPlana.Visible = false;
            }

            if (ekranPocetnogStanja != null)
            {
                ekranPocetnogStanja.Visible = false;
            }

            if (ekranPartnera == null)
            {
                ekranPartnera = new KontrolaPartneri();
                ekranPartnera.Dock = DockStyle.Fill;

                panelSadrzaj.Controls.Add(ekranPartnera);
            }

            ekranPartnera.Visible = true;
            ekranPartnera.BringToFront();

            lblNaslovEkrana.Text = "Poslovni partneri";

            btnPocetna.BackColor = Color.Transparent;
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.FromArgb(49, 67, 130);
            btnPocetnoStanje.BackColor = Color.Transparent;
        }

        private void btnPocetnoStanje_Click(object sender, EventArgs e)
        {
            lblDobrodoslica.Visible = false;
            lblUvod.Visible = false;
            lblNapomena.Visible = false;

            panelSadrzaj.Padding = new Padding(0);

            if (ekranKontnogPlana != null)
            {
                ekranKontnogPlana.Visible = false;
            }

            if (ekranPartnera != null)
            {
                ekranPartnera.Visible = false;
            }

            if (ekranPocetnogStanja == null)
            {
                ekranPocetnogStanja =
                    new KontrolaPocetnoStanje(prijavljeniKorisnikId);

                ekranPocetnogStanja.Dock = DockStyle.Fill;

                panelSadrzaj.Controls.Add(ekranPocetnogStanja);
            }

            ekranPocetnogStanja.Visible = true;
            ekranPocetnogStanja.BringToFront();

            lblNaslovEkrana.Text = "Početno stanje";

            btnPocetna.BackColor = Color.Transparent;
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.Transparent;
            btnPocetnoStanje.BackColor = Color.FromArgb(49, 67, 130);
        }

        private bool PotvrdiOdbacivanjeIzmena()
        {
            if (ekranPocetnogStanja == null ||
                !ekranPocetnogStanja.ImaIzmena)
            {
                return true;
            }

            DialogResult odgovor = MessageBox.Show(
                "Početno stanje ima nesačuvane izmene. " +
                "Da li želite da ih odbacite?",
                "Nesačuvane izmene",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return odgovor == DialogResult.Yes;
        }

        private void btnPocetna_Click(object sender, EventArgs e)
        {
            if (!PotvrdiOdbacivanjeIzmena())
            {
                return;
            }

            if (ekranKontnogPlana != null)
            {
                panelSadrzaj.Controls.Remove(ekranKontnogPlana);
                ekranKontnogPlana.Dispose();
                ekranKontnogPlana = null;
            }

            if (ekranPartnera != null)
            {
                panelSadrzaj.Controls.Remove(ekranPartnera);
                ekranPartnera.Dispose();
                ekranPartnera = null;
            }

            if (ekranPocetnogStanja != null)
            {
                panelSadrzaj.Controls.Remove(ekranPocetnogStanja);
                ekranPocetnogStanja.Dispose();
                ekranPocetnogStanja = null;
            }

            panelSadrzaj.Padding = pocetniRazmak;

            lblDobrodoslica.Visible = true;
            lblUvod.Visible = true;
            lblNapomena.Visible = true;

            lblNaslovEkrana.Text = "Početna";

            btnPocetna.BackColor = Color.FromArgb(49, 67, 130);
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.Transparent;
            btnPocetnoStanje.BackColor = Color.Transparent;
        }

        private void GlavnaForma_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (!PotvrdiOdbacivanjeIzmena())
            {
                e.Cancel = true;
            }
        }
    }
}