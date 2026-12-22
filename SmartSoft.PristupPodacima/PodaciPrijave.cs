using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SmartSoft.PristupPodacima
{
    public class PodaciPrijave
    {
        public string PunoIme { get; private set; } = "";
        public string Uloga { get; private set; } = "";
        public bool ProveriPodatke(string ime, string lozinka)
        {
            PunoIme = "";
            Uloga = "";

            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
     "SELECT Ime, Prezime, Uloga, LozinkaHash " +
     "FROM dbo.Korisnik " +
     "WHERE KorisnickoIme = @ime AND Aktivan = 1",
     konekcija);

            komanda.Parameters.Add(
                "@ime", SqlDbType.NVarChar, 100).Value = ime;

            using var citac = komanda.ExecuteReader();

            string imeKorisnika = "";
            string prezimeKorisnika = "";
            string ulogaKorisnika = "";
            string zapisLozinke = "";
            string punoIme = "";

            if (citac.Read())
            {
                 imeKorisnika = (string)citac["Ime"];
                 prezimeKorisnika = (string)citac["Prezime"];
                 ulogaKorisnika = (string)citac["Uloga"];
                 zapisLozinke = (string)citac["LozinkaHash"];

                 punoIme = imeKorisnika + " " + prezimeKorisnika;
            }
            if (lozinka== zapisLozinke)
            {
                PunoIme = punoIme;
                Uloga = ulogaKorisnika;
                return true;

            }
            else 
            {
                return false;
            }



        }
    }
}
