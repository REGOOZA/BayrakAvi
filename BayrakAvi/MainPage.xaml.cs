namespace BayrakAvi;

public partial class MainPage : ContentPage
{
    int[] puanlar = { 100, 75, 50, 25 };        // 1., 2., 3. ve 4. hakta bulunca
    List<string> sonuclar = new();              // Sıfırla'dan beri oynayanlar
    Button[] kutular, tahminler;

    string oyuncu = "";
    int bayrak;                                 // bayrağın saklandığı kutu (0-3)
    int tahmin;                                 // seçilen tahmin, -1 = tahmin yok
    int deneme;                                 // kaç kutu açıldı
    bool oyunDevam = false;

    public MainPage()
    {
        InitializeComponent();
        kutular = new[] { Kutu1, Kutu2, Kutu3, Kutu4 };
        tahminler = new[] { Tahmin1, Tahmin2, Tahmin3, Tahmin4 };
        EkraniTemizle();
    }

    void Basla_Clicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AdKutusu.Text))
        {
            DurumYazisi.Text = "Önce oynayan kişinin adını yaz.";
            return;
        }

        EkraniTemizle();
        oyuncu = AdKutusu.Text.Trim();
        bayrak = Random.Shared.Next(4);
        oyunDevam = true;
        OyuncuYazisi.Text = "Oyuncu: " + oyuncu;
        DurumYazisi.Text = $"Hadi {oyuncu}! İstersen önce tahminini seç, sonra bir kutu aç.";
    }

    void Tahmin_Clicked(object? sender, EventArgs e)
    {
        if (!oyunDevam || deneme > 0) return;   // tahmin sadece ilk kutudan önce yapılır

        int secilen = Array.IndexOf(tahminler, (Button)sender!);
        tahmin = secilen == tahmin ? -1 : secilen;   // aynı butona tekrar basınca iptal
        TahminleriBoya();
    }

    void Kutu_Clicked(object? sender, EventArgs e)
    {
        var kutu = (Button)sender!;
        if (!oyunDevam || kutu.Text != "?") return;  // oyun yok ya da kutu zaten açık

        deneme++;
        HakYazisi.Text = $"Hak: {deneme}/4";

        if (Array.IndexOf(kutular, kutu) != bayrak)
        {
            kutu.Text = "✖";
            kutu.BackgroundColor = Color.FromArgb("#2B2B45");
            DurumYazisi.Text = $"Bayrak burada değil! Kalan hak: {4 - deneme}";
            return;
        }

        kutu.Text = "🚩";
        kutu.BackgroundColor = Color.FromArgb("#FDCB6E");
        oyunDevam = false;

        int puan = puanlar[deneme - 1];
        if (tahmin == bayrak) puan += 50;
        else if (tahmin != -1) puan -= 50;

        sonuclar.Add($"{oyuncu}: {puan} p");
        SonucYazisi.Text = string.Join("\n", sonuclar);
        DurumYazisi.Text = $"🎉 Tebrikler {oyuncu}! {deneme}. hakta buldun, puanın: {puan}";
        AdKutusu.Text = "";
    }

    void Sifirla_Clicked(object? sender, EventArgs e)
    {
        sonuclar.Clear();
        SonucYazisi.Text = "Henüz kimse oynamadı.";
        AdKutusu.Text = "";
        EkraniTemizle();
    }

    void Sonuclar_Clicked(object? sender, EventArgs e)
    {
        SonucPaneli.IsVisible = !SonucPaneli.IsVisible;
    }

    void EkraniTemizle()
    {
        oyunDevam = false;
        tahmin = -1;
        deneme = 0;

        foreach (var kutu in kutular)
        {
            kutu.Text = "?";
            kutu.BackgroundColor = Color.FromArgb("#6C5CE7");
        }
        TahminleriBoya();
        OyuncuYazisi.Text = "Oyuncu: -";
        HakYazisi.Text = "Hak: 0/4";
        DurumYazisi.Text = "Başlamak için adını yazıp BAŞLA'ya bas.";
    }

    void TahminleriBoya()
    {
        for (int i = 0; i < 4; i++)
            tahminler[i].BackgroundColor = Color.FromArgb(i == tahmin ? "#E17055" : "#3D3570");
    }
}
