# WinKey

**Nyckeln till Windows dolda verktyg.**

WinKey samlar Windows inbyggda verktyg och kommandon på ett ställe – konsoler som `devmgmt.msc` och `services.msc`, kontrollpanelsobjekt som `ncpa.cpl`, Fjärrskrivbord (`mstsc`), nätverkskommandon, reparationsverktyg och genvägar till specialmappar. Ett klick i stället för att komma ihåg kommandot.

## Funktioner
- Över 120 verktyg i sju kategorier
- Sök på namn, kommando eller beskrivning (Ctrl+F)
- Favoriter och senast använda
- Verktyg som kräver administratör startas med UAC-fråga
- Kopiera kommandot och lär dig det till Win+R
- Egna kommandon, program, skript och mappar

## Bygga
- Visual Studio 2022/2026 med .NET 10 SDK
- Öppna `WinKey.slnx` och kör

## Version
Versionsnumret sätts i `Directory.Build.props`. Se [CHANGELOG.md](CHANGELOG.md).

## Release
Bygget i GitHub Actions körs bara vid release:

```
git tag v1.0.0
git push origin v1.0.0
```

© 2026 RolfIT – [rolfit.se](https://rolfit.se)
