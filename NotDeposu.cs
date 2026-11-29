using System.Text.Json;

namespace YMH219.NotepadApp;

/// <summary>
/// Not listesini JSON dosyasından yükler ve dosyaya kaydeder.
/// </summary>
public sealed class NotDeposu
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string DosyaYolu { get; }

    public NotDeposu(string? dosyaYolu = null)
    {
        DosyaYolu = dosyaYolu ?? Environment.GetEnvironmentVariable("YMH219_NOTES_PATH") ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-NotepadApp",
            "notes.json");
    }

    public List<Not> Yukle()
    {
        if (!File.Exists(DosyaYolu))
        {
            return [];
        }

        using var dosya = new FileStream(DosyaYolu, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var okuyucu = new StreamReader(dosya);
        return JsonSerializer.Deserialize<List<Not>>(okuyucu.ReadToEnd(), JsonSecenekleri) ?? [];
    }

    public void Kaydet(IReadOnlyCollection<Not> notlar)
    {
        var klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrWhiteSpace(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        var geciciYol = DosyaYolu + ".tmp";
        try
        {
            using (var dosya = new FileStream(geciciYol, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var yazici = new StreamWriter(dosya))
            {
                yazici.Write(JsonSerializer.Serialize(notlar, JsonSecenekleri));
            }

            File.Move(geciciYol, DosyaYolu, overwrite: true);
        }
        finally
        {
            if (File.Exists(geciciYol))
            {
                File.Delete(geciciYol);
            }
        }
    }
}
