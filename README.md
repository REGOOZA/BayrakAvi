# 🚩 Bayrak Avı — BIL205 Dönem Ödevi (.NET MAUI)

4 kutudan birinin altına rastgele bir bayrak saklanır. Oyuncu bayrağı mümkün olan en az denemede bulmaya çalışır.

## Kurallar
| Bulduğu hak | Puan |
|---|---|
| 1. hak | 100 |
| 2. hak | 75 |
| 3. hak | 50 |
| 4. hak | 25 |

- **Tahmin (isteğe bağlı):** İlk kutu açılmadan önce alttaki 1–4 butonlarından biri seçilir. Doğruysa **+50**, yanlışsa **−50**.
  Örnek: tahmin doğru + 1. hakta buldu = 150 p. Tahmin yanlış + 2. hakta buldu = 75 − 50 = 25 p.
- **BAŞLA:** Yazılan isimle yeni bir tur başlatır.
- **Sıfırla:** Sonuç listesini ve oyunu temizler.
- **Sonuçlar:** Sıfırla'dan bu yana oynayan herkesin adını, puanını ve nasıl bulduğunu listeler.

## Çalıştırma
Gerekenler: Visual Studio 2022 (17.8+) ve **.NET Multi-platform App UI development** iş yükü (.NET 8).

> .NET 9 sürümü `net9` dalında: `git checkout net9`

1. `BayrakAvi.sln` dosyasını Visual Studio ile aç.
2. Üstteki çalıştırma hedefini **Windows Machine** yap.
3. ▶ ile çalıştır.

Komut satırından (Windows):
```
dotnet build BayrakAvi/BayrakAvi.csproj -f net8.0-windows10.0.19041.0
dotnet run --project BayrakAvi/BayrakAvi.csproj -f net8.0-windows10.0.19041.0
```

## Dosyalar
- `BayrakAvi/Oyun.cs` — Oyun kuralları ve puan hesabı (arayüzden bağımsız).
- `BayrakAvi/MainPage.xaml` — Ekran tasarımı.
- `BayrakAvi/MainPage.xaml.cs` — Butonların olayları ve ekranın güncellenmesi.
