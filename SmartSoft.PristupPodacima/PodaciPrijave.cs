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
        public int KorisnikId { get; private set; }
        public string PunoIme { get; private set; } = "";
        public string Uloga { get; private set; } = "";

        public bool ProveriPodatke(string ime, string lozinka)// ova metoda kupi vrednosti ovih parametara sa forme
        {
            KorisnikId = 0; // resetovanje vrednosti podataka o korisniku i to u objektima a ne na poljima za unos
            PunoIme = "";
            Uloga = "";

            using var konekcija = KonekcijaBaze.KreirajKonekciju();
            konekcija.Open();

            using var komanda = new SqlCommand(
                "SELECT Id, Ime, Prezime, Uloga, LozinkaHash " +
                "FROM dbo.Korisnik " +
                "WHERE KorisnickoIme = @ime AND Aktivan = 1",
                konekcija);

            komanda.Parameters.Add(
                "@ime", SqlDbType.NVarChar, 100).Value = ime;// ovo 100 znaci maksimalan broj karaktera koji se ocekuje za korisnicko ime a ova promenljiva ime ima vrednnost korisnickog imena koje je uneseno preko forme za prijavu  
                                                              

            using var citac = komanda.ExecuteReader();

            int pronadjeniKorisnikId = 0;
            string imeKorisnika = "";
            string prezimeKorisnika = "";
            string ulogaKorisnika = "";
            string zapisLozinke = "";
            string punoIme = "";

            if (citac.Read())// ako radi citanje iz baze 
            {
                pronadjeniKorisnikId = (int)citac["Id"];// promenljive koje sadrze zapise podataka sa baze
                imeKorisnika = (string)citac["Ime"];
                prezimeKorisnika = (string)citac["Prezime"];
                ulogaKorisnika = (string)citac["Uloga"];
                zapisLozinke = (string)citac["LozinkaHash"];

                punoIme = imeKorisnika + " " + prezimeKorisnika;// kreiranje punog imena : ime + prezime
            }

            if (lozinka == zapisLozinke)// ako se lozinka sa forme podudara sa zapisom lozinke iz baze  tada se dodeljuju vrednosti poljima klase Poslovna prijava
            {
                KorisnikId = pronadjeniKorisnikId;// ova polja su na vrhu definisana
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