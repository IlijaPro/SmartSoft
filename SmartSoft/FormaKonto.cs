using SmartSoft.PoslovnaLogika;
using System;
using System.Windows.Forms;

namespace SmartSoft
{
    public partial class FormaKonto : Form
    {
        private int kontoId = 0;

        public FormaKonto()
        {
            InitializeComponent();

            Text = "SmartSoft — Dodavanje konta";
            lblNaslov.Text = "Novi konto";
        }

        public FormaKonto( // kostruktor koji daje promenljivama vrednosti koje su unesene sa forme 
            int id, string sifra, string naziv,
            string vrsta, bool aktivan) : this()
        {
            kontoId = id;

            txtSifra.Text = sifra;
            txtNaziv.Text = naziv;
            cmbVrsta.SelectedItem = vrsta;
            chkAktivan.Checked = aktivan;

            Text = "SmartSoft — Izmena konta";
            lblNaslov.Text = "Izmena konta";
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                PoslovnaKonta poslovnaKonta = new PoslovnaKonta();

                bool uspesno;

                if (kontoId == 0)
                {
                    uspesno = poslovnaKonta.DodajKonto(
                        txtSifra.Text,// tekstualni sadrzaj tekstualnog polja txtSifra kao argument poziva funkcije DodajKonto koa se nalazi unutar poslovne logike...
                        txtNaziv.Text,
                        cmbVrsta.Text,
                        chkAktivan.Checked);
                }
                else
                {
                    uspesno = poslovnaKonta.IzmeniKonto(
                        kontoId,
                        txtSifra.Text,
                        txtNaziv.Text,
                        cmbVrsta.Text,
                        chkAktivan.Checked);
                }

                MessageBox.Show(
                    poslovnaKonta.Poruka,
                    "Čuvanje konta");

                if (uspesno)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri čuvanju konta");
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            Close();
        }
        
    }
}