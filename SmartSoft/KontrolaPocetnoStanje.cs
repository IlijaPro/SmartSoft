using SmartSoft.PoslovnaLogika;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SmartSoft
{
    public partial class KontrolaPocetnoStanje : UserControl
    {
        private readonly PoslovnoPocetnoStanje poslovnoStanje =
            new PoslovnoPocetnoStanje();// OVDE POVEZUJEMO KONTROLU SA POSLOVNOM LOGIKOM PREKO OBJEKTA "poslovnoStanje

        private DataTable stavke = new DataTable();
        private readonly BindingSource izvorStavki = new BindingSource();

        private readonly CultureInfo kultura =
            CultureInfo.GetCultureInfo("sr-Latn-RS");

        private int prijavljeniKorisnikId;
        private int ucitanaGodinaId;

        private bool priprema = true;
        private bool dozvoljenUnos;

        public bool ImaIzmena { get; private set; }

        public KontrolaPocetnoStanje()// POCETNO STANJE DUGMATI KADA JOS NISTA NIJE UNESENO... 
        {
            InitializeComponent();

            btnDodajStavku.Enabled = false;
            btnUkloniStavku.Enabled = false;
            btnSacuvaj.Enabled = false;

            tabelaStavke.ReadOnly = true;
        }

        public KontrolaPocetnoStanje(int korisnikId) : this()
        {
            prijavljeniKorisnikId = korisnikId;

            try
            {
                tabelaStavke.AutoGenerateColumns = false;

                kolonaKonto.DataPropertyName = "KontoId";
                kolonaKonto.ValueType = typeof(int);

                kolonaPartner.DataPropertyName = "PartnerId";
                kolonaPartner.ValueType = typeof(int);
                kolonaPartner.DefaultCellStyle.NullValue =
                    "— Bez partnera —";

                kolonaDuguje.DataPropertyName = "Duguje";
                kolonaDuguje.ValueType = typeof(decimal);
                kolonaDuguje.DefaultCellStyle.Format = "N2";
                kolonaDuguje.DefaultCellStyle.FormatProvider = kultura;
                kolonaDuguje.DefaultCellStyle.DataSourceNullValue = 0m;

                kolonaPotrazuje.DataPropertyName = "Potrazuje";
                kolonaPotrazuje.ValueType = typeof(decimal);
                kolonaPotrazuje.DefaultCellStyle.Format = "N2";
                kolonaPotrazuje.DefaultCellStyle.FormatProvider = kultura;
                kolonaPotrazuje.DefaultCellStyle.DataSourceNullValue = 0m;

                stavke = poslovnoStanje.NapraviTabeluStavki();

                izvorStavki.DataSource = stavke;
                tabelaStavke.DataSource = izvorStavki;

                UcitajListe();

                cmbGodina.DisplayMember = "Godina";
                cmbGodina.ValueMember = "Id";
                cmbGodina.DataSource = poslovnoStanje.UcitajGodine();
                cmbGodina.SelectedIndex = -1;

                OsveziZbirove();
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri pripremi početnog stanja");
            }
            finally
            {
                priprema = false;
            }
        }

        private void UcitajListe()
        {
            kolonaKonto.DisplayMember = "Prikaz";
            kolonaKonto.ValueMember = "Id";
            kolonaKonto.DataSource = poslovnoStanje.UcitajKonta();

            DataTable partneri = poslovnoStanje.UcitajPartnere();

            DataTable listaPartnera = new DataTable();
            listaPartnera.Columns.Add("Id", typeof(int));
            listaPartnera.Columns.Add("Prikaz", typeof(string));

            listaPartnera.Rows.Add(
                DBNull.Value, "— Bez partnera —");

            foreach (DataRow partner in partneri.Rows)
            {
                listaPartnera.Rows.Add(
                    partner["Id"],
                    partner["Prikaz"]);
            }

            kolonaPartner.DisplayMember = "Prikaz";
            kolonaPartner.ValueMember = "Id";
            kolonaPartner.DataSource = listaPartnera;
        }

        private bool PotvrdiUnos()
        {
            if (!tabelaStavke.EndEdit())
            {
                return false;
            }

            izvorStavki.EndEdit();

            return true;
        }

        private void OsveziZbirove()
        {
            poslovnoStanje.IzracunajZbirove(stavke);// stavke su ovde definisane kao objekat klase DataTable() gore na vrhu je definisano

            decimal duguje = poslovnoStanje.UkupnoDuguje;
            decimal potrazuje = poslovnoStanje.UkupnoPotrazuje;
            decimal razlika = duguje - potrazuje;

            lblUkupnoDuguje.Text = duguje.ToString("N2", kultura);
            lblUkupnoPotrazuje.Text = potrazuje.ToString("N2", kultura);
            lblIznosRazlike.Text = razlika.ToString("N2", kultura);

            if (razlika == 0)
            {
                lblIznosRazlike.ForeColor = Color.White;
            }
            else
            {
                lblIznosRazlike.ForeColor = Color.LightCoral;
            }
        }

        private void PodesiDugmad()// ovde podesavamo dugmadi da li su omoguceni ili ne u zavisnosti na to da li je odabrana poslovna godina
        {
            bool istaGodina =
                cmbGodina.SelectedIndex >= 0 &&
                Convert.ToInt32(cmbGodina.SelectedValue) ==
                ucitanaGodinaId;

            bool mozeUnos = dozvoljenUnos && istaGodina;

            tabelaStavke.ReadOnly = !mozeUnos;
            btnDodajStavku.Enabled = mozeUnos;
            btnUkloniStavku.Enabled = mozeUnos;
            btnSacuvaj.Enabled = mozeUnos;
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            if (cmbGodina.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Izaberite poslovnu godinu.",
                    "Početno stanje");

                return;
            }

            if (ImaIzmena)
            {
                DialogResult odgovor = MessageBox.Show(
                    "Postoje nesačuvane izmene. " +
                    "Da li želite da ih odbacite i učitate stanje?",
                    "Učitavanje početnog stanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (odgovor != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                priprema = true;

                tabelaStavke.CancelEdit();
                izvorStavki.CancelEdit();

                dozvoljenUnos = false;
                ucitanaGodinaId = 0;
                PodesiDugmad();

                stavke = poslovnoStanje.NapraviTabeluStavki();
                izvorStavki.DataSource = stavke;

                UcitajListe();

                int godinaId =
                    Convert.ToInt32(cmbGodina.SelectedValue);

                DataTable pocetnoStanje =
                    poslovnoStanje.UcitajPocetnoStanje(godinaId);

                if (pocetnoStanje.Rows.Count > 0)
                {
                    DataTable sacuvaneStavke =
                        poslovnoStanje.UcitajStavke(godinaId);

                    foreach (DataRow stavka in sacuvaneStavke.Rows)
                    {
                        stavke.Rows.Add(
                            stavka["KontoId"],
                            stavka["PartnerId"],
                            stavka["Duguje"],
                            stavka["Potrazuje"]);
                    }

                    lblStatus.Text =
                        "Godina " + cmbGodina.Text +
                        " — postojeće stanje, " +
                        pocetnoStanje.Rows[0]["Status"] +
                        ". Samo pregled.";

                    dozvoljenUnos = false;
                }
                else
                {
                    lblStatus.Text =
                        "Godina " + cmbGodina.Text +
                        " — početno stanje nije uneto.";

                    dozvoljenUnos = true;
                }

                ucitanaGodinaId = godinaId;
                ImaIzmena = false;

                OsveziZbirove();
                PodesiDugmad();
            }
            catch (Exception greska)
            {
                dozvoljenUnos = false;
                ucitanaGodinaId = 0;
                PodesiDugmad();

                lblStatus.Text = "Učitavanje nije uspelo.";

                MessageBox.Show(
                    greska.Message,
                    "Greška pri učitavanju početnog stanja");
            }
            finally
            {
                priprema = false;
            }
        }

        private void btnDodajStavku_Click(
            object sender, EventArgs e)
        {
            if (!btnDodajStavku.Enabled || !PotvrdiUnos())
            {
                return;
            }

            stavke.Rows.Add(
                DBNull.Value,
                DBNull.Value,
                0m,
                0m);

            ImaIzmena = true;

            tabelaStavke.CurrentCell =
                tabelaStavke.Rows[tabelaStavke.Rows.Count - 1]
                    .Cells["kolonaKonto"];// ovo kad unesem uspesnu stavku pa me vrati tako da se automatski selektuje polje kolonakonto u poslednjoj koloni

            OsveziZbirove();
        }

        private void btnUkloniStavku_Click(
            object sender, EventArgs e)
        {
            if (!btnUkloniStavku.Enabled)
            {
                return;
            }

            if (tabelaStavke.CurrentRow == null)
            {
                MessageBox.Show(
                    "Izaberite stavku koju želite da uklonite.",
                    "Uklanjanje stavke");

                return;
            }

            if (!PotvrdiUnos())
            {
                return;
            }

            DataRowView stavka =
                (DataRowView)tabelaStavke.CurrentRow.DataBoundItem;

            stavke.Rows.Remove(stavka.Row);

            ImaIzmena = true;
            OsveziZbirove();
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (!btnSacuvaj.Enabled || !PotvrdiUnos())
            {
                return;
            }

            DialogResult potvrda = MessageBox.Show(
                "Da li želite da sačuvate i proknjižite " +
                "početno stanje? Nakon toga ovde je moguć samo pregled.",
                "Čuvanje početnog stanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (potvrda != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool uspesno =
                    poslovnoStanje.SacuvajPocetnoStanje(
                        ucitanaGodinaId,
                        prijavljeniKorisnikId,
                        stavke);

                MessageBox.Show(
                    poslovnoStanje.Poruka,
                    "Početno stanje");

                OsveziZbirove();

                if (uspesno)
                {
                    ImaIzmena = false;
                    dozvoljenUnos = false;
                    PodesiDugmad();

                    btnUcitaj_Click(sender, e);
                }
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Greška pri čuvanju početnog stanja");
            }
        }

        private void cmbGodina_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!priprema)
            {
                PodesiDugmad();
            }
        }

        private void tabelaStavke_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (priprema || !dozvoljenUnos || e.RowIndex < 0)
            {
                return;
            }

            ImaIzmena = true;
            OsveziZbirove();
        }

        private void tabelaStavke_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (priprema)
            {
                return;
            }

            if (tabelaStavke.IsCurrentCellDirty &&
                tabelaStavke.CurrentCell is DataGridViewComboBoxCell)
            {
                tabelaStavke.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void tabelaStavke_DataError(
            object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;

            MessageBox.Show(
                "Proverite izabrani konto ili partnera i unesene iznose. " +
                "Za decimalni deo koristite zarez, na primer 1000,50.",
                "Neispravan podatak");
        }
    }
}