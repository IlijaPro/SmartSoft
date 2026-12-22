using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SmartSoft.PristupPodacima
{
    public class PodaciPartnera
    {
        public DataTable UcitajPartnere(
            string pretraga = "", string vrsta = "")
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Sifra, Naziv, PIB, MaticniBroj, " +
                "Vrsta, Adresa, Mesto, Telefon, Email " +
                "FROM dbo.Partner " +
                "WHERE (Sifra LIKE @pretraga " +
                "OR Naziv LIKE @pretraga " +
                "OR PIB LIKE @pretraga " +
                "OR MaticniBroj LIKE @pretraga " +
                "OR Mesto LIKE @pretraga) " +
                "AND (@vrsta = N'' OR Vrsta = @vrsta " +
                "OR (Vrsta = N'Kupac i dobavljač' " +
                "AND @vrsta IN (N'Kupac', N'Dobavljač'))) " +
                "ORDER BY Sifra",
                konekcija);

            komanda.Parameters.Add(
                "@pretraga", SqlDbType.NVarChar, -1).Value =
                "%" + pretraga + "%";

            komanda.Parameters.Add(
                "@vrsta", SqlDbType.NVarChar, 30).Value = vrsta;

            using var adapter = new SqlDataAdapter(komanda);

            DataTable partneri = new DataTable();
            adapter.Fill(partneri);

            return partneri;
        }

        public bool PostojiSifra(string sifra, int izuzetakId = 0)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Partner " +
                "WHERE Sifra = @sifra AND Id <> @id",
                konekcija);

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = izuzetakId;

            int brojPartnera = (int)komanda.ExecuteScalar();

            return brojPartnera > 0;
        }

        public bool PostojiPIB(string pib, int izuzetakId = 0)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Partner " +
                "WHERE PIB = @pib AND Id <> @id",
                konekcija);

            komanda.Parameters.Add(
                "@pib", SqlDbType.VarChar, 9).Value = pib;

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = izuzetakId;

            int brojPartnera = (int)komanda.ExecuteScalar();

            return brojPartnera > 0;
        }

        public bool PostojiMaticniBroj(
            string maticniBroj, int izuzetakId = 0)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Partner " +
                "WHERE MaticniBroj = @maticniBroj AND Id <> @id",
                konekcija);

            komanda.Parameters.Add(
                "@maticniBroj", SqlDbType.VarChar, 8).Value =
                maticniBroj;

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = izuzetakId;

            int brojPartnera = (int)komanda.ExecuteScalar();

            return brojPartnera > 0;
        }

        public bool PartnerJeKoriscen(int id)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.StavkaNaloga " +
                "WHERE PartnerId = @id",
                konekcija);

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            int brojStavki = (int)komanda.ExecuteScalar();

            return brojStavki > 0;
        }

        public bool DodajPartnera(
            string sifra,
            string naziv,
            string pib,
            string maticniBroj,
            string vrsta,
            string adresa,
            string mesto,
            string telefon,
            string email)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "INSERT INTO dbo.Partner " +
                "(Sifra, Naziv, PIB, MaticniBroj, Vrsta, " +
                "Adresa, Mesto, Telefon, Email) " +
                "VALUES (@sifra, @naziv, @pib, @maticniBroj, " +
                "@vrsta, @adresa, @mesto, @telefon, @email)",
                konekcija);

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@naziv", SqlDbType.NVarChar, 200).Value = naziv;

            komanda.Parameters.Add(
                "@pib", SqlDbType.VarChar, 9).Value = pib;

            komanda.Parameters.Add(
                "@maticniBroj", SqlDbType.VarChar, 8).Value =
                maticniBroj;

            komanda.Parameters.Add(
                "@vrsta", SqlDbType.NVarChar, 30).Value = vrsta;

            komanda.Parameters.Add(
                "@adresa", SqlDbType.NVarChar, 200).Value = adresa;

            komanda.Parameters.Add(
                "@mesto", SqlDbType.NVarChar, 100).Value = mesto;

            komanda.Parameters.Add(
                "@telefon", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(telefon)
                    ? (object)DBNull.Value
                    : telefon.Trim();

            komanda.Parameters.Add(
                "@email", SqlDbType.NVarChar, 254).Value =
                string.IsNullOrWhiteSpace(email)
                    ? (object)DBNull.Value
                    : email.Trim();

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

        public bool IzmeniPartnera(
            int id,
            string sifra,
            string naziv,
            string pib,
            string maticniBroj,
            string vrsta,
            string adresa,
            string mesto,
            string telefon,
            string email)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "UPDATE dbo.Partner SET " +
                "Sifra = @sifra, Naziv = @naziv, PIB = @pib, " +
                "MaticniBroj = @maticniBroj, Vrsta = @vrsta, " +
                "Adresa = @adresa, Mesto = @mesto, " +
                "Telefon = @telefon, Email = @email " +
                "WHERE Id = @id",
                konekcija);

            komanda.Parameters.Add(
                "@id", SqlDbType.Int).Value = id;

            komanda.Parameters.Add(
                "@sifra", SqlDbType.NVarChar, 20).Value = sifra;

            komanda.Parameters.Add(
                "@naziv", SqlDbType.NVarChar, 200).Value = naziv;

            komanda.Parameters.Add(
                "@pib", SqlDbType.VarChar, 9).Value = pib;

            komanda.Parameters.Add(
                "@maticniBroj", SqlDbType.VarChar, 8).Value =
                maticniBroj;

            komanda.Parameters.Add(
                "@vrsta", SqlDbType.NVarChar, 30).Value = vrsta;

            komanda.Parameters.Add(
                "@adresa", SqlDbType.NVarChar, 200).Value = adresa;

            komanda.Parameters.Add(
                "@mesto", SqlDbType.NVarChar, 100).Value = mesto;

            komanda.Parameters.Add(
                "@telefon", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(telefon)
                    ? (object)DBNull.Value
                    : telefon.Trim();

            komanda.Parameters.Add(
                "@email", SqlDbType.NVarChar, 254).Value =
                string.IsNullOrWhiteSpace(email)
                    ? (object)DBNull.Value
                    : email.Trim();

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

        public bool ObrisiPartnera(int id)
        {
            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "DELETE FROM dbo.Partner WHERE Id = @id",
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