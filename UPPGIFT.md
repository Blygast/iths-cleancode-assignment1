# Labb 1: Solidizera CRM:en

**Ut:** torsdag 10 december · **Deadline:** söndag 20 december 23:59 · **Hur:** i par · **Betyg:** G / VG, individuellt

## Berättelsen

Ni har fått ärva en liten CRM-sida i Blazor från en konsult som sagt upp sig. Den *fungerar*, mer eller mindre, och kunden vill ha mer funktionalitet. Problemet är att ingen vågar röra koden. Ert uppdrag är att göra den testbar, utbyggbar och begriplig, utan att förstöra det som redan fungerar.

Koden är medvetet dålig. Den innehåller också buggar. Alla data är påhittade.

## Det här ska ni göra

Gör stegen i ordning och committa efter varje steg (se "Commits" nedan).

### 1. Lär känna appen
Forka, klona, bygg och kör (se `README.md`). Klicka runt. Skriv ner tre saker som ni tycker är konstiga innan ni öppnar koden.

### 2. Säkerhetsnät
Det finns redan några tester. **Lita inte blint på dem.** Läs dem, kör dem och bedöm dem. Skriv sedan **karakteriseringstester** som låser appens nuvarande beteende på de delar ni tänker ändra. Ändra inte produktionskoden i det här steget.

Vilka tester är bra, vilka är fel och vilka saknas? Det ska stå i reflektionen.

### 3. Refaktorera med TDD
Förbättra designen mot **SRP, OCP, LSP, ISP och DIP/DI** (med dependency injection i Blazor). Arbeta i små steg med red-green-refactor, en commit per steg. Ni väljer själva ordningen. Appen ska fungera likadant efteråt, utom där ni medvetet rättar fel (steg 5).

### 4. Utöka utan att ändra befintlig kod
Lägg till en ny kundtyp eller en ny prisregel, testdrivet. Beviset på att refaktoreringen fungerade är att ni **inte** behöver ändra den gamla koden för att lägga till den nya.

### 5. Buggar
Appen har fler buggar än ni hittar vid första anblick. Hitta dem med hjälp av testerna, skriv ett rött test per bugg och rätta dem. Dokumentera varje bugg i reflektionen: vad den var, hur ni hittade den och varför den var svår att se i den gamla koden.

### 6. Ett designmönster
Inför **ett** designmönster som passar problemet (till exempel Factory eller Repository). Motivera valet i reflektionen. Ni ska inte använda ett mönster för mönstrets skull: att *inte* ha ett är också ett svar, om ni kan förklara varför. Designmönster går vi igenom torsdag 17 december, men ni får gärna läsa i förväg.

### 7. Anti-patterns
Peka ut minst **tre** anti-patterns eller code smells i startkoden och förklara hur ni löste dem.

### 8. Reflektion och inlämning
Varje person skriver en egen reflektion (mall i `REFLEKTION.md`) och lämnar in enligt `README.md`.

## Commits

- Använd ert eget namn i `git config user.name` så att era bidrag syns.
- Skriv commit-meddelanden som säger *vad* och *varför*.
- Ingen force-push och ingen squash på `main`.
- Gärna prefix: `test:` (rött), `feat:` eller `fix:` (grönt), `refactor:`.

## Bedömning

Betyget är **individuellt**, även om ni jobbar i par. Underlaget är koden, testerna, commit-historiken och er egen reflektion. Gitdata är underlag, inte betyg.

| Nivå | Krav |
|---|---|
| **G** | Steg 2–7 är genomförda. Appen bygger och testerna går igenom. Ni kan med egna ord förklara vad ni gjort och varför. |
| **VG** | Allt för G, och dessutom visar din reflektion att du **självständigt och med säkerhet** kan skapa underhållsvänlig, lättläst, skalbar och återanvändbar kod (VG1): du motiverar avvägningar, ser kostnaden i varje steg och vet när det hade blivit överdesign. |

### Kursmål som uppgiften prövar

| Steg | Kursmål |
|---|---|
| 2 Säkerhetsnät | 6, 12, 4 |
| 3 Refaktorera | 5, 11, 16, 18, 19, 21 |
| 4 Utöka | 7, 19 |
| 5 Buggar | 12, 14 |
| 6 Designmönster | 1, 13 |
| 7 Anti-patterns | 8, 14 |
| Reflektion | VG1, och 2, 3 delvis genom motiveringarna |

## Fräsch upp minnet

Ni har gått hela utbildningen och kan det här, men det kan vara bra att repetera. Marcus har animationer och guider från sin andra kurs som passar rakt av. De är märkta CLO26, men innehållet är detsamma:

- **Hela kursmaterialet:** https://marcusjobb.github.io/YRGO-CLO26-Portal/
- **SOLID** (SRP, OCP, LSP, ISP, DIP i fem animationer): https://marcusjobb.github.io/YRGO-CLO26-Portal/solid-guide.html
- **TDD:** https://marcusjobb.github.io/YRGO-CLO26-Portal/tdd-guide.html
- **Ren kod** (refaktorering, magiska tal, kodgranskning): https://marcusjobb.github.io/YRGO-CLO26-Portal/ren-kod-guide.html
- **Designmönster** (Factory, Repository med flera): https://marcusjobb.github.io/YRGO-CLO26-Portal/designmonster-guide.html

## Om data och databas

Appen har **ingen databas**. Kunder och anteckningar ligger i en lista i minnet (`Store.cs`), och datan nollställs varje gång appen startas om. Det är med flit: ni ska slippa installera och konfigurera något, och kunna köra `dotnet run` direkt.

Men tänk på listan **som om den vore en databas**. I en riktig applikation ligger data någon annanstans (SQL Server, PostgreSQL, SQLite, en tjänst i molnet), och den platsen byts ut: i test använder man en falsk, i produktion en riktig, och ibland byter man teknik helt.

Ställ er därför de här frågorna när ni refaktorerar:

- Hur mycket av koden **vet** att datan ligger i just en statisk lista? Vad händer med resten om listan ersätts med en databas imorgon?
- Kan ni testa logiken **utan** att röra den riktiga datan? Vad händer med era tester om de delar samma lista?
- Var går gränsen mellan det som *bestämmer vad som ska hända* (logiken) och det som *lagrar och hämtar* (datan)?

Svaren hänger ihop med SRP, DIP och DI, och det är en av de saker ni ska resonera om i reflektionen. Ni ska **inte** lägga till en riktig databas i den här uppgiften. Det kommer i nästa laboration, och då visar det sig hur väl ni förberedde koden.

## AI

Ni får använda AI-stöd om ni deklarerar det i reflektionen (vad ni använde det till). Att be en AI göra hela uppgiften är inte att visa vad *ni* kan. Reflektionen ska vara skriven av dig.
