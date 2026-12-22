using SmartSoft.PoslovnaLogika;

namespace SmartSoft
{
    public partial class GlavnaForma : Form
    {


        public GlavnaForma(string punoIme, string uloga)
        {
            InitializeComponent();

            lblKorisnik.Text = "Korisnik: " + punoIme + " | Uloga: " + uloga;

            btnKorisnici.Visible = uloga == "Administrator";
        }

       

        private void btnOdjava_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}