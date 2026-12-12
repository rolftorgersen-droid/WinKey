using System.Management;

namespace WinKey.Services;

/// <summary>Ett mätvärde från batteriet.</summary>
public sealed record BatteryReading
{
    /// <summary>False på stationära datorer utan batteri.</summary>
    public bool HasBattery { get; init; }

    /// <summary>Laddaren är ansluten.</summary>
    public bool? PowerOnline { get; init; }

    /// <summary>Effekt in i batteriet i watt (ChargeRate / 1000).</summary>
    public double? ChargeW { get; init; }

    /// <summary>Effekt ur batteriet i watt (DischargeRate / 1000).</summary>
    public double? DischargeW { get; init; }

    /// <summary>Batterispänning i volt.</summary>
    public double? VoltageV { get; init; }

    /// <summary>Batterinivå i procent (Win32_Battery.EstimatedChargeRemaining).</summary>
    public int? Percent { get; init; }

    public bool Charging { get; init; }
    public bool Discharging { get; init; }

    /// <summary>Felmeddelande om BatteryStatus inte gick att läsa (t.ex. åtkomst nekad).</summary>
    public string? Error { get; init; }
}

/// <summary>Läser batteriet via WMI: root\wmi → BatteryStatus och root\cimv2 → Win32_Battery.</summary>
public static class BatteryService
{
    public static BatteryReading Read()
    {
        // 1. Finns det ett batteri alls? Win32_Battery saknar instanser på stationära datorer.
        int? percent = null;
        bool found = false;
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\cimv2",
                "SELECT EstimatedChargeRemaining FROM Win32_Battery");
            using var results = searcher.Get();
            int sum = 0, count = 0;
            foreach (ManagementBaseObject mo in results)
            {
                using (mo)
                {
                    found = true;
                    if (mo["EstimatedChargeRemaining"] is { } v)
                    {
                        sum += Convert.ToInt32(v);
                        count++;
                    }
                }
            }
            if (count > 0) percent = Math.Clamp(sum / count, 0, 100);
        }
        catch
        {
            // Win32_Battery kunde inte läsas – försök ändå med BatteryStatus nedan.
        }

        // 2. Live-värden från drivrutinen.
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\wmi",
                "SELECT PowerOnline, Charging, Discharging, ChargeRate, DischargeRate, Voltage FROM BatteryStatus");
            using var results = searcher.Get();

            bool any = false, online = false, charging = false, discharging = false;
            double charge = 0, discharge = 0, voltage = 0;
            int voltageCount = 0;

            // Flera batterier (vissa bärbara har två) summeras.
            foreach (ManagementBaseObject mo in results)
            {
                using (mo)
                {
                    any = true;
                    online |= AsBool(mo["PowerOnline"]);
                    charging |= AsBool(mo["Charging"]);
                    discharging |= AsBool(mo["Discharging"]);
                    charge += Math.Max(0, AsDouble(mo["ChargeRate"]));
                    discharge += Math.Max(0, AsDouble(mo["DischargeRate"]));
                    double mv = AsDouble(mo["Voltage"]);
                    if (mv > 0) { voltage += mv; voltageCount++; }
                }
            }

            if (!any && !found)
                return new BatteryReading { HasBattery = false };

            if (!any)
                return new BatteryReading
                {
                    HasBattery = true,
                    Percent = percent,
                    Error = "Drivrutinen visar inga live-värden (BatteryStatus saknas)."
                };

            return new BatteryReading
            {
                HasBattery = true,
                PowerOnline = online,
                Charging = charging,
                Discharging = discharging,
                ChargeW = charge / 1000.0,
                DischargeW = discharge / 1000.0,
                VoltageV = voltageCount > 0 ? voltage / voltageCount / 1000.0 : null,
                Percent = percent
            };
        }
        catch (ManagementException ex) when (ex.ErrorCode == ManagementStatus.AccessDenied)
        {
            return new BatteryReading
            {
                HasBattery = found,
                Percent = percent,
                Error = "Windows nekade åtkomst till live-värdena. Starta WinKey som administratör och försök igen."
            };
        }
        catch (Exception ex)
        {
            if (!found) return new BatteryReading { HasBattery = false };
            return new BatteryReading { HasBattery = true, Percent = percent, Error = "Kunde inte läsa batteriet: " + ex.Message };
        }
    }

    private static bool AsBool(object? v) => v is bool b && b;

    private static double AsDouble(object? v)
    {
        try { return v is null ? 0 : Convert.ToDouble(v); }
        catch { return 0; }
    }
}
