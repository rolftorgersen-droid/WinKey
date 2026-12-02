using WinKey.Models;
using static WinKey.Models.Categories;

namespace WinKey.Data;

/// <summary>Inbyggd lista med Windows-verktyg och kommandon.</summary>
public static class CommandCatalog
{
    private static WinCommand L(string id, string name, string cmd, string args, string desc, string cat, bool admin = false)
        => new() { Id = id, Name = name, Command = cmd, Arguments = args, Description = desc, Category = cat, RequiresAdmin = admin, Kind = CommandKind.Launch };

    private static WinCommand C(string id, string name, string cmd, string desc, string cat, bool admin = false)
        => new() { Id = id, Name = name, Command = cmd, Description = desc, Category = cat, RequiresAdmin = admin, Kind = CommandKind.Console };

    private static WinCommand F(string id, string name, string path, string desc)
        => new() { Id = id, Name = name, Command = path, Description = desc, Category = Folders, Kind = CommandKind.Folder };

    private static WinCommand P(string id, string name, string ps, string desc, bool admin = false)
        => new() { Id = id, Name = name, Command = ps, Description = desc, Category = PowerShell, RequiresAdmin = admin, Kind = CommandKind.PowerShell };

    private static WinCommand Cpl(string id, string name, string cpl, string desc, bool admin = false)
        => L(id, name, "control.exe", cpl, desc, ControlPanel, admin);

    public static IReadOnlyList<WinCommand> All { get; } =
    [
        // ── Konsoler (MSC) ───────────────────────────────────────────────
        L("compmgmt", "Datorhantering", "compmgmt.msc", "", "Samlar enhetshanteraren, diskhantering, tjänster, händelser och användare på ett ställe.", Consoles, true),
        L("devmgmt", "Enhetshanteraren", "devmgmt.msc", "", "Visa hårdvara, uppdatera eller avinstallera drivrutiner och hitta enheter med fel.", Consoles),
        L("diskmgmt", "Diskhantering", "diskmgmt.msc", "", "Partitionera, formatera, ändra storlek och byt enhetsbokstav på diskar.", Consoles, true),
        L("services", "Tjänster", "services.msc", "", "Starta, stoppa och ändra starttyp för Windows-tjänster.", Consoles),
        L("eventvwr", "Loggboken", "eventvwr.msc", "", "Händelseloggar – leta efter fel, varningar och krascher.", Consoles),
        L("taskschd", "Schemaläggaren", "taskschd.msc", "", "Se och skapa schemalagda uppgifter som körs automatiskt.", Consoles),
        L("perfmonmsc", "Prestandaövervakaren", "perfmon.msc", "", "Detaljerade prestandaräknare och datainsamlare.", Consoles, true),
        L("gpedit", "Redigerare för grupprinciper", "gpedit.msc", "", "Lokala grupprinciper. Finns bara i Windows Pro/Enterprise/Education.", Consoles, true),
        L("secpol", "Lokal säkerhetsprincip", "secpol.msc", "", "Lösenordsregler, granskning och användarrättigheter. Kräver Pro eller högre.", Consoles, true),
        L("lusrmgr", "Lokala användare och grupper", "lusrmgr.msc", "", "Hantera lokala konton och grupper. Kräver Pro eller högre.", Consoles, true),
        L("certmgr", "Certifikat – användare", "certmgr.msc", "", "Certifikat för den inloggade användaren.", Consoles),
        L("certlm", "Certifikat – dator", "certlm.msc", "", "Certifikat för hela datorn.", Consoles, true),
        L("fsmgmt", "Delade mappar", "fsmgmt.msc", "", "Visa utdelningar, öppna sessioner och filer som andra använder.", Consoles, true),
        L("wfmsc", "Brandvägg med avancerad säkerhet", "wf.msc", "", "Detaljerade in- och utgående brandväggsregler.", Consoles, true),
        L("tpm", "TPM-hantering", "tpm.msc", "", "Status för säkerhetskretsen TPM (krävs för Windows 11 och BitLocker).", Consoles, true),
        L("printmanagement", "Utskriftshantering", "printmanagement.msc", "", "Skrivare, drivrutiner och skrivarportar. Kräver Pro eller högre.", Consoles, true),
        L("rsop", "Resulterande principer", "rsop.msc", "", "Visar vilka grupprinciper som faktiskt gäller på datorn.", Consoles, true),
        L("comexp", "Komponenttjänster", "comexp.msc", "", "COM+, DCOM-inställningar och lokala tjänster.", Consoles, true),
        L("virtmgmt", "Hyper-V-hanteraren", "virtmgmt.msc", "", "Virtuella maskiner. Kräver att Hyper-V är aktiverat (Windows Pro).", Consoles, true),
        L("wmimgmt", "WMI-kontroll", "wmimgmt.msc", "", "Inställningar och säkerhet för WMI.", Consoles, true),

        // ── Systemverktyg ───────────────────────────────────────────────
        L("taskmgr", "Aktivitetshanteraren", "taskmgr.exe", "", "Processer, prestanda, autostart och tjänster. Genväg: Ctrl+Skift+Esc.", SystemTools),
        L("msconfig", "Systemkonfiguration", "msconfig.exe", "", "Startalternativ, felsäkert läge och diagnostisk start.", SystemTools, true),
        L("msinfo32", "Systeminformation", "msinfo32.exe", "", "Fullständig sammanställning av hårdvara, BIOS och programvara.", SystemTools),
        L("regedit", "Registereditorn", "regedit.exe", "", "Redigera registret. Var försiktig – ändringar gäller direkt.", SystemTools, true),
        L("resmon", "Resursövervakaren", "resmon.exe", "", "Se exakt vilka processer som använder CPU, minne, disk och nätverk.", SystemTools),
        L("perfrel", "Tillförlitlighetsövervakaren", "perfmon.exe", "/rel", "Tidslinje över krascher, fel och installationer – bra för felsökning.", SystemTools),
        L("dxdiag", "DirectX-diagnostik", "dxdiag.exe", "", "Grafikkort, ljud och DirectX-version. Kan spara en rapport.", SystemTools),
        L("winver", "Windows-version", "winver.exe", "", "Visar exakt Windows-version och build.", SystemTools),
        L("cmd", "Kommandotolken", "cmd.exe", "", "Klassisk kommandorad.", SystemTools),
        L("cmdadmin", "Kommandotolken (admin)", "cmd.exe", "", "Kommandorad med administratörsrättigheter.", SystemTools, true),
        L("powershell", "PowerShell", "powershell.exe", "", "Windows PowerShell.", SystemTools),
        L("powershelladmin", "PowerShell (admin)", "powershell.exe", "", "PowerShell med administratörsrättigheter.", SystemTools, true),
        L("envvars", "Miljövariabler", "rundll32.exe", "sysdm.cpl,EditEnvironmentVariables", "Redigera PATH och andra miljövariabler för användaren.", SystemTools),
        L("sysadv", "Avancerade systeminställningar", "SystemPropertiesAdvanced.exe", "", "Prestanda, virtuellt minne, användarprofiler och start/återställning.", SystemTools, true),
        L("sysprot", "Systemskydd", "SystemPropertiesProtection.exe", "", "Slå på systemskydd och skapa återställningspunkter.", SystemTools, true),
        L("netplwiz", "Användarkonton (avancerat)", "netplwiz.exe", "", "Hantera konton och automatisk inloggning.", SystemTools, true),
        L("credman", "Autentiseringshanteraren", "control.exe", "/name Microsoft.CredentialManager", "Sparade lösenord för nätverk, webbplatser och fjärrskrivbord.", SystemTools),
        L("optionalfeatures", "Windows-funktioner", "optionalfeatures.exe", "", "Slå på/av t.ex. Hyper-V, .NET 3.5, Telnet, SMB 1 och WSL.", SystemTools),
        L("charmap", "Teckenuppsättning", "charmap.exe", "", "Hitta och kopiera specialtecken.", SystemTools),
        L("osk", "Skärmtangentbord", "osk.exe", "", "Tangentbord på skärmen.", SystemTools),
        L("magnify", "Förstoringsglaset", "magnify.exe", "", "Förstorar delar av skärmen. Avsluta med Win+Esc.", SystemTools),
        L("odbc", "ODBC-datakällor (64-bit)", "odbcad32.exe", "", "Databaskopplingar (DSN) för program.", SystemTools, true),
        L("iscsi", "iSCSI-initieraren", "iscsicpl.exe", "", "Anslut till iSCSI-lagring, t.ex. en Synology NAS.", SystemTools, true),
        L("sigverif", "Verifiering av filsignaturer", "sigverif.exe", "", "Hittar osignerade systemfiler och drivrutiner.", SystemTools),
        L("fsquirt", "Bluetooth-filöverföring", "fsquirt.exe", "", "Skicka eller ta emot filer via Bluetooth.", SystemTools),
        L("wt", "Windows Terminal", "wt.exe", "", "Moderna terminalen med flikar för cmd, PowerShell och WSL.", SystemTools),
        L("wtadmin", "Windows Terminal (admin)", "wt.exe", "", "Windows Terminal med administratörsrättigheter.", SystemTools, true),
        L("sndvol", "Volymmixer", "sndvol.exe", "", "Klassiska volymmixern – ljudnivå per program.", SystemTools),
        L("mblctr", "Mobilitetscenter", "mblctr.exe", "", "Ljusstyrka, batteri och presentationsläge (bärbara datorer).", SystemTools),
        L("cttune", "ClearType-justering", "cttune.exe", "", "Gör texten skarpare på skärmen.", SystemTools),
        L("dccw", "Kalibrera skärmfärger", "dccw.exe", "", "Guide för gamma, ljusstyrka, kontrast och färgbalans.", SystemTools),
        L("colorcpl", "Färghantering", "colorcpl.exe", "", "Färgprofiler (ICC) för skärmar och skrivare.", SystemTools),
        L("wbemtest", "WMI-test", "wbemtest.exe", "", "Kör WMI-frågor direkt – för felsökning och utveckling.", SystemTools, true),
        L("sandbox", "Windows Sandbox", "WindowsSandbox.exe", "", "Isolerad engångs-Windows för att testa program. Aktiveras under Windows-funktioner (Pro).", SystemTools),
        L("slmgr", "Licens- och aktiveringsinfo", "slmgr.vbs", "/dli", "Visar Windows-licens och aktiveringsstatus.", SystemTools),
        L("slmgrxpr", "Aktiveringens giltighet", "slmgr.vbs", "/xpr", "Visar om Windows är permanent aktiverat.", SystemTools),
        L("diskpart", "DiskPart", "diskpart.exe", "", "Avancerad diskhantering i textläge. Var mycket försiktig – kan radera diskar.", SystemTools, true),
        L("eudcedit", "Teckenredigeraren", "eudcedit.exe", "", "Rita egna tecken.", SystemTools),

        // ── Kontrollpanelen ─────────────────────────────────────────────
        L("control", "Kontrollpanelen", "control.exe", "", "Klassiska kontrollpanelen.", ControlPanel),
        L("godmode", "God Mode", "explorer.exe", "shell:::{ED7BA470-8E54-465E-825C-99712043E01C}", "Alla inställningar i kontrollpanelen i en enda lista.", ControlPanel),
        Cpl("appwiz", "Program och funktioner", "appwiz.cpl", "Avinstallera program och se installerade uppdateringar."),
        Cpl("ncpa", "Nätverksanslutningar", "ncpa.cpl", "Nätverkskort – IP-inställningar, DNS, aktivera/inaktivera."),
        Cpl("sysdm", "Systemegenskaper", "sysdm.cpl", "Datornamn, domän/arbetsgrupp, fjärrskrivbord och systemskydd."),
        Cpl("powercfg", "Energialternativ", "powercfg.cpl", "Energischeman, vad strömknappen gör, snabbstart."),
        Cpl("mmsys", "Ljud", "mmsys.cpl", "Uppspelnings- och inspelningsenheter, standardenhet och ljudnivåer."),
        Cpl("inetcpl", "Internetalternativ", "inetcpl.cpl", "Proxy, certifikat, säkerhetszoner och TLS-inställningar."),
        Cpl("firewall", "Windows Defender-brandväggen", "firewall.cpl", "Slå av/på brandväggen och tillåt program."),
        Cpl("timedate", "Datum och tid", "timedate.cpl", "Tidszon, tidssynkronisering och extra klockor."),
        Cpl("intl", "Region", "intl.cpl", "Format för datum, tid, tal och språk för program som inte är Unicode."),
        Cpl("mouse", "Mus", "main.cpl", "Knappar, pekarhastighet och muspekare."),
        Cpl("desk", "Bildskärm", "desk.cpl", "Upplösning och skärminställningar."),
        Cpl("joy", "Spelkontroller", "joy.cpl", "Testa och kalibrera handkontroller."),
        Cpl("bthprops", "Bluetooth-enheter", "bthprops.cpl", "Para ihop och hantera Bluetooth-enheter."),
        Cpl("wscui", "Säkerhet och underhåll", "wscui.cpl", "Säkerhetsstatus, felrapporter och automatiskt underhåll."),
        L("printers", "Enheter och skrivare", "control.exe", "printers", "Skrivare och anslutna enheter.", ControlPanel),
        L("fonts", "Teckensnitt", "control.exe", "fonts", "Visa, installera och ta bort teckensnitt.", ControlPanel),
        L("admintools", "Windows-verktyg", "control.exe", "admintools", "Mappen med alla administrativa verktyg.", ControlPanel),
        L("userpasswords", "Användarkonton", "control.exe", "userpasswords", "Kontrollpanelens kontohantering.", ControlPanel),
        L("sysremote", "Fjärrinställningar", "SystemPropertiesRemote.exe", "", "Tillåt fjärrskrivbord och fjärrhjälp till den här datorn.", ControlPanel, true),
        L("bitlocker", "BitLocker-diskkryptering", "control.exe", "/name Microsoft.BitLockerDriveEncryption", "Slå på/av BitLocker och spara återställningsnyckel. Kräver Pro.", ControlPanel),
        L("sdclt", "Säkerhetskopiering (Windows 7)", "sdclt.exe", "", "Systemavbildning och den äldre säkerhetskopieringen.", ControlPanel),
        L("recoverydrive", "Skapa återställningsenhet", "RecoveryDrive.exe", "", "Gör ett USB-minne som kan starta och reparera Windows.", ControlPanel, true),
        L("hdwwiz", "Lägg till äldre maskinvara", "hdwwiz.exe", "", "Installera drivrutin manuellt för äldre hårdvara.", ControlPanel, true),

        // ── Nätverk & fjärr ─────────────────────────────────────────────
        L("mstsc", "Fjärrskrivbord", "mstsc.exe", "", "Anslut till en annan dator med Remote Desktop (RDP).", Network),
        L("msra", "Windows Fjärrhjälp", "msra.exe", "", "Be om eller erbjud hjälp via fjärrhjälp.", Network),
        C("ipconfig", "IP-konfiguration", "ipconfig /all", "Alla nätverkskort med IP, MAC, gateway, DNS och DHCP.", Network),
        C("flushdns", "Töm DNS-cachen", "ipconfig /flushdns", "Rensar sparade DNS-uppslag – bra när en sida inte hittas.", Network, true),
        C("renewip", "Förnya IP-adress", "ipconfig /release && ipconfig /renew", "Släpper och hämtar ny IP-adress från DHCP.", Network, true),
        C("ping", "Ping Google DNS", "ping 8.8.8.8", "Testar att internetanslutningen fungerar.", Network),
        C("pingt", "Kontinuerlig ping", "ping -t 8.8.8.8", "Pingar tills du trycker Ctrl+C – bra för att hitta avbrott.", Network),
        C("tracert", "Traceroute", "tracert 8.8.8.8", "Visar vägen (hopp) paketen tar ut på internet.", Network),
        C("nslookup", "DNS-uppslag", "nslookup google.se", "Testar att DNS-servern svarar.", Network),
        C("netstat", "Aktiva anslutningar", "netstat -ano", "Alla öppna portar och anslutningar med process-ID.", Network),
        C("arp", "ARP-tabell", "arp -a", "IP- och MAC-adresser för enheter datorn pratat med på nätet.", Network),
        C("route", "Routingtabell", "route print", "Visar datorns routingtabell.", Network),
        C("getmac", "MAC-adresser", "getmac /v", "MAC-adress för varje nätverkskort.", Network),
        C("wlanprofiles", "Sparade Wi-Fi-nätverk", "netsh wlan show profiles", "Alla Wi-Fi-nätverk som datorn har sparat.", Network),
        C("wlaninterfaces", "Wi-Fi-status", "netsh wlan show interfaces", "Signalstyrka, kanal, hastighet och vilket nät du är ansluten till.", Network),
        C("wlandrivers", "Wi-Fi-kortets kapacitet", "netsh wlan show drivers", "Vilka Wi-Fi-standarder och band nätverkskortet stöder.", Network),
        C("fwprofiles", "Brandväggsprofiler", "netsh advfirewall show allprofiles", "Status för brandväggen i domän-, privat och offentligt nätverk.", Network),
        C("pathping", "PathPing", "pathping 8.8.8.8", "Som tracert men mäter paketförlust per hopp (tar några minuter).", Network),
        C("netshare", "Delade mappar (lista)", "net share", "Visar alla utdelningar på datorn.", Network),
        C("netuse", "Anslutna nätverksenheter", "net use", "Visar mappade nätverksenheter, t.ex. mot en NAS.", Network),
        C("wlanreport", "Wi-Fi-rapport", "netsh wlan show wlanreport", "Skapar en HTML-rapport över Wi-Fi-historik och avbrott (sökvägen visas i fönstret).", Network, true),

        // ── Underhåll & reparation ──────────────────────────────────────
        C("sfc", "Kontrollera systemfiler", "sfc /scannow", "Söker efter och reparerar skadade Windows-filer.", Repair, true),
        C("dismcheck", "DISM – kontrollera avbildning", "DISM /Online /Cleanup-Image /ScanHealth", "Kontrollerar om Windows-avbildningen är skadad.", Repair, true),
        C("dismrestore", "DISM – reparera avbildning", "DISM /Online /Cleanup-Image /RestoreHealth", "Reparerar Windows-avbildningen. Kör sedan sfc /scannow.", Repair, true),
        C("chkdsk", "Kontrollera disk C:", "chkdsk C: /scan", "Söker efter fel i filsystemet utan att starta om.", Repair, true),
        C("gpupdate", "Uppdatera grupprinciper", "gpupdate /force", "Tillämpar grupprinciper direkt.", Repair),
        C("batteryreport", "Batterirapport", "powercfg /batteryreport /output \"%USERPROFILE%\\Desktop\\batterirapport.html\"", "Sparar en batterirapport på skrivbordet (bärbara datorer).", Repair),
        C("energyreport", "Energirapport", "powercfg /energy /output \"%USERPROFILE%\\Desktop\\energirapport.html\"", "Analyserar energiproblem i 60 sekunder och sparar rapport på skrivbordet.", Repair, true),
        C("systeminfo", "Systeminfo (text)", "systeminfo", "Installationsdatum, uppdateringar, uptime och hårdvara i textform.", Repair),
        C("driverquery", "Lista drivrutiner", "driverquery /v", "Alla installerade drivrutiner.", Repair),
        L("cleanmgr", "Diskrensning", "cleanmgr.exe", "", "Rensa temporära filer, papperskorg och gamla uppdateringar.", Repair),
        L("dfrgui", "Optimera enheter", "dfrgui.exe", "", "Defragmentera hårddiskar och kör TRIM på SSD.", Repair),
        L("rstrui", "Systemåterställning", "rstrui.exe", "", "Återställ datorn till en tidigare återställningspunkt.", Repair, true),
        L("mdsched", "Minnesdiagnostik", "mdsched.exe", "", "Testar RAM-minnet vid nästa omstart.", Repair, true),
        C("bitlockerstatus", "BitLocker-status", "manage-bde -status", "Krypteringsstatus för alla diskar.", Repair, true),
        C("uptime", "Drifttid sedan omstart", "net statistics workstation", "Raden ”Statistik sedan” visar när datorn startades senast.", Repair),
        C("lastshutdown", "Senaste omstart (händelselogg)", "wevtutil qe System /q:\"*[System[(EventID=1074)]]\" /c:5 /rd:true /f:text", "De fem senaste avstängningarna/omstarterna och vad som orsakade dem.", Repair),
        L("recovery", "Återställning / avancerad start", "ms-settings:recovery", "", "Starta om till avancerad start eller återställ datorn.", Repair),
        L("troubleshoot", "Felsökare", "ms-settings:troubleshoot", "", "Windows inbyggda felsökare.", Repair),

        // ── PowerShell & winget ─────────────────────────────────────────
        C("wingetupgrade", "Program som kan uppdateras", "winget upgrade", "Listar installerade program som har nyare versioner (winget).", PowerShell),
        C("wingetupgradeall", "Uppdatera alla program", "winget upgrade --all", "Uppdaterar alla program som winget hittar. Vissa kan fråga om administratör.", PowerShell),
        C("wingetlist", "Installerade program (winget)", "winget list", "Alla installerade program med version och källa.", PowerShell),
        P("computerinfo", "Datorinformation", "Get-ComputerInfo | Select-Object CsName,WindowsProductName,WindowsVersion,OsBuildNumber,CsManufacturer,CsModel,CsTotalPhysicalMemory,BiosSMBIOSBIOSVersion", "Datornamn, Windows-version, tillverkare, modell, minne och BIOS.", false),
        P("physicaldisk", "Diskarnas hälsa", "Get-PhysicalDisk | Format-Table FriendlyName,MediaType,BusType,HealthStatus,OperationalStatus,@{n='GB';e={[math]::Round($_.Size/1GB)}} -AutoSize", "Hälsostatus för hårddiskar och SSD:er.", false),
        P("volumes", "Diskar och ledigt utrymme", "Get-Volume | Where-Object DriveLetter | Format-Table DriveLetter,FileSystemLabel,FileSystem,HealthStatus,@{n='Ledigt GB';e={[math]::Round($_.SizeRemaining/1GB,1)}},@{n='Totalt GB';e={[math]::Round($_.Size/1GB,1)}} -AutoSize", "Alla enheter med filsystem och ledigt utrymme.", false),
        P("netadapter", "Nätverkskort", "Get-NetAdapter | Format-Table Name,InterfaceDescription,Status,LinkSpeed,MacAddress -AutoSize", "Alla nätverkskort med status, hastighet och MAC-adress.", false),
        P("netip", "IP-adresser", "Get-NetIPConfiguration", "IP, gateway och DNS per nätverkskort i läsbar form.", false),
        P("testnet", "Testa anslutning (port 443)", "Test-NetConnection google.se -Port 443", "Testar DNS, ping och att port 443 (HTTPS) går att nå.", false),
        P("services_running", "Tjänster som körs", "Get-Service | Where-Object Status -eq 'Running' | Sort-Object DisplayName | Format-Table Name,DisplayName -AutoSize", "Alla Windows-tjänster som körs just nu.", false),
        P("topcpu", "Mest CPU-krävande processer", "Get-Process | Sort-Object CPU -Descending | Select-Object -First 15 Name,Id,CPU,@{n='Minne MB';e={[math]::Round($_.WorkingSet64/1MB)}} | Format-Table -AutoSize", "De 15 processer som använt mest processortid.", false),
        P("hotfix", "Installerade uppdateringar", "Get-HotFix | Sort-Object InstalledOn -Descending | Format-Table HotFixID,Description,InstalledOn -AutoSize", "Windows-uppdateringar (KB) sorterade på datum.", false),
        P("defenderstatus", "Defender-status", "Get-MpComputerStatus | Select-Object AMServiceEnabled,AntivirusEnabled,RealTimeProtectionEnabled,AntivirusSignatureLastUpdated,QuickScanEndTime,FullScanEndTime", "Virusskyddets status och när det senast uppdaterades och skannade.", false),
        P("defenderquick", "Defender snabbsökning", "Start-MpScan -ScanType QuickScan; 'Snabbsökningen är klar.'", "Kör en snabbsökning efter skadlig kod.", true),
        P("startupitems", "Autostartprogram (lista)", "Get-CimInstance Win32_StartupCommand | Format-Table Name,Command,Location -AutoSize -Wrap", "Program som startar automatiskt och var de är registrerade.", false),
        P("bootevents", "Senaste starttid", "(Get-CimInstance Win32_OperatingSystem).LastBootUpTime", "När datorn startades senast.", false),
        P("pshistory", "PowerShell-historik", "Get-Content (Get-PSReadLineOption).HistorySavePath -Tail 50", "De 50 senaste kommandona du skrivit i PowerShell.", false),
        P("wsllist", "WSL-distributioner", "wsl --list --verbose", "Installerade Linux-distributioner i WSL och deras status.", false),

        // ── Inställningar (ms-settings) ─────────────────────────────────
        L("winupdate", "Windows Update", "ms-settings:windowsupdate", "", "Sök efter och installera uppdateringar.", Settings),
        L("appsfeatures", "Installerade appar", "ms-settings:appsfeatures", "", "Avinstallera och hantera appar.", Settings),
        L("startupapps", "Autostartappar", "ms-settings:startupapps", "", "Välj vilka appar som startar med Windows.", Settings),
        L("defaultapps", "Standardappar", "ms-settings:defaultapps", "", "Välj vilket program som öppnar vilken filtyp.", Settings),
        L("storage", "Lagring", "ms-settings:storagesense", "", "Se vad som tar plats och slå på Lagringsinsikt.", Settings),
        L("display", "Skärm", "ms-settings:display", "", "Upplösning, skalning och flera skärmar.", Settings),
        L("sound", "Ljudinställningar", "ms-settings:sound", "", "In- och utenheter.", Settings),
        L("bluetooth", "Bluetooth och enheter", "ms-settings:bluetooth", "", "Para ihop Bluetooth-enheter.", Settings),
        L("wifi", "Wi-Fi", "ms-settings:network-wifi", "", "Wi-Fi-inställningar och kända nätverk.", Settings),
        L("networkstatus", "Nätverksstatus", "ms-settings:network-status", "", "Nätverksöversikt och nätverksåterställning.", Settings),
        L("vpn", "VPN", "ms-settings:network-vpn", "", "Windows inbyggda VPN-anslutningar.", Settings),
        L("defender", "Windows-säkerhet", "windowsdefender:", "", "Virusskydd, brandvägg och enhetssäkerhet.", Settings),
        L("privacy", "Sekretess", "ms-settings:privacy", "", "Behörigheter för kamera, mikrofon, plats m.m.", Settings),
        L("developers", "För utvecklare", "ms-settings:developers", "", "Utvecklarläge, sudo och terminalinställningar.", Settings),
        L("activation", "Aktivering", "ms-settings:activation", "", "Windows-aktivering och byte av produktnyckel.", Settings),
        L("backup", "Windows Backup", "ms-settings:backup", "", "Säkerhetskopiering till OneDrive.", Settings),
        L("about", "Om datorn", "ms-settings:about", "", "Datornamn, Windows-utgåva och specifikationer.", Settings),

        // ── Mappar ──────────────────────────────────────────────────────
        F("startup", "Autostart (användare)", "shell:startup", "Genvägar här startar när du loggar in."),
        F("commonstartup", "Autostart (alla användare)", "shell:common startup", "Startar för alla som loggar in på datorn."),
        F("appdata", "AppData\\Roaming", "%APPDATA%", "Programinställningar som följer användaren."),
        F("localappdata", "AppData\\Local", "%LOCALAPPDATA%", "Lokala programdata och cache."),
        F("temp", "Temp", "%TEMP%", "Temporära filer – kan oftast tömmas."),
        F("wintemp", "Windows Temp", "%WINDIR%\\Temp", "Systemets temporära filer."),
        F("sendto", "Skicka till", "shell:sendto", "Lägg till egna mål i högerklicksmenyn Skicka till."),
        F("downloads", "Hämtade filer", "shell:downloads", "Mappen Hämtade filer."),
        F("recent", "Senaste filer", "shell:recent", "Genvägar till nyligen öppnade filer."),
        F("appsfolder", "Alla appar", "shell:AppsFolder", "Alla installerade appar, även Store-appar – går att skapa genvägar."),
        F("fontsfolder", "Teckensnittsmappen", "shell:fonts", "Installerade teckensnitt."),
        F("hostsfolder", "Mappen etc (hosts)", "%WINDIR%\\System32\\drivers\\etc", "Mappen där hosts-filen ligger."),
        L("hostsedit", "Redigera hosts-filen", "notepad.exe", "%WINDIR%\\System32\\drivers\\etc\\hosts", "Öppnar hosts-filen i Anteckningar som administratör.", Folders, true),
        F("programdata", "ProgramData", "%PROGRAMDATA%", "Delade programdata för alla användare."),
        F("programfiles", "Program Files", "%ProgramFiles%", "Installerade 64-bitarsprogram."),
    ];
}
