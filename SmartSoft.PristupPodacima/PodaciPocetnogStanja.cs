using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SmartSoft.PristupPodacima
{
    public class PodaciPocetnogStanja
    {
        public DataTable UcitajGodine()
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Godina, DatumOd, DatumDo " +
                "FROM dbo.PoslovnaGodina ORDER BY Godina DESC",
                konekcija);// DESC OPADAJUCI REDDOSLED U OVOM SLUCAJU PO GODINAMA

            using var adapter = new SqlDataAdapter(komanda);

            DataTable godine = new DataTable();
            adapter.Fill(godine);

            return godine;
        }

        public DataTable UcitajKonta()
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Sifra, Naziv, Aktivan, " +
                "Sifra + N' — ' + Naziv AS Prikaz " +
                "FROM dbo.Konto ORDER BY Sifra",
                konekcija); // SLOVO N PODRZAVA UNICODE TIPA Š Ć ITD.... A OVDE SE SIFRA I NAZIV SPAJAU U JEDAN PARAMETAR PRIKAZ U REZULTATAU

            using var adapter = new SqlDataAdapter(komanda);

            DataTable konta = new DataTable();
            adapter.Fill(konta);

            return konta;
        }

        public DataTable UcitajPartnere()
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Sifra, Naziv, " +
                "Sifra + N' — ' + Naziv AS Prikaz " +
                "FROM dbo.Partner ORDER BY Sifra",
                konekcija);

            using var adapter = new SqlDataAdapter(komanda);

            DataTable partneri = new DataTable();
            adapter.Fill(partneri);

            return partneri;
        }

        public DataTable UcitajPocetnoStanje(int godinaId)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Broj, Datum, Status " +
                "FROM dbo.Nalog " +
                "WHERE PoslovnaGodinaId = @godinaId " +
                "AND Vrsta = N'Početno stanje'",
                konekcija);

            komanda.Parameters.Add(
                "@godinaId", SqlDbType.Int).Value = godinaId;

            using var adapter = new SqlDataAdapter(komanda);

            DataTable pocetnoStanje = new DataTable();
            adapter.Fill(pocetnoStanje);

            return pocetnoStanje;
        }

        public DataTable UcitajStavke(int godinaId)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT s.KontoId, s.PartnerId, s.Duguje, s.Potrazuje " +
                "FROM dbo.StavkaNaloga AS s " +
                "INNER JOIN dbo.Nalog AS n ON n.Id = s.NalogId " +
                "WHERE n.PoslovnaGodinaId = @godinaId " +
                "AND n.Vrsta = N'Početno stanje' " +
                "ORDER BY s.RedniBroj",
                konekcija);

            komanda.Parameters.Add(
                "@godinaId", SqlDbType.Int).Value = godinaId;

            using var adapter = new SqlDataAdapter(komanda);

            DataTable stavke = new DataTable();
            adapter.Fill(stavke);

            return stavke;
        }

        public bool PrviPeriodJeOtvoren(int godinaId)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) " +
                "FROM dbo.PoslovniPeriod AS p " +
                "INNER JOIN dbo.PoslovnaGodina AS g " +
                "ON g.Id = p.PoslovnaGodinaId " +
                "WHERE g.Id = @godinaId " +
                "AND p.RedniBroj = 1 " +
                "AND p.DatumOd = g.DatumOd " +
                "AND p.Zakljucan = 0",
                konekcija);

            komanda.Parameters.Add(
                "@godinaId", SqlDbType.Int).Value = godinaId;

            return (int)komanda.ExecuteScalar() > 0;
        }

        public bool SacuvajPocetnoStanje(
            int godinaId, int korisnikId, DataTable stavke)
        {
            if (stavke.Rows.Count == 0)
            {
                return false;
            }

            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var transakcija = konekcija.BeginTransaction();

            try
            {
                using var komandaGodina = new SqlCommand(
                    "SELECT g.DatumOd " +
                    "FROM dbo.PoslovnaGodina AS g WITH (UPDLOCK, HOLDLOCK) " +
                    "INNER JOIN dbo.PoslovniPeriod AS p WITH (UPDLOCK, HOLDLOCK) " +
                    "ON p.PoslovnaGodinaId = g.Id " +
                    "WHERE g.Id = @godinaId " +
                    "AND p.RedniBroj = 1 " +
                    "AND p.DatumOd = g.DatumOd " +
                    "AND p.Zakljucan = 0",
                    konekcija,
                    transakcija);// U SUSTINI UPDLOCK I HOLDLOCK SPRECAVAJU DRUGIM TRANSAKCIJAMA DA ISTOVREMENO MENJAU PODATKE NAD KOJIM OVE TRANSAKCIJETRENUTNO MANIPULISU BAR DOK SE IZVRSAVAJU

                komandaGodina.Parameters.Add(
                    "@godinaId", SqlDbType.Int).Value = godinaId;

                object? datumIzBaze = komandaGodina.ExecuteScalar();

                if (datumIzBaze == null || datumIzBaze == DBNull.Value)
                {
                    return false;
                }

                DateTime datum = (DateTime)datumIzBaze;

                using var komandaKorisnik = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Korisnik WITH (HOLDLOCK) " +
                    "WHERE Id = @korisnikId AND Aktivan = 1",
                    konekcija,
                    transakcija);

                komandaKorisnik.Parameters.Add(
                    "@korisnikId", SqlDbType.Int).Value = korisnikId;

                if ((int)komandaKorisnik.ExecuteScalar() == 0)
                {
                    return false;
                }

                using var komandaProvera = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Nalog " +
                    "WHERE PoslovnaGodinaId = @godinaId " +
                    "AND Vrsta = N'Početno stanje'",
                    konekcija,
                    transakcija);

                komandaProvera.Parameters.Add(
                    "@godinaId", SqlDbType.Int).Value = godinaId;

                if ((int)komandaProvera.ExecuteScalar() > 0)
                {
                    return false;
                }

                using var komandaNalog = new SqlCommand(
                    "INSERT INTO dbo.Nalog " +
                    "(PoslovnaGodinaId, Broj, Datum, Opis, Vrsta, Status, " +
                    "KreiraoKorisnikId, ProknjizioKorisnikId, DatumKnjizenja) " +
                    "OUTPUT INSERTED.Id " +
                    "VALUES (@godinaId, @broj, @datum, " +
                    "N'Početno stanje poslovne godine', " +
                    "N'Početno stanje', N'Proknjižen', " +
                    "@korisnikId, @korisnikId, SYSUTCDATETIME())",
                    konekcija,
                    transakcija);// OUTPUT INSERTED.Id VRACA VREDNOST Id od NOVOG NALOGA KOJI JE DODAT...

                komandaNalog.Parameters.Add(
                    "@godinaId", SqlDbType.Int).Value = godinaId;

                komandaNalog.Parameters.Add(
                    "@broj", SqlDbType.NVarChar, 30).Value =
                    "PS-" + datum.Year;

                komandaNalog.Parameters.Add(
                    "@datum", SqlDbType.Date).Value = datum;

                komandaNalog.Parameters.Add(
                    "@korisnikId", SqlDbType.Int).Value = korisnikId;

                int nalogId = (int)komandaNalog.ExecuteScalar();

                int redniBroj = 1;

                foreach (DataRow stavka in stavke.Rows)
                {
                    using var komandaStavka = new SqlCommand(
                        "INSERT INTO dbo.StavkaNaloga " +
                        "(NalogId, RedniBroj, KontoId, PartnerId, " +
                        "Opis, Duguje, Potrazuje) " +
                        "SELECT @nalogId, @redniBroj, @kontoId, @partnerId, " +
                        "N'Početno stanje', @duguje, @potrazuje " +
                        "WHERE EXISTS " +
                        "(SELECT 1 FROM dbo.Konto WITH (HOLDLOCK) " +
                        "WHERE Id = @kontoId AND Aktivan = 1) " +
                        "AND (@partnerId IS NULL OR EXISTS " +
                        "(SELECT 1 FROM dbo.Partner WITH (HOLDLOCK) " +
                        "WHERE Id = @partnerId))",
                        konekcija,
                        transakcija);// ovde SELECT 1 ZNACI DA SE PROVERI POSTOJANJE KONTA I VRACA 1 UKOLIKO POSTOJI 

                    komandaStavka.Parameters.Add(
                        "@nalogId", SqlDbType.Int).Value = nalogId;

                    komandaStavka.Parameters.Add(
                        "@redniBroj", SqlDbType.Int).Value = redniBroj;

                    komandaStavka.Parameters.Add(
                        "@kontoId", SqlDbType.Int).Value =
                        stavka["KontoId"];// PRISTUP POLJIMA TABELE ZA PRIKAZ

                    komandaStavka.Parameters.Add(
                        "@partnerId", SqlDbType.Int).Value =
                        stavka["PartnerId"];

                    SqlParameter duguje =
                        komandaStavka.Parameters.Add(
                            "@duguje", SqlDbType.Decimal);

                    duguje.Precision = 18;// najvise 18 cifara ukupno
                    duguje.Scale = 2;// od toga dve cifre su iza decimalnog zareza
                    duguje.Value = stavka["Duguje"];

                    SqlParameter potrazuje =
                        komandaStavka.Parameters.Add(
                            "@potrazuje", SqlDbType.Decimal);

                    potrazuje.Precision = 18;
                    potrazuje.Scale = 2;
                    potrazuje.Value = stavka["Potrazuje"];

                    if (komandaStavka.ExecuteNonQuery() != 1)
                    {
                        return false;
                    }

                    redniBroj++;
                }

                transakcija.Commit();

                return true;
            }
            catch (SqlException greska)
                when (greska.Number == 2601 || greska.Number == 2627)
            {
                return false;
            }
        }
    }
}