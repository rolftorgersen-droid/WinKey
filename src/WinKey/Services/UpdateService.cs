using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

namespace WinKey.Services;

/// <summary>Innehållet i https://rolfit.se/program/winkey/version.json (skapas av bygget).</summary>
public sealed class UpdateInfo
{
    public string Version { get; set; } = "";
    public string Url { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Page { get; set; } = "";
    public string Date { get; set; } = "";
    public string Sha256 { get; set; } = "";
}

/// <summary>Söker efter, laddar ner och kontrollerar nya versioner från rolfit.se.</summary>
public static class UpdateService
{
    public const string PageUrl = "https://rolfit.se/program/winkey/";
    private const string VersionUrl = PageUrl + "version.json";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd($"WinKey/{AppInfo.Version}");
        return c;
    }

    /// <summary>Hämtar senaste versionen. Kastar vid nätverksfel.</summary>
    public static async Task<UpdateInfo> GetLatestAsync(CancellationToken ct = default)
    {
        // Tidsstämpeln gör att ingen cache ger en gammal fil.
        string json = await Http.GetStringAsync($"{VersionUrl}?t={DateTime.UtcNow.Ticks}", ct);
        var info = JsonSerializer.Deserialize<UpdateInfo>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (info is null || string.IsNullOrWhiteSpace(info.Version))
            throw new InvalidDataException("Versionsfilen på rolfit.se gick inte att läsa.");
        return info;
    }

    /// <summary>True om remote är en högre version än den som körs.</summary>
    public static bool IsNewer(string remote, string local)
        => System.Version.TryParse(Clean(remote), out var r) &&
           System.Version.TryParse(Clean(local), out var l) && r > l;

    private static string Clean(string v)
    {
        v = v.Trim().TrimStart('v', 'V');
        int i = v.IndexOfAny(new[] { '-', '+', ' ' });
        return i >= 0 ? v[..i] : v;
    }

    /// <summary>Laddar ner installationsfilen till %TEMP% och kontrollerar SHA-256. Returnerar sökvägen.</summary>
    public static async Task<string> DownloadAsync(UpdateInfo info, IProgress<int>? progress, CancellationToken ct = default)
    {
        if (!Uri.TryCreate(info.Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidDataException("Nedladdningsadressen i versionsfilen är ogiltig.");

        string file = Path.Combine(Path.GetTempPath(), Path.GetFileName(uri.LocalPath));

        using (var response = await Http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            response.EnsureSuccessStatusCode();
            long? total = response.Content.Headers.ContentLength;
            await using var input = await response.Content.ReadAsStreamAsync(ct);
            await using var output = File.Create(file);
            var buffer = new byte[81920];
            long done = 0;
            int read, lastPercent = -1;
            while ((read = await input.ReadAsync(buffer, ct)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                if (total > 0)
                {
                    int percent = (int)(done * 100 / total.Value);
                    if (percent != lastPercent) { lastPercent = percent; progress?.Report(percent); }
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(info.Sha256))
        {
            await using var stream = File.OpenRead(file);
            string hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, ct));
            if (!hash.Equals(info.Sha256.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                stream.Close();
                try { File.Delete(file); } catch { }
                throw new InvalidDataException("Den nedladdade filen stämmer inte med kontrollsumman. Den har tagits bort – försök igen senare.");
            }
        }
        return file;
    }

    /// <summary>CHANGELOG.md som är inbäddad i programmet (versionshistoriken).</summary>
    public static string ReadEmbeddedChangelog()
    {
        try
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CHANGELOG.md");
            if (stream is null) return "";
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        catch { return ""; }
    }

    /// <summary>Gör om CHANGELOG-markdown till läsbar text.</summary>
    public static string ChangelogToText(string md)
    {
        var lines = new List<string>();
        bool started = false;
        foreach (var raw in md.Replace("\r", "").Split('\n'))
        {
            string line = raw.TrimEnd();
            if (line.StartsWith("## ")) { started = true; if (lines.Count > 0) lines.Add(""); lines.Add("Version " + line[3..]); continue; }
            if (!started) continue; // hoppa över rubriken överst
            if (line.StartsWith("### ")) { lines.Add(line[4..] + ":"); continue; }
            line = line.Replace("**", "").Replace("`", "");
            if (line.StartsWith("- ")) line = "  • " + line[2..];
            else if (line.StartsWith("  - ")) line = "      – " + line[4..];
            if (line.Length > 0) lines.Add(line);
        }
        return string.Join("\n", lines).Trim();
    }
}
