# Ändringslogg – WinKey

Alla viktiga ändringar i WinKey dokumenteras här.
Versionsnumret sätts i `Directory.Build.props`.

## [1.0.0] – 2026-12-02

### Nytt
- Första versionen av WinKey – nyckeln till Windows dolda verktyg.
- Över 120 inbyggda verktyg i sju kategorier:
  - **Konsoler (MSC)** – enhetshanteraren, tjänster, datorhantering, diskhantering, loggboken, schemaläggaren, gpedit m.fl.
  - **Systemverktyg** – msconfig, msinfo32, regedit, resmon, tillförlitlighetsövervakaren, miljövariabler, Windows-funktioner m.fl.
  - **Kontrollpanelen** – ncpa.cpl, appwiz.cpl, sysdm.cpl, powercfg.cpl, mmsys.cpl, God Mode m.fl.
  - **Nätverk & fjärr** – Fjärrskrivbord (mstsc), Fjärrhjälp, ipconfig, ping, tracert, netstat, arp, Wi-Fi-rapport m.fl.
  - **Underhåll & reparation** – sfc, DISM, chkdsk, diskrensning, systemåterställning, batteri- och energirapport m.fl.
  - **Inställningar** – direktlänkar till Windows Update, autostartappar, lagring, Wi-Fi, VPN m.fl.
  - **Mappar** – Autostart, AppData, Temp, Skicka till, Alla appar, hosts-filen m.fl.
- Ett klick på ett kort startar verktyget. Nätverks- och reparationskommandon körs i ett kommandofönster som står kvar öppet.
- Sköld-markering på verktyg som kräver administratör – de startas automatiskt med UAC-fråga.
- Högerklicksmeny: starta som administratör, kopiera kommando, favorit på/av.
- Favoriter och Senast använda (de 12 senaste).
- Sök i alla kategorier på namn, kommando och beskrivning. Ctrl+F, Enter startar första träffen, Esc rensar.
- Egna kommandon: lägg till egna program, skript, kommandon och mappar (med Testa-knapp).
- Inställningar sparas i `%APPDATA%\WinKey\settings.json`.
- Mörkt tema med sidomeny, egen ikon och mörk titelrad.
- GitHub Actions-bygge som bara körs vid release (tagg `v*` eller manuellt).
