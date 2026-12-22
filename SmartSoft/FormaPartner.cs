using SmartSoft.PoslovnaLogika;
using System;
using System.Windows.Forms;

namespace SmartSoft
{
    public partial class FormaPartner : Form
    {
        private int partnerId = 0;

        public FormaPartner()
        {
            InitializeComponent();

            Text = "SmartSoft — Dodavanje partnera";
            lblNaslov.Text = "Novi partner";
        }

        public FormaPartner(
            int id,
            string sifra,
            string naziv,
            string pib,
            string maticniBroj,
            string vrsta,
            string adresa,
            string mesto,
            string telefon,
            string email) : this()
        {
            partnerId = id;

            txtSifra.Text = sifra;
            txtNaziv.Text = naziv;
            txtPIB.Text = pib;
            txtMaticniBroj.Text = maticniBroj;
            cmbVrsta.SelectedItem = vrsta;
            txtAdresa.Text = adresa;
            txtMesto.Text = mesto;
            txtTelefon.Text = telefon;
            txtEmail.Text = email;

            Text = "SmartSoft — Izmena partnera";
            lblNaslov.Text = "Izmena partnera";
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                PoslovniPartneri poslovniPartneri =
                    new PoslovniPartneri();

                bool uspesno;

                if (partnerId == 0)
                {
                    uspesno = poslovniPartneri.DodajPartnera(
                        txtSifra.Text,
                        txtNaziv.Text,
                        txtPIB.Text,
                        txtMaticniBroj.Text,
                        cmbVrsta.Text,
                        txtAdresa.Text,
                        txtMesto.Text,
                        txtTelefon.Text,
                        txtEmail.Text);
                }
                else
                {
                    uspesno = poslovniPartneri.IzmeniPartnera(
                        partnerId,
                        txtSifra.Text,
                        txtNaziv.Text,
                        txtPIB.Text,
                        txtMaticniBroj.Text,
                        cmbVrsta.Text,
                        txtAdresa.Text,
                        txtMesto.Text,
                        txtTelefon.Text,
                        txtEmail.Text);
                }

                MessageBox.Show(
                    poslovniPartneri.Poruka,
                    "Čuvanje partnera");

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
                    "Greška pri čuvanju partnera");
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}