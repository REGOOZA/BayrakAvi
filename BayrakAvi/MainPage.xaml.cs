using System.Collections.ObjectModel;

namespace BayrakAvi;

public partial class MainPage : ContentPage
{
    static readonly Color KutuRengi = Color.FromArgb("#6C5CE7");
    static readonly Color BosKutuRengi = Color.FromArgb("#2B2B45");
    static readonly Color BayrakRengi = Color.FromArgb("#FDCB6E");
    static readonly Color TahminRengi = Color.FromArgb("#3D3570");
    static readonly Color KoyuYazi = Color.FromArgb("#2D2463");

    readonly Button[] kutular;
    readonly Button[] tahminButonlari;
    readonly ObservableCollection<SonucKaydi> sonuclar = [];   // Sıfırla'dan beri oynayanlar

    Oyun? oyun;          // null = henüz BAŞLA'ya basılmadı
    string oyuncu = "";

    public MainPage()
    {
        InitializeComponent();
        kutular = [Kutu1, Kutu2, Kutu3, Kutu4];
        tahminButonlari = [Tahmin1, Tahmin2, Tahmin3, Tahmin4];
        BindableLayout.SetItemsSource(SonucListesi, sonuclar);
        TahtayiTemizle();
        Durum("Başlamak için adını yazıp BAŞLA'ya bas.");
    }

    // ---------- Buton olayları ----------

    void Basla_Clicked(object? sender, EventArgs e)
    {
        oyuncu = AdKutusu.Text?.Trim() ?? "";
        if (oyuncu.Length == 0)
        {
            Durum("⚠ Önce oynayan kişinin adını yaz.");
            AdKutusu.Focus();
            return;
        }

        oyun = new Oyun();
        TahtayiTemizle();
        Durum($"Hadi {oyuncu}! İstersen önce tahminini seç, sonra bir kutu aç.");
    }

    void Tahmin_Clicked(object? sender, EventArgs e)
    {
        if (oyun is null || !oyun.TahminSecilebilir) return;

        int secilen = Array.IndexOf(tahminButonlari, sender);
        oyun.TahminSec(oyun.Tahmin == secilen ? null : secilen);   // aynı tahmine tekrar basmak iptal eder
        TahminleriBoya();
    }

    void Kutu_Clicked(object? sender, EventArgs e)
    {
        if (oyun is null)
        {
            Durum("⚠ Önce adını yazıp BAŞLA'ya bas.");
            return;
        }

        var kutu = (Button)sender!;
        bool? bulundu = oyun.KutuAc(Array.IndexOf(kutular, kutu));
        if (bulundu is null) return;                 // zaten açık kutu ya da bitmiş oyun

        TahminleriBoya();                            // ilk kutudan sonra tahmin kilitlenir
        BilgiyiGuncelle();

        if (bulundu == true)
        {
            KutuyuBoya(kutu, "🚩", BayrakRengi);
            OyunuBitir();
        }
        else
        {
            KutuyuBoya(kutu, "✖", BosKutuRengi);
            Durum($"Bayrak burada değil! Kalan hak: {Oyun.KutuSayisi - oyun.Deneme}");
        }
    }

    async void Sifirla_Clicked(object? sender, EventArgs e)
    {
        if (sonuclar.Count > 0 &&
            !await DisplayAlert("Sıfırla", "Tüm sonuçlar silinsin mi?", "Evet", "Hayır"))
            return;

        sonuclar.Clear();
        oyun = null;
        AdKutusu.Text = "";
        TahtayiTemizle();
        Durum("Sıfırlandı. Yeni oyuncu adını yazıp BAŞLA'ya basabilir.");
    }

    async void Sonuclar_Clicked(object? sender, EventArgs e)
    {
        SonucPaneli.IsVisible = !SonucPaneli.IsVisible;
        SonuclarButonu.Text = SonucPaneli.IsVisible ? "Sonuçları Gizle" : "📋 Sonuçlar";
        if (SonucPaneli.IsVisible)
            await Kaydirici.ScrollToAsync(SonucPaneli, ScrollToPosition.End, true);
    }

    // ---------- Yardımcılar ----------

    void OyunuBitir()
    {
        string tahminNotu = oyun!.Tahmin is null ? "tahmin yok"
            : oyun.TahminBonusu > 0 ? $"tahmin doğru (+{Oyun.TahminPuani})"
            : $"tahmin yanlış (−{Oyun.TahminPuani})";
        string detay = $"{oyun.Deneme}. hakta buldu (+{oyun.HakPuani}), {tahminNotu}";

        sonuclar.Add(new SonucKaydi(sonuclar.Count + 1, oyuncu, oyun.Puan, detay));
        Durum($"🎉 Tebrikler {oyuncu}! {detay} → {oyun.Puan} puan.\nSıradaki oyuncu adını yazıp BAŞLA'ya basabilir.");
        AdKutusu.Text = "";
    }

    void TahtayiTemizle()
    {
        foreach (var kutu in kutular)
            KutuyuBoya(kutu, "?", KutuRengi);
        TahminleriBoya();
        BilgiyiGuncelle();
    }

    void TahminleriBoya()
    {
        for (int i = 0; i < tahminButonlari.Length; i++)
        {
            bool secili = oyun?.Tahmin == i;
            tahminButonlari[i].BackgroundColor = secili ? BayrakRengi : TahminRengi;
            tahminButonlari[i].TextColor = secili ? KoyuYazi : Colors.White;
            tahminButonlari[i].Opacity = oyun?.TahminSecilebilir == true ? 1 : 0.5;
        }
    }

    void BilgiyiGuncelle()
    {
        OyuncuYazisi.Text = oyun is null ? "Oyuncu: —" : $"Oyuncu: {oyuncu}";
        HakYazisi.Text = $"Hak: {oyun?.Deneme ?? 0}/{Oyun.KutuSayisi}";
    }

    static void KutuyuBoya(Button kutu, string yazi, Color renk)
    {
        kutu.Text = yazi;
        kutu.BackgroundColor = renk;
        kutu.TextColor = renk == BayrakRengi ? KoyuYazi : Colors.White;
    }

    void Durum(string mesaj) => DurumYazisi.Text = mesaj;
}
