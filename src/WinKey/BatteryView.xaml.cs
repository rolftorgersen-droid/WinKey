using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WinKey.Services;

namespace WinKey;

/// <summary>Sidan "Batteri & ström": livevärden, livegraf och batterirapport.</summary>
public partial class BatteryView : UserControl
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan GraphWindow = TimeSpan.FromMinutes(5);

    private static readonly Brush ChargeBrush = Frozen(Color.FromRgb(0x4C, 0xAF, 0x50));
    private static readonly Brush DischargeBrush = Frozen(Color.FromRgb(0xFF, 0x98, 0x00));
    private static readonly Brush GridBrush = Frozen(Color.FromRgb(0x2E, 0x34, 0x40));
    private static readonly Brush LabelBrush = Frozen(Color.FromRgb(0x6B, 0x74, 0x84));

    private readonly DispatcherTimer _timer = new() { Interval = Interval };
    private readonly List<(DateTime Time, double Charge, double Discharge)> _samples = [];
    private bool _busy;

    public BatteryView()
    {
        InitializeComponent();
        _timer.Tick += async (_, _) => await PollAsync();
    }

    /// <summary>Startar mätningen (anropas när sidan visas).</summary>
    public void Start()
    {
        if (_timer.IsEnabled) return;
        _timer.Start();
        _ = PollAsync();
    }

    /// <summary>Stoppar mätningen (sidan dold eller fönstret i systemfältet).</summary>
    public void Stop() => _timer.Stop();

    private async Task PollAsync()
    {
        if (_busy) return;
        _busy = true;
        try
        {
            // WMI kan ta en stund – läs på en bakgrundstråd så att fönstret inte hackar.
            var reading = await Task.Run(() => BatteryService.Read());
            Show(reading);
        }
        catch (Exception ex)
        {
            ErrorText.Text = "Kunde inte läsa batteriet: " + ex.Message;
            ErrorText.Visibility = Visibility.Visible;
        }
        finally
        {
            _busy = false;
        }
    }

    private void Show(BatteryReading r)
    {
        NoBatteryPanel.Visibility = r.HasBattery ? Visibility.Collapsed : Visibility.Visible;
        BatteryContent.Visibility = r.HasBattery ? Visibility.Visible : Visibility.Collapsed;
        if (!r.HasBattery)
        {
            _timer.Stop(); // ingen idé att fråga igen varannan sekund
            return;
        }

        OnlineValue.Text = r.PowerOnline switch { true => "Ja", false => "Nej", null => "–" };
        StateText.Text = r.Charging ? "Laddar"
            : r.Discharging ? "Går på batteri"
            : r.PowerOnline == true ? "Laddar inte just nu (fullt eller vilar)"
            : "";

        if (r.Percent is int p)
        {
            PercentValue.Text = $"{p} %";
            PercentFill.Width = new GridLength(p, GridUnitType.Star);
            PercentRest.Width = new GridLength(100 - p, GridUnitType.Star);
            PercentBar.Background = p <= 20 ? Frozen(Color.FromRgb(0xF4, 0x43, 0x36)) : ChargeBrush;
        }
        else
        {
            PercentValue.Text = "–";
        }

        ChargeValue.Text = r.ChargeW is double c ? $"{c:0.0} W" : "–";
        DischargeValue.Text = r.DischargeW is double d ? $"{d:0.0} W" : "–";
        VoltageValue.Text = r.VoltageV is double v ? $"{v:0.00} V" : "–";

        ErrorText.Text = r.Error ?? "";
        ErrorText.Visibility = r.Error is null ? Visibility.Collapsed : Visibility.Visible;

        if (r.ChargeW is not null || r.DischargeW is not null)
        {
            var now = DateTime.Now;
            _samples.Add((now, r.ChargeW ?? 0, r.DischargeW ?? 0));
            _samples.RemoveAll(s => now - s.Time > GraphWindow);
        }
        DrawGraph();
    }

    // ─────────────────────────── Livegraf ───────────────────────────

    private void Graph_SizeChanged(object sender, SizeChangedEventArgs e) => DrawGraph();

    private void DrawGraph()
    {
        Graph.Children.Clear();
        double w = Graph.ActualWidth, h = Graph.ActualHeight;
        if (w < 80 || h < 40) return;

        const double left = 44, bottom = 18, top = 6;
        double plotW = w - left - 4, plotH = h - bottom - top;

        // Skala: minst 5 W, avrundad uppåt till jämna steg.
        double max = _samples.Count == 0 ? 0 : _samples.Max(s => Math.Max(s.Charge, s.Discharge));
        double step = max <= 10 ? 2 : max <= 25 ? 5 : max <= 60 ? 10 : 20;
        double yMax = Math.Max(step * 2, Math.Ceiling(max * 1.15 / step) * step);

        // Rutnät och etiketter
        for (double y = 0; y <= yMax + 0.001; y += step)
        {
            double py = top + plotH - y / yMax * plotH;
            Graph.Children.Add(new Line { X1 = left, X2 = left + plotW, Y1 = py, Y2 = py, Stroke = GridBrush, StrokeThickness = 1 });
            var label = new TextBlock { Text = $"{y:0} W", FontSize = 11, Foreground = LabelBrush };
            Canvas.SetLeft(label, 0);
            Canvas.SetTop(label, py - 8);
            Graph.Children.Add(label);
        }
        foreach (var (text, frac) in new[] { ("−5 min", 0.0), ("−2,5 min", 0.5), ("nu", 1.0) })
        {
            var label = new TextBlock { Text = text, FontSize = 11, Foreground = LabelBrush };
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double x = left + frac * plotW - (frac >= 1 ? label.DesiredSize.Width : frac > 0 ? label.DesiredSize.Width / 2 : 0);
            Canvas.SetLeft(label, x);
            Canvas.SetTop(label, top + plotH + 2);
            Graph.Children.Add(label);
        }

        if (_samples.Count == 0) return;

        var now = DateTime.Now;
        var charge = new PointCollection();
        var discharge = new PointCollection();
        foreach (var s in _samples)
        {
            double x = left + (1 - (now - s.Time).TotalSeconds / GraphWindow.TotalSeconds) * plotW;
            charge.Add(new Point(x, top + plotH - s.Charge / yMax * plotH));
            discharge.Add(new Point(x, top + plotH - s.Discharge / yMax * plotH));
        }

        Graph.Children.Add(new Polyline { Points = discharge, Stroke = DischargeBrush, StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round });
        Graph.Children.Add(new Polyline { Points = charge, Stroke = ChargeBrush, StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round });

        // Punkt på senaste värdet
        if (_samples.Count == 1)
        {
            foreach (var (pt, brush) in new[] { (charge[0], ChargeBrush), (discharge[0], DischargeBrush) })
            {
                var dot = new Ellipse { Width = 6, Height = 6, Fill = brush };
                Canvas.SetLeft(dot, pt.X - 3);
                Canvas.SetTop(dot, pt.Y - 3);
                Graph.Children.Add(dot);
            }
        }
    }

    // ─────────────────────────── Batterirapport ───────────────────────────

    private async void Report_Click(object sender, RoutedEventArgs e)
    {
        string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "battery-report.html");
        ReportButton.IsEnabled = false;
        ReportStatus.Text = "Skapar batterirapporten …";
        try
        {
            var psi = new ProcessStartInfo("powercfg.exe", $"/batteryreport /output \"{path}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var process = Process.Start(psi) ?? throw new InvalidOperationException("powercfg kunde inte startas.");
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            await process.WaitForExitAsync(cts.Token);

            if (process.ExitCode != 0 || !System.IO.File.Exists(path))
            {
                string msg = ((await error) + " " + (await output)).Trim();
                ReportStatus.Text = "Rapporten kunde inte skapas" + (msg.Length > 0 ? ": " + msg : ".");
                return;
            }

            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            ReportStatus.Text = $"Rapporten öppnades i webbläsaren ({path}). Jämför \"Design capacity\" med \"Full charge capacity\" för att se batteriets hälsa.";
        }
        catch (OperationCanceledException)
        {
            ReportStatus.Text = "powercfg svarade inte inom en minut.";
        }
        catch (Exception ex)
        {
            ReportStatus.Text = "Rapporten kunde inte skapas: " + ex.Message;
        }
        finally
        {
            ReportButton.IsEnabled = true;
        }
    }

    private static Brush Frozen(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }
}
