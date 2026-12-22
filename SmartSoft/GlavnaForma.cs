using SmartSoft.PoslovnaLogika;

namespace SmartSoft
{
    public partial class GlavnaForma : Form
    {
        private KontrolaKontniPlan? ekranKontnogPlana;
        private KontrolaPartneri? ekranPartnera;

        private Padding pocetniRazmak;

        public GlavnaForma(string punoIme, string uloga)
        {
            InitializeComponent();

            pocetniRazmak = panelSadrzaj.Padding;

            lblKorisnik.Text =
                "Korisnik: " + punoIme + " | Uloga: " + uloga;

            btnKorisnici.Visible = uloga == "Administrator";

            btnPocetna.BackColor = Color.FromArgb(49, 67, 130);
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.Transparent;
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
        }

        private void btnPocetna_Click(object sender, EventArgs e)
        {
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

            panelSadrzaj.Padding = pocetniRazmak;

            lblDobrodoslica.Visible = true;
            lblUvod.Visible = true;
            lblNapomena.Visible = true;

            lblNaslovEkrana.Text = "Početna";

            btnPocetna.BackColor = Color.FromArgb(49, 67, 130);
            btnKontniPlan.BackColor = Color.Transparent;
            btnPartneri.BackColor = Color.Transparent;
        }

        
    }
}