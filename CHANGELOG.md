# Ändringslogg – WinKey

Alla viktiga ändringar i WinKey dokumenteras här.
Versionsnumret sätts i `Directory.Build.props`.

## 1.5.0 – Fler verktyg och öppen källkod (2026-12-25)

### Nytt
- **38 nya verktyg**, totalt 225. Bland annat:
  - **Underhåll & reparation** – Töm utskriftskön, Starta om Utforskaren, Återställ Microsoft Store, Tillämpade grupprinciper, Lokala konton och Domän- och Entra-anslutning.
  - **Nätverk & fjärr** – Wi-Fi-nät i närheten, Visa DNS-cachen, Proxy för Windows och Dela en mapp.
  - **PowerShell & winget** – Skapa återställningspunkt, Fel den senaste veckan, Är Säker start på? och TPM-status.
  - **Windows-inställningar** – Uppdateringshistorik, Inloggningsalternativ, Fjärrskrivbord, Mobil hotspot, Urklippshistorik och fler.
- **Öppen källkod**: WinKey har MIT-licens och är fritt att använda, ändra och sprida.

### Förbättrat
- **Bekräftelse** även innan Återställ Winsock och Uppdatera alla program.
- **Batterirapport** och **Energirapport** öppnas direkt när de är klara.

### Rättat
- Batterirapport och Energirapport kunde misslyckas eller hamna i fel mapp när skrivbordet ligger i OneDrive.

## 1.4.0 – Fler kommandon (2026-12-23)

### Nytt
- **15 nya kommandon**, totalt 187:
  - **Nätverk & fjärr** – Återställ Winsock, Återställ TCP/IP och Snabbhjälp.
  - **Underhåll & reparation** – Starta om till BIOS/UEFI, Starta om till avancerad start, Vad väckte datorn?, Vad hindrar viloläge?, Tillgängliga vilolägen, Rensa gamla uppdateringsfiler, Borttagning av skadlig programvara, Synka klockan och Enheter med problem.
  - **PowerShell & winget** – Lyssnande portar med program, Säkerhetskopiera alla drivrutiner och Exportera programlista.
- **Bekräftelse** innan kommandon som startar om datorn eller nollställer TCP/IP.

### Rättat
- Programmet visade version 1.3.0 även efter uppdatering, och kunde därför erbjuda en uppdatering som redan var installerad.

## 1.3.2 – Nytt färgtema (2026-12-12)

### Förbättrat
- **Nytt tema** i orange som matchar programikonen – knappar, ikoner och infobox.
- **Titelraden** längst upp har samma färger som programmet i Windows 11.

## 1.3.1 – Ny programikon (2026-12-12)

### Förbättrat
- **Programikonen** är nu orange, så att WinKey är lättare att känna igen på skrivbordet och i aktivitetsfältet.

## 1.3.0 – Uppdateringar och versionshistorik (2026-12-12)

### Nytt
- **Uppdateringar** under Inställningar & om: knappen Sök efter uppdateringar visar om det finns en ny version på rolfit.se, med en lista över vad som är nytt.
- **Ladda ner och installera** hämtar den nya versionen, kontrollerar filen (SHA-256) och startar installationen. Inställningar och favoriter finns kvar.
- **Automatisk sökning** en gång per dag (kan stängas av). Finns en ny version visas en knapp i sidomenyn – och ett meddelande vid klockan om WinKey ligger i systemfältet.
- **Versionshistorik** – alla versioner och vad som ändrats, direkt i programmet.

### Förbättrat
- **Förklaringar på Batteri & ström**: håll muspekaren över rutorna Laddare ansluten, Batterinivå, Laddning, Urladdning och Spänning för en jordnära förklaring av vad som händer – med badkaret som liknelse, normala värden och räkneexempel.

## 1.2.0 – Batteri & ström (2026-12-12)

### Nytt
- **Batteri & ström** – ny sida i sidomenyn som visar laddningen live (uppdateras varannan sekund): om laddaren är ansluten, batterinivå i procent, laddning och urladdning i watt och batteriets spänning. Värdena läses via WMI (`BatteryStatus` och `Win32_Battery`).
- Livegraf över laddning och urladdning de senaste 5 minuterna.
- Knappen **Batterirapport** skapar Windows batterirapport (`powercfg /batteryreport`) och öppnar den – där syns batteriets hälsa, alltså nuvarande kapacitet jämfört med originalet.
- På datorer utan batteri visas ”Ingen batteriinformation (stationär dator)”.
- Mätningen körs bara när sidan är öppen och WinKey syns – inte i systemfältet.

## 1.1.0 – Systemfält, snabbtangent och Kör-ruta (2026-12-02)

### Nytt
- **Snabbtangent Win+Shift+K** tar fram WinKey var du än är – tryck igen för att gömma det.
- **Systemfältet**: krysset stänger WinKey till ikonen vid klockan. Vänsterklick visar fönstret, högerklick ger snabbmeny med Favoriter, Senast använda och Avsluta.
- **Starta med Windows** (dolt i systemfältet) – kan slås på under Inställningar & om.
- Bara en WinKey körs åt gången. Startas programmet igen tas det öppna fönstret fram.
- **Kör kommando** – en egen Kör-ruta (som Win+R) med historik, val att visa resultatet i cmd och att köra som administratör. Ctrl+R öppnar den. Pil upp/ned bläddrar i historiken, Ctrl+Enter kör som administratör.
- **Listvy** – växla mellan kort och kompakt lista (Ctrl+1 / Ctrl+2). Valet sparas.
- **Ny kategori PowerShell & winget** med 18 färdiga kommandon: uppdatera alla program med winget, diskarnas hälsa, ledigt utrymme, nätverkskort, IP-konfiguration, anslutningstest, tjänster, mest CPU-krävande processer, installerade uppdateringar, Defender-status och snabbsökning, autostartprogram, senaste starttid, PowerShell-historik och WSL.
- **Fler verktyg** i övriga kategorier: Windows Terminal, Volymmixer, Mobilitetscenter, ClearType, kalibrera skärmfärger, WMI-test, Windows Sandbox, licens- och aktiveringsinfo, DiskPart, Hyper-V-hanteraren, fjärrinställningar, BitLocker, Skapa återställningsenhet, Wi-Fi-kortets kapacitet, brandväggsprofiler, PathPing, net share/net use, BitLocker-status, drifttid, senaste omstarter, utvecklarinställningar, aktivering och Windows Backup. Totalt 172 verktyg.
- Egna kommandon kan nu också köras i PowerShell.
- Esc gömmer fönstret när sökrutan är tom.

### Ändrat
- Mörk rullgardinsmeny i dialogen för egna kommandon.
- Kategorin Inställningar heter nu Windows-inställningar, och Om WinKey heter Inställningar & om.

## 1.0.0 – Första versionen (2026-12-02)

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
