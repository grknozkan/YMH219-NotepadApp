namespace YMH219.NotepadApp;

/// <summary>
/// Uygulamada saklanan tek bir notu temsil eder.
/// </summary>
public sealed class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public DateTimeOffset OlusturulmaTarihi { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset DuzenlenmeTarihi { get; set; } = DateTimeOffset.Now;

    public override string ToString() => Baslik;
}
