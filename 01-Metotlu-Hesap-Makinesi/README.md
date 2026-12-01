# C# Hesap Makinesi

C# konsol uygulaması olarak geliştirilmiş, temel matematiksel ve geometrik işlemleri metotlar aracılığıyla gerçekleştiren bir programdır.

## Özellikler

- Toplama, çıkarma, çarpma ve bölme (sıfıra bölme kontrolü ile)
- Üslü sayı hesaplama (`for` döngüsü ile)
- Faktöriyel hesaplama (özyinelemeli / recursive `Faktoriyel` metodu ile)
- Mod alma
- Dikdörtgen alan ve çevre hesabı

## Kod Nasıl Çalışıyor?

- **`MenuYazdir()`:** Kullanıcıya 1–9 arası işlem menüsünü ekrana yazdırır.
- **`Main()` ve `do-while` + `switch-case`:** Seçim `9` (Çıkış) olana kadar menüyü tekrar gösterir; `switch-case` ile seçilen işleme göre ilgili metoda yönlendirir ve hatalı/geçersiz giriş kontrollerini yapar.
- **İşlem Metotları:** `Toplama`, `Cikarma`, `Carpma`, `ModAlma` (`int`), `Bolme` (`double` dönüş tipi ile ondalıklı sonuç), `UsAlma` (döngüyle çarpım) ve `Faktoriyel` (kendini çağırarak `0` ve `1` temel durumuna inen metot) ayrı metotlar olarak tanımlanmıştır; `DortgenAlanCevre` ise sonucu doğrudan ekrana yazdırır.

## Kullanılan Konular

- Metotlar ve özyinelemeli (recursive) metot
- `do-while` döngüsü ve `switch-case`
- `for` döngüsü
- `if-else` koşulları

C# öğrenme sürecimde metotları ve temel akış yapılarını pekiştirmek amacıyla geliştirdiğim bir çalışmadır.
