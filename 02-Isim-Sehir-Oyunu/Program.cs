using System.Diagnostics;

namespace IsimSehirOyunu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //veriler
            string[] isimler = new string[]{"Oğuz","Ahmet", "Zeynep", "Murat", "Elif", "Kerem",
    "Deniz", "Selin", "Burak", "Ayşe", "Emre" };

            string[] sehirler = new string[] { "Ankara", "İzmir", "Bursa", "Antalya", "Trabzon",
    "Konya", "Samsun", "Eskişehir", "Gaziantep", "Manisa" };

            string[] hayvanlar = new string[] {"Kedi", "Köpek", "Kartal", "Zebra", "Kaplan",
    "Yunus", "Baykuş", "Sincap", "Tavşan", "Penguen" };

            string[] bitkiler = new string[]{"Papatya", "Lale", "Kaktüs", "Menekşe", "Zambak",
    "Kiraz", "Portakal", "Çilek", "Badem", "Defne" };

            string[] esyalar = new string[] { "Televizyon", "Sandalye", "Masa", "Lamba", "Koltuk",
    "Telefon", "Dolap", "Ayna", "Klavye", "Battaniye" };

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Clear();

                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("İsim Şehir Oyununa Hoşgeldiniz");
                Console.WriteLine("-----------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Oyun Türünü Seçiniz :");
                Console.WriteLine("\t 1-İsim");
                Console.WriteLine("\t 2-Şehir");
                Console.WriteLine("\t 3-Eşya");
                Console.WriteLine("\t 4-Hayvan");
                Console.WriteLine("\t 5-Bitki");
                Console.WriteLine("\t Çıkış(Çıkış/Exit)");
                Console.Write("\t Seçiminiz: ");


                try
                {
                    string sorulacaksoru = "";
                    string okunanVeri = Console.ReadLine();
                    Random rastgele = new Random();
                    if (okunanVeri.ToLower() == "çıkış" || okunanVeri.ToLower() == "exit")
                        goto cikis;

                    int secim = Convert.ToInt32(okunanVeri);

                    if (secim == 1)
                    {
                        Console.Clear();
                        Console.WriteLine("<<<<<<<<<< İSİM BİLMECE >>>>>>>>>>");
                        int rastgeleSayi = rastgele.Next(isimler.Length - 1);
                        sorulacaksoru = isimler[rastgeleSayi];
                    }
                    else if (secim == 2)
                    {
                        Console.Clear();
                        Console.WriteLine("<<<<<<<<<< ŞEHİR BİLMECE >>>>>>>>>>");
                        int rastgeleSayi = rastgele.Next(sehirler.Length - 1);
                        sorulacaksoru = sehirler[rastgeleSayi];

                    }
                    else if (secim == 3)
                    {
                        Console.Clear();
                        Console.WriteLine("<<<<<<<<<< EŞYA BİLMECE >>>>>>>>>>");
                        int rastgeleSayi = rastgele.Next(esyalar.Length - 1);
                        sorulacaksoru = esyalar[rastgeleSayi];

                    }
                    else if (secim == 4)
                    {
                        Console.Clear();
                        Console.WriteLine("<<<<<<<<<< HAYVAN BİLMECE >>>>>>>>>>");
                        int rastgeleSayi = rastgele.Next(hayvanlar.Length - 1);
                        sorulacaksoru = hayvanlar[rastgeleSayi];

                    }
                    else if (secim == 5)
                    {
                        Console.Clear();
                        Console.WriteLine("<<<<<<<<<< BİTKİ BİLMECE >>>>>>>>>>");
                        int rastgeleSayi = rastgele.Next(bitkiler.Length - 1);
                        sorulacaksoru = bitkiler[rastgeleSayi];
                    }

                    Console.Write(sorulacaksoru.Substring(0, 1));
                    for (int i = 1; i < sorulacaksoru.Length - 1; i++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine(sorulacaksoru.Substring(sorulacaksoru.Length - 1, 1));


                    int sayac = 0;
                    bool bildiMi = false;

                    do
                    {
                        sayac++;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{sayac}. tahmininizi giriniz : ");
                        string tahmin = Console.ReadLine();
                        if (sorulacaksoru == tahmin)
                        {
                            bildiMi = true;
                            break;
                        }
                        else
                            Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Tekrar deneyin.");

                    } while (sayac < 3);

                    if (!bildiMi)
                    {
                        Console.WriteLine("Oyunu Kaybettiniz (Yeniden başlamak için enter tuşuna basınız");
                        Console.ReadLine();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Tebrikler Bildiniz :) (Yeniden başlamak için enter'e basın.) ");
                        Console.ReadLine();
                    }

                }
                catch (Exception ex)
                {
                   //hata oduğunda haber verir programı sonlandırmaz.
                    Debug.WriteLine("Hatayı gizledim!");

                }

            }

        cikis:
            Console.WriteLine("Güle Güle :) ");


        }
    }
}
