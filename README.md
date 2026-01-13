# CurrencyTracker – Döviz Takip Konsol Uygulaması

Bu proje, Türk Lirası (TRY) bazlı döviz kurlarını **Frankfurter FREE API** üzerinden çekip **hafızada (List<Currency>)** tutan ve
**LINQ** sorguları ile kullanıcıya konsol menüsü üzerinden işlemler sunan bir **C# Console** uygulamasıdır.

## ✅ Gereksinimler
- .NET SDK **8.0** (veya uyumlu sürüm)
- İnternet bağlantısı (API çağrısı için)

## ▶️ Çalıştırma
Proje klasöründe terminal açın:

```bash
dotnet restore
dotnet run
```

## 🌐 Kullanılan API
Zorunlu endpoint:
- `https://api.frankfurter.app/latest?from=TRY`

Uygulama açılışta bu endpoint'e istek atar ve `rates` verisini alır.

## 🧩 Proje Yapısı
```
CurrencyTracker/
  CurrencyTracker.csproj
  Program.cs
  Models/
    Currency.cs
    CurrencyResponse.cs
  Services/
    CurrencyApiClient.cs
  README.md
```

## 🧱 Zorunlu Model Sınıfları
- `CurrencyResponse`  
  - `Base` (JSON: `base`)
  - `Rates` (JSON: `rates` → `Dictionary<string, decimal>`)

- `Currency`
  - `Code`
  - `Rate`

> Not: JSON alanı `base` olduğu için `CurrencyResponse.Base` alanına `[JsonPropertyName("base")]` eklendi.

## 🧠 LINQ Kullanımı (Zorunlu)
Uygulamada aşağıdaki LINQ fonksiyonları **aktif olarak** kullanılmıştır:

- `Select` → tüm dövizleri listelerken ve görüntü modeline çevirirken  
- `Where` → koda göre arama + eşik değerden büyük olanları filtrelerken  
- `OrderBy / OrderByDescending` → değer bazlı sıralama yaparken  
- `Count, Max, Min, Average` → istatistiksel özet kısmında

## 🖥️ Konsol Menü İşlevleri
1. **Tüm dövizleri listele** (LINQ `Select`)
2. **Koda göre döviz ara** (LINQ `Where`, büyük/küçük harf duyarsız)
3. **Belirli bir değerden büyük dövizleri listele** (LINQ `Where`)
4. **Dövizleri değere göre sırala** (LINQ `OrderBy` / `OrderByDescending`)
5. **İstatistiksel özet göster** (LINQ `Count, Max, Min, Average`)
0. **Çıkış**

## 🛡️ Yasaklar / Uyum
- Hard-coded veri **yok** (tüm veriler API'den geliyor)
- LINQ'siz çözüm **yok**
- GUI **yok** (tamamen konsol)

## Notlar
- API çağrısı **HttpClient** ile ve **async/await** kullanılarak yapılır.
- Veri bir kez çekilir ve menü boyunca **hafızada** tutulur (`List<Currency>`).

