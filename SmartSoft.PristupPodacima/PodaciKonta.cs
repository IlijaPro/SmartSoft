using Microsoft.Data.SqlClient;
using System.Data;

namespace SmartSoft.PristupPodacima
{
    public class PodaciKonta
    {
        public DataTable UcitajKonta(string pretraga = "")
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Sifra, Naziv, Vrsta, Aktivan " +
                "FROM dbo.Konto " +
                "WHERE Sifra LIKE @pretraga OR Naziv LIKE @pretraga " +                                                                
                   "ORDER BY Sifra",
                konekcija);// ovo LIKE znaci da sql naredjuje da trazi podatke na nacin kako je odmah tu dole definisana promenljiva podatak

            komanda.Parameters.Add(
                "@pretraga", SqlDbType.NVarChar, -1).Value =
                "%" + pretraga + "%";// ovo -1 znaci da moze biti maksimalna duzina stringa za tip promenljive nvarchar, a znak procenat moze miti bilo koji string pre i posle trazenog podatka

            using var adapter = new SqlDataAdapter(komanda);

            DataTable konta = new DataTable();
            adapter.Fill(konta);

            return konta;
        }

        public bool PostojiSifra(string sifra, int izuzetakId = 0)// ova funkcija proverava da li konto sa odredjenom sifrom vec postoji a ovaj parametar izuzetakId je vrednost koju dobije svaki konto u momentu kada ka selekutujemo u tabeli i to na formi da bi program pamtio koji konto sa kojim id-em je selektovan
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Konto " +
                "WHERE Sifra = @sifra AND Id <> @id",
                konekcija); // ovaj znak <> znaci gde nije jednako

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = izuzetakId;

            int brojKonta = (int)komanda.ExecuteScalar();

            return brojKonta > 0;// ako je ovaj uslov tacan vraca true u suprotnom false
        }

        public bool KontoJeKoriscen(int id) // ova metoda proverava vezu izmedju tabela stavka naloga i konta pomocu primarnog i stranog kljuca
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.StavkaNaloga " +
                "WHERE KontoId = @id",
                konekcija); // u ovom slucaju primarni kljuc tabele StavkaNaloga je ovde id a strani KontoId

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            int brojStavki = (int)komanda.ExecuteScalar();

            return brojStavki > 0; // ako je ovo tacno vraca true u suprotnom false
        }

        public bool DodajKonto(
            string sifra, string naziv, string vrsta, bool aktivan)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "INSERT INTO dbo.Konto (Sifra, Naziv, Vrsta, Aktivan) " +
                "VALUES (@sifra, @naziv, @vrsta, @aktivan)",
                konekcija);

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@naziv", SqlDbType.NVarChar, 200).Value = naziv;

            komanda.Parameters.Add(
                "@vrsta", SqlDbType.NVarChar, 30).Value = vrsta;

            komanda.Parameters.Add(
                "@aktivan", SqlDbType.Bit).Value = aktivan;

            try
            {
                return komanda.ExecuteNonQuery() == 1; // da li je sa baze uticala na dodavanje 1 reda ako jeste vraca true a ako nije vraca false i ide u catch naredbu
            }
            catch (SqlException greska)
                when (greska.Number == 2601 || greska.Number == 2627)// ovaj objekat greska kupi signale greske ako dodje do njih... ticu se ponavljanja jedinstvenih identifikatora i sifri konta
            {
                return false;
            }
        }

        public bool IzmeniKonto(
            int id, string sifra, string naziv,
            string vrsta, bool aktivan)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "UPDATE dbo.Konto " +
                "SET Sifra = @sifra, Naziv = @naziv, " +
                "Vrsta = @vrsta, Aktivan = @aktivan " +
                "WHERE Id = @id",
                konekcija);

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@naziv", SqlDbType.NVarChar, 200).Value = naziv;

            komanda.Parameters.Add(
                "@vrsta", SqlDbType.NVarChar, 30).Value = vrsta;

            komanda.Parameters.Add(
                "@aktivan", SqlDbType.Bit).Value = aktivan;

            try
            {
                return komanda.ExecuteNonQuery() == 1;
            }
            catch (SqlException greska)
                when (greska.Number == 2601 || greska.Number == 2627)
            {
                return false;
            }
        }

        public bool ObrisiKonto(int id)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "DELETE FROM dbo.Konto WHERE Id = @id",
                konekcija);

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            try
            {
                return komanda.ExecuteNonQuery() == 1;
            }
            catch (SqlException greska) when (greska.Number == 547)
            {
                return false;
            }
        }
    }
}