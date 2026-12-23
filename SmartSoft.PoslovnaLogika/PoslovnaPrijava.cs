using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartSoft.PristupPodacima;

namespace SmartSoft.PoslovnaLogika
{
    public class PoslovnaPrijava
    {
        public int KorisnikId { get; private set; }
        public string PunoIme { get; private set; } = "";
        public string Uloga { get; private set; } = "";

        public bool ProveriPrijavu(string ime, string lozinka)
        {
            KorisnikId = 0;
            PunoIme = "";
            Uloga = "";

            if (string.IsNullOrWhiteSpace(ime) ||
                string.IsNullOrEmpty(lozinka))
            {
                return false;
            }

            PodaciPrijave podaci = new PodaciPrijave();// kreiramo objekat na osnovu kojeg pristupamo nizem sloju "PodaciPrijave"


            if (podaci.ProveriPodatke(ime.Trim(), lozinka))// ovo trim znaci uklanja sve praznine sa pocetka i kraja teksta
            {
                KorisnikId = podaci.KorisnikId;
                PunoIme = podaci.PunoIme;
                Uloga = podaci.Uloga;

                return true;
            }
            else
            {
                return false;
            }
        }
    }
}