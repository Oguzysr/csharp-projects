# İsim Şehir Oyunu

C# konsol uygulaması olarak geliştirilmiş basit bir kelime tahmin oyunudur. İsim, Şehir, Eşya, Hayvan ve Bitki kategorilerinden rastgele seçilen bir kelimenin ilk ve son harfi gösterilir, ortadaki harfler `*` ile gizlenir. Kullanıcının kelimeyi bulmak için 3 tahmin hakkı bulunur.

## Özellikler

- **5 Kategori:** İsim, Şehir, Eşya, Hayvan ve Bitki dizilerinden rastgele kelime seçme.
- **Kelime Maskeleme:** Kelimenin ilk ve son karakterini açık bırakıp aradaki harfleri `*` olarak yazdırma.
- **3 Tahmin Hakkı:** `do-while` döngüsü ile her turda en fazla 3 tahmin alma ve doğru bilindiğinde erken çıkma.
- **Çıkış ve Menü Döngüsü:** `while (true)` döngüsü ile tur bitiminde devam etme; `Çıkış` veya `Exit` yazıldığında `goto cikis` ile programdan çıkma.
- **Hata Yönetimi:** `try-catch` bloğu ile beklenmeyen hatalarda programın kapanmasını önleme ve `Debug.WriteLine` ile kayıt düşme.

## Kod Nasıl Çalışıyor?

1. **Veri Dizileri:** Her kategori için ayrı bir `string[]` dizisi tanımlanır (`isimler`, `sehirler`, `hayvanlar`, `bitkiler`, `esyalar`).
2. **Menü ve Seçim:** Sonsuz `while` döngüsü içinde menü ekrana basılır. Kullanıcının girdiği değer `Çıkış` veya `Exit` ise çıkış etiketine gidilir; aksi halde sayısal seçime göre ilgili diziden `Random` ile rastgele bir kelime seçilir.
3. **Maskeleme:** Seçilen kelimenin ilk harfi (`Substring(0, 1)`), ortadaki uzunluğu kadar `*` karakteri ve son harfi yan yana yazdırılır.
4. **Tahmin Döngüsü:** `do-while` döngüsü içinde 3 hakka kadar kullanıcıdan tahmin alınır. `bildiMi` değişkeni ile bilip bilinmediği takip edilir ve tur sonunda ekranda bilgi verilip `Console.ReadLine()` ile beklenir.

## Çalıştırma

- **Visual Studio ile:** Proje dosyasını (`.csproj` veya `.sln`) açıp **Başlat** (`Ctrl + F5`) tuşuna basabilirsiniz.
- **Komut satırı ile:** Proje klasöründe `dotnet run` komutunu çalıştırabilirsiniz. 
 
