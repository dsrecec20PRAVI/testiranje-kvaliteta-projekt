# Inicijalne upute za prijavu 1. projekta iz kolegija Testiranje i kvaliteta programskih proizvoda

Poštovane kolegice i kolege, 

čestitamo vam jer ste uspješno prijavili svoj projektni tim na kolegiju Testiranje i kvaliteta programskih proizvoda, te je za vas automatski kreiran repozitorij koji ćete koristiti za verzioniranje vašega koda, testova, ali i za pisanje dokumentacije.

Ovaj dokument (README.md) predstavlja **osobnu iskaznicu vašeg projekta**. Vaš prvi zadatak je **prijaviti vlastiti projektni prijedlog** na način da ćete prijavu vašeg projekta, sukladno uputama danim u ovom tekstu, napisati upravo u ovaj dokument, umjesto ovoga teksta.

Za upute o sintaksi koju možete koristiti u ovom dokumentu i kod pisanje vaše projektne dokumentacije pogledajte [ovaj link](https://guides.github.com/features/mastering-markdown/).
Sav programski kod i testove je potrebno verzionirati u glavnoj **master** grani i **obvezno** smjestiti u mapu Software. Sve artefakte (npr. slike) koje ćete koristiti u vašoj dokumentaciju obvezno verzionirati u posebnoj grani koja je već kreirana i koja se naziva **master-docs** i smjestiti u mapu Documentation.

Povratnu informaciju na samu prijavu tima i projekta, kao i na završnu predaju ćete od nastavnika dobiti kroz sekciju Discussions (također dostupnu na GitHubu vašeg projekta). A sada, vrijeme je da prijavite vaš projekt. Za prijavu vašeg projektnog prijedloga molimo vas koristite **predložak** koji je naveden u nastavku, a započnite tako da kliknete na *olovku* u desnom gornjem kutu ovoga dokumenta :) 

# Testiranje aplikacije Macros Manager

## Model rada na projektu
(1) Nastavak rada na projektu iz kolegija "Razvoj Programskih Proizvoda"

## Opis projekta
(Ovdje ukratko opišite projekt na kojem radite, uključujući temu i domenu projekta, kolegij na kojem ste inicijalno započeli projekt, te inicijalne tehnologije koje ste koristili za prethodnu izradu projekta.)

Macros Manager je aplikacija osmišljena za promicanje zdravog načina života i stvaranje zdravih navika. Nedostatak ili neuravnotežen unos makronutrijenata može dovesti do smanjenja energije, neželjenog debljanja ili problema s mišićnom masom. Aplikacija Macros Manager korisnicima omogućuje praćenje unosa makronutrijenata, vode i kalorija. Potrebne dnevne količine će se svakom korisniku preporučiti na temelju njihove biometrije, navika i ciljeva ili će ih sami zadati prema svojim potrebama. Prilikom unosa podataka o pojedinom obroku korisnik će imati mogućnost izabrati hranu iz baze podataka na temelju koje će se zapisati podaci o makronutrijentima. Korisnici će moći nadopunjavati bazu hrane sa vlastitim namirnicama i podacima o makronutrijetnima te hrane. Kako bi korisnici mogli vidjeti svoj dosadašnji napredak bit će im ponuđena statistička analiza prikupljenih podataka. 

Kolegij na kojemu smo započeli ovaj projekt je Razvoj Programskih Proizvoda.

## Projektni tim

Ime i prezime | E-mail adresa (FOI) | JMBAG | Github korisničko ime
------------  | ------------------- | ----- | ---------------------
Duje Blažević | dblazevic21@foi.hr | 0016156386 | dblazevic21
Marko Crnolatec | mcrnolate21@foi.hr | 0036526258 | mcrnolatec
Vedran Draganić | vdraganic21@foi.hr | 0016155807 | vdraganic21
Domagoj Srečec | dsrecec20@foi.hr | 0016147343 | dsrecec20PRAVI

## Specifikacija projekta
Oznaka | Naziv | Kratki opis | Odgovorni član tima
------ | ----- | ----------- | -------------------
F01 | Registracija | Za korištenje aplikacije potrebno je imati korisnički račun. Korisnik se može registrirati u aplikaciju tako da unese svoje ime, e-mail i lozinku. | Marko Crnolatec
F02 | Prijava | Korisnik se u aplikaciju prijavljuje sa svojim korisničkim podacima. | Marko Crnolatec
F03 | Zabilježavanje unosa makronutrijenata, vode i kalorija | Korisnik može zabilježiti svoj unos makronutrijenata, vode i kalorija u aplikaciju. | Marko Crnolatec
F04 | Praćenje statistika unosa | Kako bi korisnik pratio svoje ciljeve prikazivat će mu se statistički podaci i grafikoni. Pomoću njih i dodatne analize moći će vidjeti koliko se dobro pridržava svojih ciljeva. | Vedran Draganić
F05 | Postavljanje ciljeva korisnika | Korisnik može postaviti novi cilj. Ciljevi se dijele u dvije vrste: biometrijski cilj (težina, visina, obujam bicepsa, broj ponavljanja neke vježbe, itd.) te cilj unosa (markonutrijenata, vode, kalorija, vitamina, minerala, itd.). Biometrijski cilj se sastoji od početnog i završnog datuma, završne vrijednosti, vrste biometrije te vrste cilja(vrijednos se želi smanjiti, održati ili povisiti). Cilj unosa se također sastoji od početnog i završnog datuma, tipa hranidbene tvari koja se prati te vrsta cilja. Cilj je aktivan sve do završnog datuma. | Vedran Draganić
F06 | Periodički podsjetnici | Kako korisnik ne bi zaboravio napraviti unos u aplikaciju, periodički će ga se podsjećati preko notifikacija | Duje Blažević
F07 | Unos nove hrane u bazu | Korisnicima će biti omogućeno samostalno unositi nove podatke o hrani. Korisnici s administratorskom ulogom imat će ovlasti provjeriti te unose i označiti ih kao "verified", osiguravajući time da ostali korisnici imaju pouzdane informacije o nutrijentima unutar novo unesene hrane. Svi podaci bit će sigurno pohranjeni u vanjsku bazu podataka. | Domagoj Srečec
F08 | Upravljanje unosima | Korisnik može pregledati sve svoje dosadašnje unose, promjeniti ih ili izbrisati | Domagoj Srečec
F09 | Korisnička podrška | U aplikaciji će se nuditi pomoć i asistencija korisniku u radu s aplikacijom. | Duje Blažević
F10 | Integracija s bazom podataka hrane | Korisnici će moći pretražiti i unjeti hranu u dnevni zapis putem baze podataka koja sadrži informacije o kalorijama i makronutrijentima za razne namirnice i proizvode. Ovo će olakšati unos i praćenje konzumirane hrane.| Domagoj Srečec
F11 | Dodavanje hrane u favorite | Korisnik ima mogućnost da doda određenu hranu u svoje favorite. Tako može lakše i brže unjeti onu hranu i namirnice koje najčešće jede. | Duje Blažević
F12 | Dodavanje hrane u bazu podataka | Korisnik može dodati neku hranu ili namirnicu u bazu podataka kako bi ju nadopunio. Zapisi će se moći prijaviti kao nevjerodostojni te će ih potom sustav ili admin ukloniti. Provjerene zapise će admini označiti kao vjerodostojne tj. "validirane" | Duje Blažević
F13 | Praćenje napretka i postignuća | Aplikacija će korisnika nagrađivati raznim postignućima i "trofejima" kako bi korisnik dobio dodatnu motivaciju da ostane dosljedan svojim ciljevima. | Vedran Draganić
F14 | Dijeljenje rezultata | Korisnici će moći podijeliti svoj napredak i postignuća putem društvenih mreža | Marko Crnolatec
F15 | Generiranje dokumenta | Korisnik može generirati dokument koji sadrži zapise o dosadašnjoj prehrani korisnika. Ovo će biti korisno ukoliko svoje podatke želi podijeliti s nutricionistom ili liječnikom. | Vedran Draganić
F16 | Administriranje baze podataka hrane | Korisnici s ulogom admina će moći upravljati zapisima u bazi podataka hrane. Moderirat će zapise koje su unjeli korisnici. | Domagoj Srečec
...

## Tehnologije i oprema
Ovdje opišite tehnologije i alate koje koje ćete koristit u realizaciji projekta na kolegiju Testiranje i kvaliteta programskih proizvoda. Naravno, ovu sekciju možete naknadno i ažurirati. 
