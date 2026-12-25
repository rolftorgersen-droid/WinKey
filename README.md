# WinKey

**Nyckeln till Windows dolda verktyg.**

WinKey samlar Windows inbyggda verktyg och kommandon på ett ställe – konsoler som `devmgmt.msc` och `services.msc`, kontrollpanelsobjekt som `ncpa.cpl`, Fjärrskrivbord (`mstsc`), nätverkskommandon, reparationsverktyg och genvägar till specialmappar. Ett klick i stället för att komma ihåg kommandot.

## Funktioner
- 225 verktyg i åtta kategorier, bland annat PowerShell och winget
- Snabbtangent Win+Shift+K och ikon i systemfältet med favoriter
- Egen Kör-ruta med historik (Ctrl+R)
- Kortvy och listvy
- Sök på namn, kommando eller beskrivning (Ctrl+F)
- Favoriter och senast använda
- Verktyg som kräver administratör startas med UAC-fråga
- Kopiera kommandot och lär dig det till Win+R
- Egna kommandon, program, skript och mappar

## Ladda ner
[rolfit.se/program/winkey](https://rolfit.se/program/winkey/) – installationsprogram för Windows 10 och 11. Inga administratörsrättigheter behövs, och WinKey säger till när en ny version finns.

## Bygga
- Visual Studio 2022/2026 med .NET 10 SDK
- Öppna `WinKey.slnx` och kör

## Version
Versionsnumret sätts i `Directory.Build.props`. Se [CHANGELOG.md](CHANGELOG.md).

## Släpp en ny version
Varje ändring kontrolleras automatiskt (arbetsflödet *Kontroll*). En ny version byggs och publiceras bara vid släpp:

1. Höj `Version` i `Directory.Build.props`.
2. Lägg till versionen överst i `CHANGELOG.md` – rubriken skrivs `## 1.2.0 – Rubrik (ÅÅÅÅ-MM-DD)`.
3. Gör en commit på `main` med `[släpp]` i meddelandet (eller kör Actions → Build → Run workflow).

Då byggs installationsprogrammet (Inno Setup), en release skapas på GitHub och sidan
https://rolfit.se/program/winkey/ samt kortet på https://rolfit.se/program/ uppdateras via FTP
(hemligheterna `ROLFIT_FTP_HOST`, `ROLFIT_FTP_USER`, `ROLFIT_FTP_PASSWORD`).

## Licens
WinKey är fritt att använda, ändra och sprida enligt [MIT-licensen](LICENSE).

© 2026 Rolf Torgersen, RolfIT – [rolfit.se](https://rolfit.se)
