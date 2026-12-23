using SmartSoft.PoslovnaLogika;


namespace SmartSoft
{
    public partial class FormaPrijava : Form
    {
        public FormaPrijava()
        {
            InitializeComponent();
        }

        private void btnPrikaziLozinku_Click( // funkcija za ono oko za vidljivost lozinke 
            object? sender, EventArgs e)
        {
            txtLozinka.UseSystemPasswordChar =
                !txtLozinka.UseSystemPasswordChar;
        }

        private void btnPrijaviSe_Click_1(object sender, EventArgs e)
        {
            SmartSoft.PoslovnaLogika.PoslovnaPrijava prijava =
                new SmartSoft.PoslovnaLogika.PoslovnaPrijava();

            bool uspesno = prijava.ProveriPrijavu(
                txtKorisnickoIme.Text,
                txtLozinka.Text);

            if (uspesno)
            {
                MessageBox.Show(
                    "Uspešno ste se prijavili.",
                    "Uspešna prijava");

                string punoIme = prijava.PunoIme;
                string uloga = prijava.Uloga;

                txtKorisnickoIme.Text = "";
                txtLozinka.Text = "";

                Hide();


                using (GlavnaForma glavna = new GlavnaForma(
                    punoIme, uloga, prijava.KorisnikId))// ovo KorisnikId koristi se kasnije za fazu "Pocetno stanje"
                {
                    glavna.ShowDialog();
                   

                }
                Show();
                txtKorisnickoIme.Focus(); // kursor se vraca na polje za unos korisnickog imena nakon sto se zatvori glavna forma tipa kada se klikne na dugme "Odjava" u glavnoj formi
            }
            else
            {
                MessageBox.Show(
                    "Uneli ste neispravne podatke.", "Greska");
            }
        }
    }
}