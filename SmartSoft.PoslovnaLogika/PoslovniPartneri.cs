using SmartSoft.PristupPodacima;
using System;
using System.Data;
using System.Net.Mail;

namespace SmartSoft.PoslovnaLogika
{
    public class PoslovniPartneri
    {
        public string Poruka { get; private set; } = "";

        public DataTable UcitajPartnere(
            string pretraga = "", string vrsta = "Svi partneri")
        {
            string vrstaZaBazu = "";

            if (vrsta == "Kupci")
            {
                vrstaZaBazu = "Kupac";
            }
            else if (vrsta == "Dobavljači")
            {
                vrstaZaBazu = "Dobavljač";
            }
            else if (vrsta == "Kupci i dobavljači")
            {
                vrstaZaBazu = "Kupac i dobavljač";
            }

            PodaciPartnera podaci = new PodaciPartnera();

            return podaci.UcitajPartnere(
                pretraga.Trim(), vrstaZaBazu);
        }

        private bool SamoCifre(string tekst)
        {
            foreach (char znak in tekst)
            {
                if (znak < '0' || znak > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private bool ProveriPodatke(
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
            if (string.IsNullOrWhiteSpace(sifra) ||
                string.IsNullOrWhiteSpace(naziv) ||
                string.IsNullOrWhiteSpace(pib) ||
                string.IsNullOrWhiteSpace(maticniBroj) ||
                string.IsNullOrWhiteSpace(vrsta) ||
                string.IsNullOrWhiteSpace(adresa) ||
                string.IsNullOrWhiteSpace(mesto))
            {
                Poruka =
                    "Popunite šifru, naziv, PIB, matični broj, " +
                    "vrstu, adresu i mesto.";

                return false;
            }

            if (sifra.Length > 20)
            {
                Poruka = "Šifra može imati najviše 20 znakova.";
                return false;
            }

            if (naziv.Length > 200)
            {
                Poruka = "Naziv može imati najviše 200 znakova.";
                return false;
            }

            if (pib.Length != 9 || !SamoCifre(pib))
            {
                Poruka = "PIB mora sadržati tačno 9 cifara.";
                return false;
            }

            if (maticniBroj.Length != 8 || !SamoCifre(maticniBroj))
            {
                Poruka = "Matični broj mora sadržati tačno 8 cifara.";
                return false;
            }

            if (vrsta != "Kupac" &&
                vrsta != "Dobavljač" &&
                vrsta != "Kupac i dobavljač")
            {
                Poruka = "Izaberite ponuđenu vrstu partnera.";
                return false;
            }

            if (adresa.Length > 200)
            {
                Poruka = "Adresa može imati najviše 200 znakova.";
                return false;
            }

            if (mesto.Length > 100)
            {
                Poruka = "Mesto može imati najviše 100 znakova.";
                return false;
            }

            if (telefon.Length > 30)
            {
                Poruka = "Telefon može imati najviše 30 znakova.";
                return false;
            }

            if (email.Length > 254)
            {
                Poruka = "Email može imati najviše 254 znaka.";
                return false;
            }

            if (email != "")
            {
                try
                {
                    MailAddress emailAdresa = new MailAddress(email);

                    if (emailAdresa.Address != email)
                    {
                        Poruka = "Unesite ispravnu email adresu.";
                        return false;
                    }
                }
                catch (FormatException)
                {
                    Poruka = "Unesite ispravnu email adresu.";
                    return false;
                }
            }

            return true;
        }

        private bool ProveriJedinstvenost(
            PodaciPartnera podaci,
            string sifra,
            string pib,
            string maticniBroj,
            int izuzetakId = 0)
        {
            if (podaci.PostojiSifra(sifra, izuzetakId))
            {
                Poruka = "Partner sa tom šifrom već postoji.";
                return false;
            }

            if (podaci.PostojiPIB(pib, izuzetakId))
            {
                Poruka = "Partner sa tim PIB-om već postoji.";
                return false;
            }

            if (podaci.PostojiMaticniBroj(maticniBroj, izuzetakId))
            {
                Poruka = "Partner sa tim matičnim brojem već postoji.";
                return false;
            }

            return true;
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
            Poruka = "";

            sifra = sifra.Trim();
            naziv = naziv.Trim();
            pib = pib.Trim();
            maticniBroj = maticniBroj.Trim();
            vrsta = vrsta.Trim();
            adresa = adresa.Trim();
            mesto = mesto.Trim();
            telefon = telefon.Trim();
            email = email.Trim();

            if (!ProveriPodatke(
                sifra, naziv, pib, maticniBroj, vrsta,
                adresa, mesto, telefon, email))
            {
                return false;
            }

            PodaciPartnera podaci = new PodaciPartnera();

            if (!ProveriJedinstvenost(
                podaci, sifra, pib, maticniBroj))
            {
                return false;
            }

            if (podaci.DodajPartnera(
                sifra, naziv, pib, maticniBroj, vrsta,
                adresa, mesto, telefon, email))
            {
                Poruka = "Partner je uspešno dodat.";
                return true;
            }
            else
            {
                Poruka =
                    "Partner nije dodat. Proverite da li već postoje " +
                    "ista šifra, PIB ili matični broj.";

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
            Poruka = "";

            if (id <= 0)
            {
                Poruka = "Izaberite partnera za izmenu.";
                return false;
            }

            sifra = sifra.Trim();
            naziv = naziv.Trim();
            pib = pib.Trim();
            maticniBroj = maticniBroj.Trim();
            vrsta = vrsta.Trim();
            adresa = adresa.Trim();
            mesto = mesto.Trim();
            telefon = telefon.Trim();
            email = email.Trim();

            if (!ProveriPodatke(
                sifra, naziv, pib, maticniBroj, vrsta,
                adresa, mesto, telefon, email))
            {
                return false;
            }

            PodaciPartnera podaci = new PodaciPartnera();

            if (!ProveriJedinstvenost(
                podaci, sifra, pib, maticniBroj, id))
            {
                return false;
            }

            if (podaci.IzmeniPartnera(
                id, sifra, naziv, pib, maticniBroj, vrsta,
                adresa, mesto, telefon, email))
            {
                Poruka = "Partner je uspešno izmenjen.";
                return true;
            }
            else
            {
                Poruka =
                    "Partner nije izmenjen. Možda više ne postoji " +
                    "ili su šifra, PIB ili matični broj zauzeti.";

                return false;
            }
        }

        public bool ObrisiPartnera(int id)
        {
            Poruka = "";

            if (id <= 0)
            {
                Poruka = "Izaberite partnera za brisanje.";
                return false;
            }

            PodaciPartnera podaci = new PodaciPartnera();

            if (podaci.PartnerJeKoriscen(id))
            {
                Poruka =
                    "Partner je povezan sa stavkama naloga " +
                    "i ne može se obrisati.";

                return false;
            }

            if (podaci.ObrisiPartnera(id))
            {
                Poruka = "Partner je uspešno obrisan.";
                return true;
            }
            else
            {
                Poruka =
                    "Partner nije obrisan. Možda više ne postoji " +
                    "ili je povezan sa drugim podacima.";

                return false;
            }
        }
    }
}