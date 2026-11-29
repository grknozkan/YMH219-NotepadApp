using System.Drawing;
using System.Text.Json;

namespace YMH219.NotepadApp;

public sealed class MainForm : Form
{
    private readonly NotDeposu _depo = new();
    private readonly List<Not> _notlar = [];
    private readonly ListBox _notListesi = new();
    private readonly TextBox _baslikKutusu = new();
    private readonly RichTextBox _icerikKutusu = new();
    private readonly Label _durumEtiketi = new();
    private readonly Label _tarihEtiketi = new();
    private readonly Button _yeniButonu = new();
    private readonly Button _kaydetButonu = new();
    private readonly Button _silButonu = new();
    private readonly Button _aktarButonu = new();
    private readonly TextBox _aramaKutusu = new();
    private bool _ekranYukleniyor;

    private static readonly Color Lacivert = Color.FromArgb(24, 35, 56);
    private static readonly Color Zemin = Color.FromArgb(246, 248, 251);
    private static readonly Color Vurgu = Color.FromArgb(48, 105, 190);

    public MainForm()
    {
        Text = "Not Defteri | YMH219";
        MinimumSize = new Size(900, 620);
        Size = new Size(1120, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Zemin;
        Font = new Font("Segoe UI", 10F);
        BuildLayout();
        LoadNotes();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Zemin,
            Padding = new Padding(18)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Lacivert, Padding = new Padding(18) };
        root.Controls.Add(sidebar, 0, 0);
        BuildSidebar(sidebar);

        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1,
            Padding = new Padding(28, 14, 10, 8),
            BackColor = Zemin
        };
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        root.Controls.Add(editor, 1, 0);

        var heading = new Panel { Dock = DockStyle.Fill };
        var mainTitle = new Label
        {
            Text = "Not defteri",
            Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold),
            ForeColor = Lacivert,
            AutoSize = true,
            Location = new Point(0, 0)
        };
        var subTitle = new Label
        {
            Text = "Fikirlerini kaydet, istediğin zaman geri dön.",
            ForeColor = Color.FromArgb(105, 117, 134),
            AutoSize = true,
            Location = new Point(2, 48)
        };
        heading.Controls.Add(mainTitle);
        heading.Controls.Add(subTitle);
        editor.Controls.Add(heading, 0, 0);

        var titlePanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 4, 0, 8) };
        titlePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        titlePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        titlePanel.Controls.Add(new Label { Text = "BAŞLIK", ForeColor = Color.FromArgb(95, 107, 123), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Fill }, 0, 0);
        StyleTextBox(_baslikKutusu);
        titlePanel.Controls.Add(_baslikKutusu, 0, 1);
        editor.Controls.Add(titlePanel, 0, 1);

        StyleTextBox(_icerikKutusu);
        _icerikKutusu.Multiline = true;
        _icerikKutusu.AcceptsTab = true;
        _icerikKutusu.ScrollBars = RichTextBoxScrollBars.Vertical;
        _icerikKutusu.Font = new Font("Segoe UI", 11F);
        _icerikKutusu.Margin = new Padding(0, 8, 0, 8);
        editor.Controls.Add(_icerikKutusu, 0, 2);

        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _durumEtiketi.Text = "Hazır";
        _durumEtiketi.ForeColor = Color.FromArgb(105, 117, 134);
        _durumEtiketi.Dock = DockStyle.Fill;
        _durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;
        _tarihEtiketi.Text = "";
        _tarihEtiketi.ForeColor = Color.FromArgb(105, 117, 134);
        _tarihEtiketi.Dock = DockStyle.Fill;
        _tarihEtiketi.TextAlign = ContentAlignment.MiddleRight;
        footer.Controls.Add(_durumEtiketi, 0, 0);
        footer.Controls.Add(_tarihEtiketi, 1, 0);
        editor.Controls.Add(footer, 0, 3);

        _notListesi.Dock = DockStyle.Fill;
        _notListesi.BorderStyle = BorderStyle.None;
        _notListesi.BackColor = Lacivert;
        _notListesi.ForeColor = Color.White;
        _notListesi.Font = new Font("Segoe UI", 10F);
        _notListesi.IntegralHeight = false;
        _notListesi.ItemHeight = 32;
        _notListesi.SelectedIndexChanged += (_, _) => ShowSelectedNote();
        _yeniButonu.Click += (_, _) => CreateNote();
        _kaydetButonu.Click += (_, _) => SaveCurrentNote();
        _silButonu.Click += (_, _) => DeleteCurrentNote();
        _aktarButonu.Click += (_, _) => ExportCurrentNote();
        _aramaKutusu.TextChanged += (_, _) => FilterNotes();
    }

    private void BuildSidebar(Panel sidebar)
    {
        var brand = new Label
        {
            Text = "✦  NOTLARIM",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 44,
            TextAlign = ContentAlignment.MiddleLeft
        };
        sidebar.Controls.Add(brand);

        var buttonRow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 148, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        ConfigureButton(_yeniButonu, "+   Yeni not", Color.White, Lacivert, 40);
        ConfigureButton(_kaydetButonu, "Kaydet", Vurgu, Color.White, 38);
        ConfigureButton(_silButonu, "Sil", Color.FromArgb(61, 75, 96), Color.White, 34);
        ConfigureButton(_aktarButonu, "Dışa aktar (.txt)", Color.FromArgb(61, 75, 96), Color.White, 34);
        _aktarButonu.Visible = false;
        buttonRow.Controls.Add(_yeniButonu);
        buttonRow.Controls.Add(_kaydetButonu);
        buttonRow.Controls.Add(_silButonu);
        buttonRow.Controls.Add(_aktarButonu);
        sidebar.Controls.Add(buttonRow);

        var searchPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(0, 8, 0, 8) };
        var searchLabel = new Label { Text = "NOTLAR", ForeColor = Color.FromArgb(178, 190, 208), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Dock = DockStyle.Top, Height = 24 };
        StyleTextBox(_aramaKutusu);
        _aramaKutusu.PlaceholderText = "Ara...";
        _aramaKutusu.Dock = DockStyle.Top;
        searchPanel.Controls.Add(_aramaKutusu);
        searchPanel.Controls.Add(searchLabel);
        sidebar.Controls.Add(searchPanel);
        sidebar.Controls.Add(_notListesi);
        _notListesi.BringToFront();
    }

    private static void ConfigureButton(Button button, string text, Color backColor, Color foreColor, int height)
    {
        button.Text = text;
        button.Width = 250;
        button.Height = height;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        button.Margin = new Padding(0, 4, 0, 4);
        button.Cursor = Cursors.Hand;
    }

    private static void StyleTextBox(TextBoxBase control)
    {
        control.Dock = DockStyle.Fill;
        control.BackColor = Color.White;
        control.ForeColor = Lacivert;
        control.BorderStyle = BorderStyle.FixedSingle;
    }

    private void LoadNotes()
    {
        try
        {
            _notlar.AddRange(_depo.Yukle());
            var sonNot = _notlar.OrderByDescending(not => not.DuzenlenmeTarihi).FirstOrDefault();
            RefreshNoteList(sonNot?.Id);
            _durumEtiketi.Text = _notlar.Count == 0 ? "Henüz not yok. Yeni bir not oluştur." : $"{_notlar.Count} not yüklendi.";
        }
        catch (JsonException)
        {
            _durumEtiketi.Text = "Not dosyası okunamadı.";
            MessageBox.Show("Kaydedilen not dosyası bozuk veya geçersiz. Dosyayı düzeltip yeniden deneyin.", "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (IOException ex)
        {
            ShowStorageError("Notlar yüklenemedi", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowStorageError("Not dosyasına erişilemiyor", ex);
        }
    }

    private void RefreshNoteList(Guid? selectedId = null)
    {
        _ekranYukleniyor = true;
        _notListesi.BeginUpdate();
        _notListesi.Items.Clear();
        var arama = _aramaKutusu.Text.Trim();
        var eslesenler = _notlar.Where(not =>
                string.IsNullOrEmpty(arama) ||
                not.Baslik.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                not.Icerik.Contains(arama, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(not => not.DuzenlenmeTarihi)
            .ToList();
        foreach (var not in eslesenler)
        {
            _notListesi.Items.Add(not);
            if (not.Id == selectedId)
            {
                _notListesi.SelectedItem = not;
            }
        }

        _notListesi.EndUpdate();
        _ekranYukleniyor = false;
        if (_notListesi.SelectedItem is null)
        {
            ClearEditor();
        }
        else
        {
            ShowSelectedNote();
        }
    }

    private void FilterNotes()
    {
        var selected = _notListesi.SelectedItem as Not;
        var selectedId = selected?.Id;
        var taslakBaslik = _baslikKutusu.Text;
        var taslakIcerik = _icerikKutusu.Text;
        RefreshNoteList(selectedId);
        if (selectedId is not null && _notListesi.SelectedItem is Not seciliNot && seciliNot.Id == selectedId)
        {
            _baslikKutusu.Text = taslakBaslik;
            _icerikKutusu.Text = taslakIcerik;
        }
        var count = _notListesi.Items.Count;
        _durumEtiketi.Text = string.IsNullOrWhiteSpace(_aramaKutusu.Text)
            ? $"{count} not listeleniyor."
            : $"Arama sonucu: {count} not.";
    }

    private void ShowSelectedNote()
    {
        if (_ekranYukleniyor || _notListesi.SelectedItem is not Not not)
        {
            return;
        }

        _baslikKutusu.Text = not.Baslik;
        _icerikKutusu.Text = not.Icerik;
        _tarihEtiketi.Text = $"Düzenlendi: {not.DuzenlenmeTarihi.LocalDateTime:dd.MM.yyyy HH:mm}";
        _aktarButonu.Visible = true;
        _durumEtiketi.Text = "Not seçildi.";
    }

    private void ClearEditor()
    {
        _baslikKutusu.Clear();
        _icerikKutusu.Clear();
        _tarihEtiketi.Text = string.Empty;
        _aktarButonu.Visible = false;
        _baslikKutusu.Focus();
    }

    private void CreateNote()
    {
        var now = DateTimeOffset.Now;
        var not = new Not
        {
            Baslik = "Yeni not",
            Icerik = string.Empty,
            OlusturulmaTarihi = now,
            DuzenlenmeTarihi = now
        };
        _notlar.Add(not);
        if (TrySaveAll())
        {
            RefreshNoteList(not.Id);
            _baslikKutusu.SelectAll();
            _baslikKutusu.Focus();
            _durumEtiketi.Text = "Yeni not oluşturuldu.";
        }
        else
        {
            _notlar.Remove(not);
        }
    }

    private void SaveCurrentNote()
    {
        if (_notListesi.SelectedItem is not Not not)
        {
            MessageBox.Show("Önce bir not seçin veya yeni bir not oluşturun.", "Not seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var baslik = _baslikKutusu.Text.Trim();
        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show("Not başlığı boş bırakılamaz.", "Eksik başlık", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _baslikKutusu.Focus();
            return;
        }

        var oncekiBaslik = not.Baslik;
        var oncekiIcerik = not.Icerik;
        var oncekiTarih = not.DuzenlenmeTarihi;
        not.Baslik = baslik;
        not.Icerik = _icerikKutusu.Text;
        not.DuzenlenmeTarihi = DateTimeOffset.Now;
        if (TrySaveAll())
        {
            RefreshNoteList(not.Id);
            _durumEtiketi.Text = "Not kaydedildi.";
        }
        else
        {
            not.Baslik = oncekiBaslik;
            not.Icerik = oncekiIcerik;
            not.DuzenlenmeTarihi = oncekiTarih;
        }
    }

    private void DeleteCurrentNote()
    {
        if (_notListesi.SelectedItem is not Not not)
        {
            return;
        }

        var result = MessageBox.Show($"‘{not.Baslik}’ notunu silmek istiyor musunuz?", "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            return;
        }

        var oncekiSira = _notlar.IndexOf(not);
        _notlar.Remove(not);
        if (TrySaveAll())
        {
            RefreshNoteList();
            _durumEtiketi.Text = "Not silindi.";
        }
        else if (oncekiSira >= 0)
        {
            _notlar.Insert(Math.Min(oncekiSira, _notlar.Count), not);
        }
    }

    private void ExportCurrentNote()
    {
        if (_notListesi.SelectedItem is not Not not)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = SafeFileName(not.Baslik) + ".txt",
            Title = "Notu metin dosyası olarak dışa aktar"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var writer = new StreamWriter(dialog.FileName, append: false, System.Text.Encoding.UTF8);
            writer.WriteLine(not.Baslik);
            writer.WriteLine(new string('-', Math.Clamp(not.Baslik.Length, 3, 60)));
            writer.WriteLine(not.Icerik);
            writer.WriteLine();
            writer.WriteLine($"Oluşturuldu: {not.OlusturulmaTarihi.LocalDateTime:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Düzenlendi: {not.DuzenlenmeTarihi.LocalDateTime:dd.MM.yyyy HH:mm}");
            _durumEtiketi.Text = "Not .txt dosyasına aktarıldı.";
        }
        catch (IOException ex)
        {
            ShowStorageError("Dışa aktarma başarısız", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowStorageError("Dosya kaydedilemiyor", ex);
        }
    }

    private bool TrySaveAll()
    {
        try
        {
            _depo.Kaydet(_notlar);
            return true;
        }
        catch (IOException ex)
        {
            ShowStorageError("Notlar kaydedilemedi", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowStorageError("Not dosyasına yazılamıyor", ex);
        }

        return false;
    }

    private static string SafeFileName(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(value.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(safe) ? "Not" : safe;
    }

    private void ShowStorageError(string title, Exception exception)
    {
        _durumEtiketi.Text = title + ".";
        MessageBox.Show($"{title}.\n{exception.Message}\n\nDosya: {_depo.DosyaYolu}", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
