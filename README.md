# iths-cleancode-assignment1

Labb 1 i kursen *Clean code och testbar kod* (ITHS, NEU25G). Uppgiften står i [`UPPGIFT.md`](UPPGIFT.md). Kontrollistan finns i [`GATES.md`](GATES.md).

Appen är en liten CRM i Blazor (.NET 10). All data är påhittad.

## Förkunskaper

- .NET 10 SDK (`dotnet --version` ska visa 10.x)
- Git och ett GitHub-konto
- Visual Studio, Rider eller VS Code (välj själv)

## Steg för steg

### 1. Forka och döp om
1. Gå till repot på GitHub och klicka **Fork**.
2. Döp om din fork till `<gruppnamn>-iths-cleancode-assignment1` (Settings, Repository name). Skriv gruppnamnet med gemener och bindestreck, utan å/ä/ö.
3. Bara en i paret forkar. Den andra bjuds in som collaborator (Settings, Collaborators).

### 2. Bjud in läraren
Bjud in **`marcusjobb`** som collaborator.

### 3. Klona och ställ in git
```bash
git clone https://github.com/<ditt-konto>/<gruppnamn>-iths-cleancode-assignment1.git
cd <gruppnamn>-iths-cleancode-assignment1
git config user.name "Ditt Namn"
git config user.email "<id>+<användarnamn>@users.noreply.github.com"
```
Använd GitHubs noreply-adress (Settings, Emails). Skriv aldrig e-postadresser i filer i repot.

### 4. Bygg, kör och testa
```bash
dotnet build
dotnet test
dotnet run --project src/CrmApp --urls http://localhost:5123
```
Öppna `http://localhost:5123`. Några tester är röda från början, och det är meningen.

### 5. Gör uppgiften
Följ [`UPPGIFT.md`](UPPGIFT.md). Committa ofta och pusha till `main`. Ingen force-push och ingen squash.

### 6. Kontrollera
Gå igenom [`GATES.md`](GATES.md) i en **ny klon** av ert repo. Funkar det där funkar det för oss.

### 7. Lämna in (varje person)
1. Skriv din reflektion i en kopia av `REFLEKTION.md` och spara som **`<förnamn>-reflektion.md`** (gemener, utan å/ä/ö). Lägg den **inte** i repot.
2. Zippa repot utan `bin/` och `obj/`:
   ```bash
   git archive --format=zip --output ../<förnamn>-<repo-namn>.zip HEAD
   ```
   Zippen ska heta `<förnamn>-<repo-namn>.zip`, till exempel `anna-team7-iths-cleancode-assignment1.zip`.
3. Lämna in **zippen och reflektionen** i itslearning, och skriv repolänken i inlämningen. Båda i paret lämnar in var sin zip och reflektion.

Deadline: **söndag 20 december 23:59.**

## AI-deklaration

Ni får använda AI-stöd om ni deklarerar det i reflektionen. Att köra någon form av kodkontroll med AI räknas också som AI-stöd.
