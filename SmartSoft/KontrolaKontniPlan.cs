using SmartSoft.PoslovnaLogika;
using System;
using System.Data;
using System.Windows.Forms;

namespace SmartSoft
{
    public partial class KontrolaKontniPlan : UserControl
    {
        public KontrolaKontniPlan()
        {
            InitializeComponent();
            UcitajKonta();
        }

        private void UcitajKonta()
        {
            try
            {
                PoslovnaKonta poslovnaKonta = new PoslovnaKonta();

                DataTable konta =
                    poslovnaKonta.UcitajKonta(txtPretraga.Text);

                tabelaKonta.AutoGenerateColumns = true; // ovde se definise da li ce se kolone tabele automatski definisati ili ne... 
                tabelaKonta.DataSource = konta;

                tabelaKonta.Columns[0].Visible = false;
                tabelaKonta.Columns[1].HeaderText = "Šifra";
                tabelaKonta.Columns[2].HeaderText = "Naziv konta";
                tabelaKonta.Columns[3].HeaderText = "Vrsta";
                tabelaKonta.Columns[4].HeaderText = "Aktivan"; // ovde se definisu nazivi kolona tabele za prikaz podataka na formi

                tabelaKonta.ClearSelection();
                tabelaKonta.CurrentCell = null;

                lblBrojKonta.Text =
                    "Broj prikazanih konta: " + konta.Rows.Count; // ovde se definise broj konti
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri učitavanju konta");
            }
        }

        private void txtPretraga_TextChanged(
            object sender, EventArgs e)
        {
            UcitajKonta();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (FormaKonto forma = new FormaKonto())
            {
                if (forma.ShowDialog(this) == DialogResult.OK)
                {
                    UcitajKonta();
                }
            }
        }

       
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (tabelaKonta.CurrentRow == null || !tabelaKonta.CurrentRow.Selected)
            {
                MessageBox.Show(
                    "Izaberite iz tabele red podataka o kontu koji želite da obrišete.",
                    "Brisanje konta");

                return;
            }

            DataRowView konto =
                (DataRowView)tabelaKonta.CurrentRow.DataBoundItem;

            int id = (int)konto["Id"]; // DOBIJANJE TOG ID-A SELEKCIJE....
            string sifra = (string)konto["Sifra"];
            string naziv = (string)konto["Naziv"];

            DialogResult potvrda = MessageBox.Show("Da li želite da obrišete konto " + sifra + " — " + naziv + "?", "Potvrda brisanja", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (potvrda != DialogResult.Yes)
            {
                return;
            }

            try
            {
                PoslovnaKonta poslovnaKonta = new PoslovnaKonta();

                bool uspesno = poslovnaKonta.ObrisiKonto(id);

                MessageBox.Show(
                    poslovnaKonta.Poruka,
                    "Brisanje konta");

                if (uspesno)
                {
                    UcitajKonta();
                }
            }
            catch (Exception greska)
            {
                MessageBox.Show(greska.Message, "Greška pri brisanju konta");
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (tabelaKonta.CurrentRow == null ||
                !tabelaKonta.CurrentRow.Selected)
            {
                MessageBox.Show(
                    "Izaberite iz tabele red podataka o kontu koji želite da izmenite.",
                    "Izmena konta");

                return;
            }

            DataRowView konto =
                (DataRowView)tabelaKonta.CurrentRow.DataBoundItem;

            int id = (int)konto["Id"];
            string sifra = (string)konto["Sifra"];
            string naziv = (string)konto["Naziv"];
            string vrsta = (string)konto["Vrsta"];
            bool aktivan = (bool)konto["Aktivan"];

            using (FormaKonto forma =
                new FormaKonto(id, sifra, naziv, vrsta, aktivan))
            {
                if (forma.ShowDialog(this) == DialogResult.OK) // da li su uspesno izmenjeni podaci ako jesu onda se iscitavaju svi podaci iz baze i osvezavaju u tabeli za prikaz na formi  
                {
                    UcitajKonta();
                }
            }
        }
    }
}