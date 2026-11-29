# YMH219-NotepadApp

Notları JSON dosyasında saklayan, açılışta geri yükleyen ve seçilen notu `.txt` olarak dışa aktarabilen bir Windows Forms not defteri uygulaması.

## Teknoloji

- C# ve .NET 10
- Windows Forms
- `System.Text.Json` ve `System.IO`
- Ek NuGet paketi kullanılmamıştır.

## Özellikler

- Not oluşturma, seçme, düzenleme ve silme
- Başlık ve içerikte arama
- Notların JSON dosyasına kaydedilmesi ve uygulama açılırken yüklenmesi
- Seçili notu başlık, içerik ve tarihlerle `.txt` biçiminde dışa aktarma
- Boş başlık, bozuk JSON ve dosya erişim hataları için kullanıcı geri bildirimi
- Oluşturulma ve son düzenlenme tarihlerinin tutulması

## Kurulum ve çalıştırma

1. Windows'ta Visual Studio'yu açın ve **.NET masaüstü geliştirme** iş yükünün kurulu olduğundan emin olun.
2. Depodaki `YMH219.NotepadApp.csproj` dosyasını Visual Studio ile açın.
3. .NET 10 SDK'yı kullanarak projeyi derleyin ve çalıştırın.

Komut satırından:

```powershell
dotnet restore
dotnet run
```

Notlar, çalıştırılan uygulamanın klasöründeki `notes.json` dosyasında saklanır. Bu dosya ve derleme çıktıları Git'e eklenmez.

## Ekran görüntüleri

### Boş not defteri

![Boş not defteri görünümü](screenshots/01-empty-notebook.jpg)

### Kaydedilmiş bir not

![Seçilmiş ve kaydedilmiş not görünümü](screenshots/02-saved-note.jpg)

## Bilinen sınırlamalar

- Uygulama Windows ve Windows Forms içindir.
- Not dosyası aynı bilgisayardaki uygulama klasöründe tutulur; bulut eşitleme ve otomatik yedekleme yoktur.
- Öğrenci bilgileri teslim föyünde belirtildiği için burada yer alır.

## Öğrenci

- **Ad soyad:** Gürkan Özkan
- **Öğrenci numarası:** 250542023
