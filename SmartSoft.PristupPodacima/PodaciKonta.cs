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
                konekcija);

            komanda.Parameters.Add(
                "@pretraga", SqlDbType.NVarChar, -1).Value =
                "%" + pretraga + "%";

            using var adapter = new SqlDataAdapter(komanda);

            DataTable konta = new DataTable();
            adapter.Fill(konta);

            return konta;
        }

        public bool PostojiSifra(string sifra, int izuzetakId = 0)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Konto " +
                "WHERE Sifra = @sifra AND Id <> @id",
                konekcija);

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = izuzetakId;

            int brojKonta = (int)komanda.ExecuteScalar();

            return brojKonta > 0;
        }

        public bool KontoJeKoriscen(int id)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.StavkaNaloga " +
                "WHERE KontoId = @id",
                konekcija);

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            int brojStavki = (int)komanda.ExecuteScalar();

            return brojStavki > 0;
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
                return komanda.ExecuteNonQuery() == 1;
            }
            catch (SqlException greska)
                when (greska.Number == 2601 || greska.Number == 2627)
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