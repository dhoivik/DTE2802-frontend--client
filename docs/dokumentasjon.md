# Bruktbørsen – nettside

**DTE-2802, porteføljeoppgave del 2** · David Høivik · desember 2026
Repo: <https://github.com/dhoivik/DTE2802-frontend--client>

## 1. Løsningen

Bruktbørsen er en markedsplass for brukte ting. Nettsiden er en Blazor Web App (.NET 10) med interaktivitet per side og komponent. Den har ingen egen database: all data hentes fra API-et gruppa laget i del 1.

Løsningen har to prosjekter:

- **`Bruktborsen.Web`** (server) har de statiske og server-interaktive sidene, innloggingen og videresendingen til API-et.
- **`Bruktborsen.Web.Client`** (WebAssembly) har sidene som kjører i nettleseren, og koden begge prosjektene deler: DTO-er, API-tjenester og norske tekster.

API-tjenestene (`ListingsApi`, `OffersApi` og så videre) er skrevet én gang. De returnerer et `ApiResult<T>` med enten data eller en feil, slik at sidene slipper å fange exceptions. Feilmeldingen hentes fra `detail` i API-ets `ProblemDetails`, som allerede er på norsk, og valideringsfeil kobles til riktig felt i skjemaet.

## 2. Render modes

Alle fire render modes er brukt. Regelen har vært å velge det enkleste som gir god nok brukeropplevelse.

| Side | Render mode | Begrunnelse |
|---|---|---|
| Forside med søk og filtre (`/`) | Static SSR med stream rendering | Søket er et vanlig GET-skjema, så filtrene ligger i adressen og kan deles og bokmerkes. Siden trenger ingen tilkobling og vises raskt. |
| Annonseside (`/annonse/{id}`) | Static SSR | Mest lesing. Prisvurdering og prishistorikk rendres som HTML og SVG på serveren. |
| Favorittknapp og budpanel på annonsesiden | InteractiveServer (øyer) | Små handlinger for innloggede som trenger svar med en gang. Resten av siden forblir statisk. |
| Logg inn, registrer, logg ut | Static SSR | Innloggingscookien må settes i et vanlig HTTP-svar. Det går ikke over en SignalR-tilkobling. |
| Min side: annonser, mottatte bud, mine bud, favoritter | InteractiveServer | Mange handlinger mot API-et (aksepter, avslå, trekk, fjern) der lista skal oppdateres uten ny sidelasting. Bare for innloggede. |
| Ny og endre annonse | InteractiveAuto | Prisforslaget oppdateres mens skjemaet fylles ut. Første gang kjører skjemaet på serveren, så det virker med en gang. Senere kjører det i nettleseren uten fast tilkobling. |
| Statistikk (`/statistikk`) | InteractiveWebAssembly | Tallene hentes én gang. Bytte av måltall, sortering og valg av kategori skjer i nettleseren uten nye kall og uten å belaste serveren. |
| Kategoriadministrasjon | InteractiveServer | Liten side for få brukere. Rollesjekken skjer på serveren, og det er ikke verdt å laste ned WebAssembly for den. |

**Prerendering.** Interaktive sider henter data under prerendering og lagrer dem i egenskaper merket `[PersistentState]`. Når siden blir interaktiv, ligger dataene allerede der, så ingenting hentes to ganger og siden blinker ikke. Dette er kontrollert i nettleserens nettverksfane: statistikksiden og endre-skjemaet gjør ingen nye kall når WebAssembly tar over.

## 3. Innlogging

API-et gir et bearer-token ved innlogging. Jeg valgte å la tokenet bli på Blazor-serveren og bruke en vanlig cookie mot nettleseren:

1. Skjemaet på `/logg-inn` sendes til Blazor-serveren, som kaller API-ets `login` og `me`.
2. Tokenet lagres i `TokenStore` på serveren. Nettleseren får en `HttpOnly`-cookie med brukerens id, navn, roller og en økt-id.
3. Sider som kjører på serveren, henter tokenet fra `TokenStore` og kaller API-et direkte.
4. Sider som kjører i WebAssembly, kaller `/bff/...` på Blazor-serveren. Den legger på tokenet og sender kallet videre til API-et.

Dermed virker innloggingen likt i alle render modes, og tokenet er aldri tilgjengelig for JavaScript i nettleseren. Opplysningene om brukeren sendes til WebAssembly-delen med `AddAuthenticationStateSerialization`, slik at `<AuthorizeView>` og `[Authorize]` oppfører seg likt begge steder. Videresendingen krever en egen header (`X-Bff`) og cookien er `SameSite=Lax`, som vern mot forfalskede kall fra andre nettsteder. Tokenet fornyes automatisk med refresh-tokenet før det utløper.

Svakheten er at `TokenStore` ligger i minnet. Starter serveren på nytt, må alle logge inn igjen. I produksjon ville jeg brukt et delt lager, for eksempel Redis.

## 4. Funksjoner

- **Søk og filtre:** tekst, kategori, tilstand, prisområde og sortering. Aktive filtre vises som merker over resultatene.
- **Bud:** budpanelet viser bare det som er mulig. Uinnloggede får lenke til innlogging, selgeren får lenke til mottatte bud, og en kjøper med ventende bud kan trekke det. Selgeren aksepterer og avslår på Min side, med bekreftelse før aksept.
- **Egne annonser:** legg ut, endre og fjern. Solgte og fjernede annonser kan ikke endres.
- **Favoritter:** lagres fra annonsesiden og vises på Min side.
- **Kategorier:** Admin kan legge til, endre og slette. Kategorier med annonser kan ikke slettes, og da vises en forklaring i stedet for knappen.
- **Tilpasset meny:** «Min side» vises for innloggede og «Kategorier» bare for Admin.

**Analyse i klartekst.** Tallene fra API-et forklares med ord:

- *Prisvurdering* på annonsesiden: en skala Lav–Normal–Høy og en setning som «Prisen er høy sammenlignet med lignende salg», med antall salg og typisk pris i kategorien.
- *Prisforslag* i annonseskjemaet: forslaget, hvor mange salg det bygger på, og en sammenligning med prisen selgeren skriver inn («Prisen din er 15 % over forslaget»). Har kategorien for få salg, sier siden det.
- *Prishistorikk:* en graf og en liste over endringene, oppsummert som «Satt ned 600 kr (9 %)».
- *Statistikk:* hvert måltall har en forklaring, og kategorier med få salg merkes som usikre.

## 5. Design

Designet er egen CSS uten rammeverk. Farger, skriftstørrelser og avstander er CSS-variabler i `app.css`, og hver komponent har sin egen CSS-fil. Sidene er laget for mobil først. Mobilmenyen er et `<details>`-element uten JavaScript, så den virker også på de statiske sidene. Diagrammene er HTML, CSS og SVG uten bibliotek, og fargene er kontrollert for fargeblindhet.

![Forsiden på PC](skjermbilder/forside-pc.png){width=60%} ![Annonsesiden på mobil](skjermbilder/annonse-mobil.png){width=22%}

*Forsiden på PC og annonsesiden med prisvurdering på mobil.*

![Annonseskjema med prisforslag](skjermbilder/annonseskjema-pc.png){width=48%} ![Statistikk](skjermbilder/statistikk-pc.png){width=48%}

*Annonseskjemaet med prisforslag (InteractiveAuto) og statistikksiden (InteractiveWebAssembly).*

## 6. Endringer i API-et

API-et følger spesifikasjonen fra del 1. Ingen eksisterende ruter eller svar er endret, og `register` og `login` er fortsatt `MapIdentityApi`. To endepunkter er lagt til, med tester:

| Endepunkt | Hvorfor |
|---|---|
| `PUT /api/auth/me` med `{ fullName }` | `register` tar bare e-post og passord, så nye brukere fikk tomt navn. Nettsiden kaller dette rett etter registrering. |
| `GET /api/offers/received` | Gir selgeren alle bud på egne annonser i ett kall, i stedet for ett kall per annonse. |

CORS-oppsettet i API-et er urørt, men brukes ikke, siden nettleseren aldri kaller API-et direkte.

## 7. Kjente begrensninger

- Innloggingen overlever ikke en omstart av Blazor-serveren (se punkt 3).
- API-et har ikke paginering, så forsiden viser alle aktive annonser.
- Bilder legges inn som nettadresse. API-et har ikke opplasting.

## 8. Bruk av KI

ChatGPT (OpenAI) og Claude (Anthropic) ble brukt for å forklare og gå igjennom begreper, bedrive språkvask, bughunting og som inspirasjon til design- og kodearbeid.

## 9. Refleksjon

Jeg valgte en statisk forside fordi filtrene ligger i adressen og kan derfor deles, men det at siden må lastes på nytt ved hvert søk er en ulempe. Kanskje et mer interaktivt søk hadde vært bedre bruksmessig. Underveis fikk jeg også blant annet problemer med at lavt bud ikke ga noen melding og jeg måtte løse det ved å la API-et avvise budet. 

`register` fra `MapIdentityApi` hadde ikke mulighet til å legge inn navn så det måtte jeg løse med et eget endepunkt. Vi burde nok forutsett og lagt til den funksjonaliteten da vi skrev API-et.
