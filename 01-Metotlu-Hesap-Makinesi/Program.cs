namespace ConsoleApp1
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
            int secim;
            do
            {
                
                
                MenuYazdir();
                Console.Write("Seçiminiz = ");
                secim=int.Parse(Console.ReadLine());

                switch (secim) {
                    case 1:
                        Console.Write("1. sayıyı girin: ");
                        int t1 = int.Parse(Console.ReadLine());
                        Console.Write("2. sayıyı girin: ");
                        int t2 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Sonuç: {Toplama(t1, t2)}");
                        break;

                    case 2:
                        Console.Write("1. sayıyı girin: ");
                        int c1 = int.Parse(Console.ReadLine());
                        Console.Write("2. sayıyı girin: ");
                        int c2 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Sonuç: {Cikarma(c1, c2)}");
                        break;

                    case 3:
                        Console.Write("1. sayıyı girin: ");
                        int ca1 = int.Parse(Console.ReadLine());
                        Console.Write("2. sayıyı girin: ");
                        int ca2 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Sonuç: {Carpma(ca1, ca2)}");
                        break;

                    case 4:
                        Console.Write("Bölünen sayıyı girin: ");
                        int b1 = int.Parse(Console.ReadLine());
                        Console.Write("Bölen sayıyı girin: ");
                        int b2 = int.Parse(Console.ReadLine());

                        if (b2 == 0)
                        {
                            Console.WriteLine("Sıfıra bölme yapılamaz!");
                        }
                        else
                        {
                            Console.WriteLine($"Sonuç: {Bolme(b1, b2)}");
                        }
                        break;

                    case 5:
                        Console.Write("Taban sayıyı girin: ");
                        int taban = int.Parse(Console.ReadLine());
                        Console.Write("Üs değerini girin: ");
                        int usDegeri = int.Parse(Console.ReadLine());

                        if (usDegeri < 0)
                        {
                            Console.WriteLine("Negatif üs bu metotta desteklenmiyor.");
                        }
                        else
                        {
                            Console.WriteLine($"Sonuç: {UsAlma(taban, usDegeri)}");
                        }
                        break;

                    case 6:
                        Console.Write("Faktöriyeli alınacak sayıyı girin: ");
                        int fSayi = int.Parse(Console.ReadLine());

                        if (fSayi < 0)
                        {
                            Console.WriteLine("Negatif sayıların faktöriyeli hesaplanamaz.");
                        }
                        else
                        {
                            Console.WriteLine($"Sonuç: {Faktoriyel(fSayi)}");
                        }
                        break;

                    case 7:
                        Console.Write("1. sayıyı girin: ");
                        int m1 = int.Parse(Console.ReadLine());
                        Console.Write("2. sayıyı girin: ");
                        int m2 = int.Parse(Console.ReadLine());

                        if (m2 == 0)
                        {
                            Console.WriteLine("Sıfıra göre mod alınamaz!");
                        }
                        else
                        {
                            Console.WriteLine($"Kalan: {ModAlma(m1, m2)}");
                        }
                        break;

                    case 8:
                        Console.Write("Kısa kenarı girin: ");
                        int kisa = int.Parse(Console.ReadLine());
                        Console.Write("Uzun kenarı girin: ");
                        int uzun = int.Parse(Console.ReadLine());

                        if (kisa <= 0 || uzun <= 0)
                        {
                            Console.WriteLine("Kenar uzunlukları sıfırdan büyük olmalıdır.");
                        }
                        else
                        {
                            DortgenAlanCevre(kisa, uzun);
                        }
                        break;

                    case 9:
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 1-9 arasında bir değer girin.");
                        break;
                }
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("--------------------------------------------------");

            } while (secim != 9);




        }
        static void MenuYazdir()
        {
            Console.WriteLine("1- Toplama İşlemi");
            Console.WriteLine("2- Çıkarma İşlemi");
            Console.WriteLine("3- Çarpma İşlemi");
            Console.WriteLine("4- Bölme İşlemi");
            Console.WriteLine("5- Üslü Sayı Hesaplama");
            Console.WriteLine("6- Faktöriyel Hesaplama");
            Console.WriteLine("7- Mod Alma");
            Console.WriteLine("8- Dikdörtgen Alan ve Çevre Hesabı");
            Console.WriteLine("9- Çıkış Yap");
        }
        static int  Toplama(int a,int b){

            return a+b;
        }
        static int Cikarma(int a, int b)
        {
            return a - b;
        }
        static double Bolme(int a, int b)
        {
        
            return (double) a / b;
        }
        static int Carpma(int a, int b)
        {

            return a * b;
        }
        static int UsAlma(int a, int b)
        {
            int us = 1;
            for(int i = 1; i <= b; i++)
            {
                 us *= a;
            }
            return us; 
        }
        static int ModAlma(int a, int b) 
        {
                return a % b;
        }

        static int Faktoriyel(int x)
        {
            if(x<0)
                return 0;

            if(x == 0 || x==1)
            {
                return 1;
            }
           
            return x * Faktoriyel(x - 1);
        }
        static void DortgenAlanCevre(int a, int b)
        {
            Console.WriteLine($"Dörtgenin alanı = {a * b} - Çevresi = {2 * (a + b)} ");
        }
         
    }
}

