using SmartSoft.PoslovnaLogika;


namespace SmartSoft
{
    public partial class FormaPrijava : Form
    {
        public FormaPrijava()
        {
            InitializeComponent();
        }

        private void btnPrikaziLozinku_Click(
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

                using (GlavnaForma glavna = new GlavnaForma(
                    punoIme, uloga, prijava.KorisnikId))
                {
                    glavna.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show(
                    "Uneli ste neispravne podatke.", "Greska");
            }
        }
    }
}