using SmartSoft.PoslovnaLogika;
using System;
using System.Data;
using System.Windows.Forms;

namespace SmartSoft
{
    public partial class KontrolaPartneri : UserControl
    {
        public KontrolaPartneri()
        {
            InitializeComponent();

            cmbVrsta.SelectedIndex = 0;

            UcitajPartnere();
        }

        private void UcitajPartnere()
        {
            try
            {
                PoslovniPartneri poslovniPartneri =
                    new PoslovniPartneri();

                DataTable partneri = poslovniPartneri.UcitajPartnere(txtPretraga.Text, cmbVrsta.Text);

                tabelaPartneri.AutoGenerateColumns = true;
                tabelaPartneri.DataSource = partneri;

                tabelaPartneri.Columns[0].Visible = false;

                tabelaPartneri.Columns[1].HeaderText = "Šifra";
                tabelaPartneri.Columns[2].HeaderText = "Naziv partnera";
                tabelaPartneri.Columns[3].HeaderText = "PIB";

                tabelaPartneri.Columns[4].Visible = false;

                tabelaPartneri.Columns[5].HeaderText = "Vrsta";

                tabelaPartneri.Columns[6].Visible = false;

                tabelaPartneri.Columns[7].HeaderText = "Mesto";

                tabelaPartneri.Columns[8].Visible = false;
                tabelaPartneri.Columns[9].Visible = false;

                tabelaPartneri.ClearSelection();
                tabelaPartneri.CurrentCell = null;

                lblBrojPartnera.Text =
                    "Broj prikazanih partnera: " +
                    partneri.Rows.Count;
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri učitavanju partnera");
            }
        }

        private void txtPretraga_TextChanged(
            object sender, EventArgs e)
        {
            UcitajPartnere();
        }

        private void cmbVrsta_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UcitajPartnere();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (FormaPartner forma = new FormaPartner())
            {
                if (forma.ShowDialog(this) == DialogResult.OK)
                {
                    UcitajPartnere();
                }
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (tabelaPartneri.CurrentRow == null ||
                !tabelaPartneri.CurrentRow.Selected)
            {
                MessageBox.Show(
                    "Izaberite partnera kojeg želite da izmenite.",
                    "Izmena partnera");

                return;
            }

            DataRowView partner =
                (DataRowView)tabelaPartneri.CurrentRow.DataBoundItem;

            int id = (int)partner["Id"];
            string sifra = (string)partner["Sifra"];
            string naziv = (string)partner["Naziv"];
            string pib = (string)partner["PIB"];
            string maticniBroj = (string)partner["MaticniBroj"];
            string vrsta = (string)partner["Vrsta"];
            string adresa = (string)partner["Adresa"];
            string mesto = (string)partner["Mesto"];

            string telefon = partner["Telefon"].ToString() ?? "";
            string email = partner["Email"].ToString() ?? "";

            using (FormaPartner forma = new FormaPartner(
                id,
                sifra,
                naziv,
                pib,
                maticniBroj,
                vrsta,
                adresa,
                mesto,
                telefon,
                email))
            {
                if (forma.ShowDialog(this) == DialogResult.OK)
                {
                    UcitajPartnere();
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (tabelaPartneri.CurrentRow == null ||
                !tabelaPartneri.CurrentRow.Selected)
            {
                MessageBox.Show(
                    "Izaberite partnera kojeg želite da obrišete.",
                    "Brisanje partnera");

                return;
            }

            DataRowView partner =
                (DataRowView)tabelaPartneri.CurrentRow.DataBoundItem;

            int id = (int)partner["Id"];
            string sifra = (string)partner["Sifra"];
            string naziv = (string)partner["Naziv"];

            DialogResult potvrda = MessageBox.Show(
                "Da li želite da obrišete partnera " +
                sifra + " — " + naziv + "?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (potvrda != DialogResult.Yes)
            {
                return;
            }

            try
            {
                PoslovniPartneri poslovniPartneri =
                    new PoslovniPartneri();

                bool uspesno =
                    poslovniPartneri.ObrisiPartnera(id);

                MessageBox.Show(
                    poslovniPartneri.Poruka,
                    "Brisanje partnera");

                if (uspesno)
                {
                    UcitajPartnere();
                }
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri brisanju partnera");
            }
        }

        
    }
}