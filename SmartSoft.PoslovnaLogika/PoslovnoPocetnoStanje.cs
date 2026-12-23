using SmartSoft.PristupPodacima;
using System;
using System.Data;

namespace SmartSoft.PoslovnaLogika
{
    public class PoslovnoPocetnoStanje
    {
        public string Poruka { get; private set; } = "";

        public decimal UkupnoDuguje { get; private set; }
        public decimal UkupnoPotrazuje { get; private set; }

        public DataTable UcitajGodine()
        {
            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            return podaci.UcitajGodine();
        }

        public DataTable UcitajKonta()
        {
            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            return podaci.UcitajKonta();
        }

        public DataTable UcitajPartnere()
        {
            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            return podaci.UcitajPartnere();
        }

        public DataTable UcitajPocetnoStanje(int godinaId)
        {
            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            return podaci.UcitajPocetnoStanje(godinaId);
        }

        public DataTable UcitajStavke(int godinaId)
        {
            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            return podaci.UcitajStavke(godinaId);
        }

        public DataTable NapraviTabeluStavki()
        {
            DataTable stavke = new DataTable();

            stavke.Columns.Add("KontoId", typeof(int));
            stavke.Columns.Add("PartnerId", typeof(int));

            DataColumn duguje =
                stavke.Columns.Add("Duguje", typeof(decimal));

            duguje.DefaultValue = 0m;

            DataColumn potrazuje =
                stavke.Columns.Add("Potrazuje", typeof(decimal));

            potrazuje.DefaultValue = 0m;

            return stavke;
        }

        public void IzracunajZbirove(DataTable stavke)
        {
            UkupnoDuguje = 0m;// OVO M ZNACI DA NULU POSTAVLJAJU NA DECIMAL
            UkupnoPotrazuje = 0m;

            foreach (DataRow stavka in stavke.Rows)
            {
                if (stavka.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (!stavka.IsNull("Duguje"))
                {
                    UkupnoDuguje +=
                        Convert.ToDecimal(stavka["Duguje"]);
                }

                if (!stavka.IsNull("Potrazuje"))
                {
                    UkupnoPotrazuje +=
                        Convert.ToDecimal(stavka["Potrazuje"]);
                }
            }
        }

        public bool SacuvajPocetnoStanje(
            int godinaId,
            int korisnikId,
            DataTable stavke)
        {
            Poruka = "";
            UkupnoDuguje = 0m;
            UkupnoPotrazuje = 0m;

            if (godinaId <= 0)
            {
                Poruka = "Izaberite poslovnu godinu.";
                return false;
            }

            if (korisnikId <= 0)
            {
                Poruka = "Nije prepoznat prijavljeni korisnik.";
                return false;
            }

            // Uzimamo postojeće redove bez obrisanih stavki.
            stavke = stavke.DefaultView.ToTable();

            if (stavke.Rows.Count < 2)
            {
                Poruka = "Unesite najmanje dve stavke početnog stanja.";
                return false;
            }

            PodaciPocetnogStanja podaci =
                new PodaciPocetnogStanja();

            DataTable postojeceStanje =
                podaci.UcitajPocetnoStanje(godinaId);

            if (postojeceStanje.Rows.Count > 0)
            {
                Poruka =
                    "Početno stanje za izabranu godinu već postoji.";

                return false;
            }

            if (!podaci.PrviPeriodJeOtvoren(godinaId))
            {
                Poruka =
                    "Prvi period izabrane godine nije otvoren " +
                    "ili nije formiran.";

                return false;
            }

            DataTable konta = podaci.UcitajKonta();
            DataTable partneri = podaci.UcitajPartnere();

            int redniBroj = 1;

            foreach (DataRow stavka in stavke.Rows)
            {
                if (!int.TryParse(
                    Convert.ToString(stavka["KontoId"]),
                    out int kontoId) || kontoId <= 0)
                {
                    Poruka =
                        "Izaberite konto u stavci " + redniBroj + ".";

                    return false;
                }

                DataRow[] pronadjenaKonta = konta.Select(
                    "Id = " + kontoId + " AND Aktivan = true");

                if (pronadjenaKonta.Length == 0)
                {
                    Poruka =
                        "Konto u stavci " + redniBroj +
                        " ne postoji ili nije aktivan.";

                    return false;
                }

                if (!stavka.IsNull("PartnerId"))
                {
                    if (!int.TryParse(
                        Convert.ToString(stavka["PartnerId"]),
                        out int partnerId) || partnerId <= 0)
                    {
                        Poruka =
                            "Izaberite ispravnog partnera u stavci " +
                            redniBroj + ".";

                        return false;
                    }

                    DataRow[] pronadjeniPartneri =
                        partneri.Select("Id = " + partnerId);

                    if (pronadjeniPartneri.Length == 0)
                    {
                        Poruka =
                            "Partner u stavci " + redniBroj +
                            " ne postoji.";

                        return false;
                    }
                }

                if (!decimal.TryParse(
                    Convert.ToString(stavka["Duguje"]),
                    out decimal duguje) ||
                    !decimal.TryParse(
                    Convert.ToString(stavka["Potrazuje"]),
                    out decimal potrazuje))
                {
                    Poruka =
                        "Unesite ispravne iznose u stavci " +
                        redniBroj + ".";

                    return false;
                }

                if (duguje < 0 || potrazuje < 0)
                {
                    Poruka =
                        "Iznosi ne mogu biti negativni. Stavka: " +
                        redniBroj + ".";

                    return false;
                }

                if ((duguje == 0 && potrazuje == 0) ||
                    (duguje > 0 && potrazuje > 0))
                {
                    Poruka =
                        "U stavci " + redniBroj +
                        " unesite pozitivan iznos samo na jednu " +
                        "stranu: duguje ili potražuje.";

                    return false;
                }

                if (decimal.Round(duguje, 2) != duguje ||
                    decimal.Round(potrazuje, 2) != potrazuje)
                {
                    Poruka =
                        "Iznosi mogu imati najviše dve decimale. " +
                        "Stavka: " + redniBroj + ".";

                    return false;
                }

                if (duguje > 9999999999999999.99m ||
                    potrazuje > 9999999999999999.99m)
                {
                    Poruka =
                        "Iznos u stavci " + redniBroj +
                        " prelazi dozvoljenu vrednost.";

                    return false;
                }

                redniBroj++;
            }

            IzracunajZbirove(stavke);

            if (UkupnoDuguje != UkupnoPotrazuje)
            {
                Poruka =
                    "Početno stanje nije u ravnoteži. " +
                    "Ukupno duguje i potražuje moraju biti jednaki.";

                return false;
            }

            if (podaci.SacuvajPocetnoStanje(
                godinaId, korisnikId, stavke))
            {
                Poruka = "Početno stanje je uspešno sačuvano.";
                return true;
            }
            else
            {
                Poruka =
                    "Početno stanje nije sačuvano. " +
                    "Ponovo učitajte godinu i proverite status " +
                    "perioda, korisnika i izabranih podataka.";

                return false;
            }
        }
    }
}