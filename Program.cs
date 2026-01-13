using CurrencyTracker.Models;
using CurrencyTracker.Services;

namespace CurrencyTracker;

internal class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var api = new CurrencyApiClient("https://api.frankfurter.app/latest?from=TRY");
        List<Currency> currencies;

        try
        {
            currencies = await api.FetchCurrenciesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Döviz verileri alınamadı.");
            Console.WriteLine($"Hata: {ex.Message}");
            Console.WriteLine("İnternet bağlantınızı kontrol edip tekrar deneyin.");
            return;
        }

        // Menü döngüsü
        while (true)
        {
            PrintMenu();

            Console.Write("Seçiminiz: ");
            var choice = Console.ReadLine()?.Trim();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ListAll(currencies);
                    break;

                case "2":
                    SearchByCode(currencies);
                    break;

                case "3":
                    ListGreaterThan(currencies);
                    break;

                case "4":
                    SortByRate(currencies);
                    break;

                case "5":
                    ShowStatistics(currencies);
                    break;

                case "0":
                    Console.WriteLine("👋 Çıkış yapılıyor...");
                    return;

                default:
                    Console.WriteLine("⚠️ Geçersiz seçim. Lütfen tekrar deneyin.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Devam etmek için ENTER...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("===== CurrencyTracker =====");
        Console.WriteLine("1. Tüm dövizleri listele");
        Console.WriteLine("2. Koda göre döviz ara");
        Console.WriteLine("3. Belirli bir değerden büyük dövizleri listele");
        Console.WriteLine("4. Dövizleri değere göre sırala");
        Console.WriteLine("5. İstatistiksel özet göster");
        Console.WriteLine("0. Çıkış");
        Console.WriteLine();
    }

    // 1️⃣ Tüm Dövizleri Listele (LINQ Select)
    private static void ListAll(List<Currency> currencies)
    {
        var view = currencies
            .Select(c => new { c.Code, c.Rate }) // LINQ Select
            .OrderBy(c => c.Code)
            .ToList();

        PrintTable(view);
    }

    // 2️⃣ Koda Göre Döviz Ara (LINQ Where - case-insensitive)
    private static void SearchByCode(List<Currency> currencies)
    {
        Console.Write("Aranacak döviz kodu (ör. USD): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("⚠️ Kod boş olamaz.");
            return;
        }

        var code = input.ToUpperInvariant();

        var results = currencies
            .Where(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase)) // LINQ Where
            .Select(c => new { c.Code, c.Rate }) // LINQ Select
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine($"🔎 '{code}' koduna ait döviz bulunamadı.");
            return;
        }

        PrintTable(results);
    }

    // 3️⃣ Belirli Bir Değerden Büyük Dövizler (LINQ Where)
    private static void ListGreaterThan(List<Currency> currencies)
    {
        Console.Write("Eşik değer girin (ör. 0.50): ");
        var input = Console.ReadLine()?.Trim();

        if (!decimal.TryParse(input, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var threshold))
        {
            // TR klavye kullanıcıları için virgül desteği
            if (!decimal.TryParse(input, out threshold))
            {
                Console.WriteLine("⚠️ Geçerli bir sayı girin. Örn: 0.50");
                return;
            }
        }

        var results = currencies
            .Where(c => c.Rate > threshold) // LINQ Where
            .OrderByDescending(c => c.Rate)
            .Select(c => new { c.Code, c.Rate })
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine($"🔎 {threshold} değerinden büyük döviz bulunamadı.");
            return;
        }

        PrintTable(results);
    }

    // 4️⃣ Dövizleri Değere Göre Sırala (LINQ OrderBy / OrderByDescending)
    private static void SortByRate(List<Currency> currencies)
    {
        Console.Write("Sıralama (A=Artan / Z=Azalan): ");
        var order = Console.ReadLine()?.Trim().ToUpperInvariant();

        IEnumerable<Currency> sorted = order switch
        {
            "Z" => currencies.OrderByDescending(c => c.Rate), // LINQ OrderByDescending
            _ => currencies.OrderBy(c => c.Rate) // LINQ OrderBy
        };

        var view = sorted
            .Select(c => new { c.Code, c.Rate }) // LINQ Select
            .ToList();

        PrintTable(view);
    }

    // 5️⃣ İstatistiksel Özet (LINQ Count, Max, Min, Average)
    private static void ShowStatistics(List<Currency> currencies)
    {
        var count = currencies.Count(); // LINQ Count
        var maxRate = currencies.Max(c => c.Rate); // LINQ Max
        var minRate = currencies.Min(c => c.Rate); // LINQ Min
        var avgRate = currencies.Average(c => c.Rate); // LINQ Average

        var maxItems = currencies.Where(c => c.Rate == maxRate).Select(c => c.Code).ToList();
        var minItems = currencies.Where(c => c.Rate == minRate).Select(c => c.Code).ToList();

        Console.WriteLine("===== İstatistiksel Özet =====");
        Console.WriteLine($"Toplam döviz sayısı : {count}");
        Console.WriteLine($"En yüksek kur       : {maxRate} ({string.Join(", ", maxItems)})");
        Console.WriteLine($"En düşük kur        : {minRate} ({string.Join(", ", minItems)})");
        Console.WriteLine($"Ortalama kur        : {avgRate:F6}");
    }

    private static void PrintTable<T>(IEnumerable<T> rows)
    {
        // Basit tablo yazdırma (reflection ile)
        var list = rows.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Kayıt yok.");
            return;
        }

        var props = typeof(T).GetProperties();

        // header
        foreach (var p in props)
            Console.Write(p.Name.PadRight(12));
        Console.WriteLine();
        Console.WriteLine(new string('-', props.Length * 12));

        foreach (var item in list)
        {
            foreach (var p in props)
            {
                var val = p.GetValue(item)?.ToString() ?? "";
                if (val.Length > 11) val = val[..11];
                Console.Write(val.PadRight(12));
            }
            Console.WriteLine();
        }
    }
}
