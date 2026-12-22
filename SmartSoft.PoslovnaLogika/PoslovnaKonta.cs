using SmartSoft.PristupPodacima;
using System.Data;

namespace SmartSoft.PoslovnaLogika
{
    public class PoslovnaKonta
    {
        public string Poruka { get; private set; } = "";

        public DataTable UcitajKonta(string pretraga = "")
        {
            PodaciKonta podaci = new PodaciKonta();

            return podaci.UcitajKonta(pretraga.Trim());
        }

        private bool ProveriPodatke(
            string sifra, string naziv, string vrsta)
        {
            if (string.IsNullOrWhiteSpace(sifra) ||
                string.IsNullOrWhiteSpace(naziv) ||
                string.IsNullOrWhiteSpace(vrsta))
            {
                Poruka = "Unesite šifru, naziv i izaberite vrstu konta.";
                return false;
            }

            if (sifra.Length > 20 || naziv.Length > 200)
            {
                Poruka = "Šifra može imati do 20, a naziv do 200 znakova.";
                return false;
            }

            if (vrsta != "Aktiva" &&
                vrsta != "Pasiva" &&
                vrsta != "Prihodi" &&
                vrsta != "Rashodi" &&
                vrsta != "Vanbilansna evidencija")
            {
                Poruka = "Izaberite ponuđenu vrstu konta.";
                return false;
            }

            return true;
        }

        public bool DodajKonto(
            string sifra, string naziv, string vrsta, bool aktivan)
        {
            Poruka = "";

            sifra = sifra.Trim();
            naziv = naziv.Trim();
            vrsta = vrsta.Trim();

            if (!ProveriPodatke(sifra, naziv, vrsta))
            {
                return false;
            }

            PodaciKonta podaci = new PodaciKonta();

            if (podaci.PostojiSifra(sifra))
            {
                Poruka = "Konto sa tom šifrom već postoji.";
                return false;
            }

            if (podaci.DodajKonto(sifra, naziv, vrsta, aktivan))
            {
                Poruka = "Konto je uspešno dodat.";
                return true;
            }
            else
            {
                Poruka = "Konto nije dodat. Proverite da li šifra već postoji.";
                return false;
            }
        }

        public bool IzmeniKonto(
            int id, string sifra, string naziv,
            string vrsta, bool aktivan)
        {
            Poruka = "";

            if (id <= 0)
            {
                Poruka = "Izaberite konto za izmenu.";
                return false;
            }

            sifra = sifra.Trim();
            naziv = naziv.Trim();
            vrsta = vrsta.Trim();

            if (!ProveriPodatke(sifra, naziv, vrsta))
            {
                return false;
            }

            PodaciKonta podaci = new PodaciKonta();

            if (podaci.PostojiSifra(sifra, id))
            {
                Poruka = "Drugi konto već koristi tu šifru.";
                return false;
            }

            if (podaci.IzmeniKonto(id, sifra, naziv, vrsta, aktivan))
            {
                Poruka = "Konto je uspešno izmenjen.";
                return true;
            }
            else
            {
                Poruka =
                    "Konto nije izmenjen. Možda više ne postoji " +
                    "ili je šifra zauzeta.";

                return false;
            }
        }

        public bool ObrisiKonto(int id)
        {
            Poruka = "";

            if (id <= 0)
            {
                Poruka = "Izaberite konto za brisanje.";
                return false;
            }

            PodaciKonta podaci = new PodaciKonta();

            if (podaci.KontoJeKoriscen(id))
            {
                Poruka =
                    "Konto se koristi u stavkama naloga " +
                    "i ne može se obrisati.";

                return false;
            }

            if (podaci.ObrisiKonto(id))
            {
                Poruka = "Konto je uspešno obrisan.";
                return true;
            }
            else
            {
                Poruka =
                    "Konto nije obrisan. Možda više ne postoji " +
                    "ili je povezan sa drugim podacima.";

                return false;
            }
        }
    }
}