namespace BayrakAvi;

/// <summary>
/// Tek bir oyuncunun oynadığı turun kuralları ve puan hesabı.
/// Arayüzden bağımsızdır; sadece "hangi kutu açıldı, tahmin ne" bilgisini tutar.
/// </summary>
public class Oyun
{
    public const int KutuSayisi = 4;
    public const int TahminPuani = 50;
    static readonly int[] HakPuanlari = [100, 75, 50, 25];   // 1., 2., 3. ve 4. hakta bulunca

    readonly int bayrakKutusu;                                // bayrağın saklandığı kutu (0-3)
    readonly bool[] acilanKutular = new bool[KutuSayisi];

    /// <param name="bayrakKutusu">Boş bırakılırsa bayrak rastgele bir kutuya saklanır.</param>
    public Oyun(int? bayrakKutusu = null) =>
        this.bayrakKutusu = bayrakKutusu ?? Random.Shared.Next(KutuSayisi);

    public int? Tahmin { get; private set; }                  // null = tahmin kullanılmadı
    public int Deneme { get; private set; }                   // şu ana kadar açılan kutu sayısı
    public bool Bitti { get; private set; }

    /// <summary>Tahmin sadece ilk kutu açılmadan önce seçilebilir.</summary>
    public bool TahminSecilebilir => Deneme == 0;

    public void TahminSec(int? kutu)
    {
        if (TahminSecilebilir) Tahmin = kutu;
    }

    /// <returns>true: bayrak bulundu, false: kutu boş, null: kutu zaten açık ya da oyun bitti.</returns>
    public bool? KutuAc(int kutu)
    {
        if (Bitti || acilanKutular[kutu]) return null;

        acilanKutular[kutu] = true;
        Deneme++;
        Bitti = kutu == bayrakKutusu;
        return Bitti;
    }

    public int HakPuani => HakPuanlari[Deneme - 1];

    public int TahminBonusu => Tahmin is null ? 0
        : Tahmin == bayrakKutusu ? TahminPuani : -TahminPuani;

    public int Puan => HakPuani + TahminBonusu;
}

/// <summary>Sonuçlar listesindeki bir satır.</summary>
public record SonucKaydi(int Sira, string Ad, int Puan, string Detay);
