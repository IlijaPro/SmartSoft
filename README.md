# SmartSoft

Desktop aplikacija za finansijsko knjigovodstvo, razvijena kao
seminarski projekat iz predmeta Razvoj softvera otvorenog koda.

## Realizovane oblasti

- Prijava i odjava korisnika, uz prikaz imena i uloge.
- Kontni plan: pregled, pretraga, dodavanje, izmena i brisanje konta.
- Poslovni partneri: pregled, pretraga, filtriranje, dodavanje,
  izmena i brisanje.
- Početno stanje: izbor poslovne godine, unos i uklanjanje stavki,
  provera ravnoteže, čuvanje i pregled sačuvanog početnog stanja.

Ostali pripremljeni ekrani predstavljaju planirano proširenje aplikacije.

## Tehnologije i alati

- C# i .NET 8
- Windows Forms
- Microsoft SQL Server 2022 Express
- SQL Server Management Studio
- Visual Studio 2022
- Microsoft.Data.SqlClient 7.1.2
- Git i GitHub

## Arhitektura

Aplikacija je organizovana u tri sloja:

- SmartSoft — korisnički interfejs, forme i korisničke kontrole.
- SmartSoft.PoslovnaLogika — pravila i provere podataka.
- SmartSoft.PristupPodacima — povezivanje sa bazom i SQL naredbe.

Korisnički interfejs poziva poslovnu logiku, koja koristi
sloj pristupa podacima.

## Priprema baze podataka

1. Pokrenuti SQL Server Management Studio.
2. Povezati se sa SQL Server Express instancom.
3. Otvoriti skriptu iz foldera „skripta baze“.
4. Proveriti putanje za datoteke baze u delu CREATE DATABASE
   i po potrebi ih prilagoditi lokalnom SQL Serveru.
5. Izvršiti skriptu za kreiranje baze SmartSoftBaza,
   tabela, veza, ograničenja i demonstracionih podataka.

Skripta je namenjena pripremi baze na novom okruženju.
Ne izvršavati je naslepo preko postojeće baze sa važnim podacima.

## Pokretanje aplikacije

1. Otvoriti SmartSoft.sln u Visual Studiju 2022.
2. Proveriti da je instalirana podrška za razvoj desktop
   aplikacija u .NET-u i .NET 8 SDK.
3. Sačekati obnavljanje NuGet paketa.
4. U fajlu KonekcijaBaze.cs proveriti naziv servera i baze.
5. Postaviti SmartSoft kao početni projekat.
6. Izvršiti Build Solution i pokrenuti aplikaciju.

Podrazumevana konfiguracija koristi server .\SQLEXPRESS,
bazu SmartSoftBaza i Windows autentifikaciju.

Za prijavu koristiti korisnički nalog iz pripremljene baze.

## Pravila početnog stanja

- Potrebno je uneti najmanje dve stavke.
- U svakoj stavci pozitivan iznos unosi se samo na jednu stranu:
  Duguje ili Potražuje.
- Ukupno Duguje mora biti jednako ukupnom Potražuje.
- Konto mora biti aktivan.
- Prvi poslovni period mora biti otvoren.
- Za istu poslovnu godinu nije dozvoljen ponovni unos početnog stanja.
- Nakon uspešnog čuvanja početno stanje je dostupno za pregled.

## Licence

Izvorni kod projekta objavljen je pod MIT licencom.
Tekst licence nalazi se u fajlu LICENSE.txt.

Podaci o bibliotekama i grafičkim resursima nalaze se
u fajlu THIRD-PARTY-NOTICES.md.

Tuđi grafički resursi zadržavaju sopstvene uslove korišćenja
i nisu automatski obuhvaćeni MIT licencom projekta.

## Autor

Ilija Ljubojević