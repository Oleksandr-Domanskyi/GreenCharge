# GreenCharge

Zadanie rekrutacyjne do Codibly IT Academy 2026 (Codibly S.A., Kraków).

Aplikacja dla kierowców samochodów elektrycznych w Wielkiej Brytanii: miks energetyczny na trzy dni, najlepszy moment na ładowanie i rezerwacja ładowarki.

- Aplikacja: https://greencharge-web.onrender.com
- API (Swagger): https://greencharge-api.onrender.com/swagger

> API działa na darmowym planie Render i usypia po 15 minutach bez ruchu. Pierwsze zapytanie po przerwie może trwać do minuty.

Technologie: .NET 11 (Minimal API, EF Core, MediatR, FluentValidation), React 19 + TypeScript + Vite + Bootstrap 5, PostgreSQL w Neon, hosting na Render.

## Uruchomienie lokalne

Potrzebujesz .NET 11 SDK, Node.js 22+ i bazy PostgreSQL (wystarczy darmowy projekt w Neon).

### Backend

Działa pod adresem http://localhost:5180, Swagger: http://localhost:5180/swagger.

```bash
cd Backend/GreenCharge
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project GreenCharge.API
dotnet ef database update --project GreenCharge.Infrastructure --startup-project GreenCharge.API
dotnet run --project GreenCharge.API --launch-profile http
```

Migracja tworzy tabele i trzy przykładowe ładowarki.

### Frontend

Działa pod adresem http://localhost:5173 i łączy się z API pod http://localhost:5180 (inny adres można ustawić w `VITE_API_URL`).

```bash
cd Frontend
npm ci
npm run dev
```

### Docker

`docker compose up --build` uruchamia stronę pod http://localhost:3000 i API pod http://localhost:5000. Connection string wpisz do pliku `.env` (wzór w `.env.example`).

### Testy

```bash
(cd Backend/GreenCharge && dotnet test)
(cd Frontend && npm test)
```

## Decyzje projektowe

- Backend w Clean Architecture (Core, Application, Infrastructure, API), dzięki czemu reguły biznesowe da się testować bez bazy i warstwy webowej.
- Dni liczę według czasu brytyjskiego. Obsługuje to też dni zmiany czasu, kiedy doba ma 46 lub 50 półgodzinnych przedziałów zamiast 48.
- "Dwa kolejne dni" dla najlepszego okna to jutro i pojutrze, tak samo jak w kolumnach miksu.
- Okno przesuwa się co 30 minut. Okna z brakującymi danymi są pomijane, a niepełny dzień w miksie jest oznaczony na stronie.
- Nie ma logowania: przeglądarka dostaje losowe id w `localStorage` i wysyła je w nagłówku `X-User-Id`.
- Nakładanie się rezerwacji sprawdza handler (czytelny błąd 409), a dodatkowo exclusion constraint w PostgreSQL, który działa też przy dwóch zapytaniach w tej samej chwili.
- Widok kalendarza to własny wybór dnia i siatka godzin z zajętymi terminami. Był prostszy w użyciu niż FullCalendar i zmniejszył kod JavaScript ponad dwa razy.

## Testy

Backend (35 testów) sprawdza reguły z zadania, w których najłatwiej o błąd: średnie i czyste źródła w miksie, dni zmiany czasu, okno przez północ i z lukami, nakładanie się rezerwacji, rezerwacje w przeszłości, zakres 1 do 6 godzin, dzienny limit, zachowanie przy awarii zewnętrznego API i CORS.

Frontend (13 testów) sprawdza główne działania użytkownika z atrapą API: wybór godzin i rezerwację, blokadę zajętych godzin, pokazywanie błędów z API, oznaczenie najczystszego dnia, przekazanie najlepszego okna do rezerwacji, anulowanie, przełączanie motywu i języka oraz polskie formy liczby mnogiej.

## Dodatki

- Limit 6 godzin dziennie na osobę, żeby nikt nie zajął całego czasu.
- Ochrona przed podwójną rezerwacją na poziomie bazy danych.
- Przycisk "Reserve this time" przenosi najlepsze okno do formularza rezerwacji.
- Wyróżniony najczystszy dzień i podpowiedzi przy wyborze godzin.
- Tryb jasny i ciemny. Wybór jest zapamiętany w przeglądarce, a przy pierwszej wizycie strona bierze motyw z ustawień systemu.
- Aplikacja po polsku i po angielsku (react-i18next, teksty w `src/i18n/locales`), z przyciskiem PL / EN w nagłówku. Przy pierwszej wizycie język jest brany z przeglądarki. Daty i liczba mnoga ("1 godzina", "2 godziny", "5 godzin") są zgodne z wybranym językiem, a komunikaty błędów z API są tłumaczone po ich kodach.
- Docker, `docker compose` i `render.yaml` do wdrożenia.
