using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class SyntaxModel
{
    public string Kelime { get; set; }
    public string Aciklama { get; set; }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // --- KOLAY SEVİYE KELİMELERİ ---
        List<SyntaxModel> kolayKelimeler = new List<SyntaxModel>
{
    new SyntaxModel { Kelime = "for", Aciklama = "Belirli bir sayıda tekrar etmesi gereken işlemler için kullanılır." },
    new SyntaxModel { Kelime = "while", Aciklama = "Bir koşul doğru olduğu sürece çalışmaya devam eden döngüdür." },
    new SyntaxModel { Kelime = "void", Aciklama = "Geriye herhangi bir değer döndürmeyen metotları tanımlar." },
    new SyntaxModel { Kelime = "int", Aciklama = "Tam sayı verilerini (1, 5, 100) tutmak için kullanılır." },
    new SyntaxModel { Kelime = "string", Aciklama = "Metinsel ifadeleri ve yazıları saklayan veri tipidir." },
    new SyntaxModel { Kelime = "bool", Aciklama = "Sadece True (Doğru) veya False (Yanlış) değeri alabilir." },
    new SyntaxModel { Kelime = "if", Aciklama = "Bir koşulun sağlanıp sağlanmadığını kontrol eden karar yapısıdır." },
    new SyntaxModel { Kelime = "else", Aciklama = "If koşulu sağlanmadığında çalışacak olan alternatif yoldur." }
};

        // --- ORTA SEVİYE KELİMELERİ ---
        List<SyntaxModel> ortaKelimeler = new List<SyntaxModel>
{
    new SyntaxModel { Kelime = "decimal", Aciklama = "Finansal hesaplamalar için kullanılan yüksek hassasiyetli sayı tipidir." },
    new SyntaxModel { Kelime = "switch", Aciklama = "Bir değişkenin değerine göre farklı kod bloklarını çalıştırmayı sağlar." },
    new SyntaxModel { Kelime = "foreach", Aciklama = "Bir koleksiyon veya dizinin tüm elemanları üzerinde sırayla döner." },
    new SyntaxModel { Kelime = "static", Aciklama = "Nesne üretmeden, doğrudan sınıf ismiyle erişilebilen üyedir." },
    new SyntaxModel { Kelime = "class", Aciklama = "Nesnelerin özelliklerini ve metotlarını barındıran şablondur." }
};

        // --- ZOR SEVİYE KELİMELERİ ---
        List<SyntaxModel> zorKelimeler = new List<SyntaxModel>
{
    new SyntaxModel { Kelime = "delegate", Aciklama = "Metotların adreslerini tutabilen ve metotları temsil eden yapılardır." },
    new SyntaxModel { Kelime = "enum", Aciklama = "Kodun okunabilirliğini artıran, isimlendirilmiş sabit değerler kümesidir." },
    new SyntaxModel { Kelime = "constructor", Aciklama = "Bir sınıftan nesne üretildiği anda çalışan yapıcı metottur." },
    new SyntaxModel { Kelime = "exception", Aciklama = "Programın çalışması sırasında meydana gelen beklenmedik hata durumlarıdır." },
    new SyntaxModel { Kelime = "dictionary", Aciklama = "Anahtar-Değer (Key-Value) çifti şeklinde veri tutan koleksiyon yapısıdır." },
    new SyntaxModel { Kelime = "property", Aciklama = "Sınıf içindeki değişkenlere güvenli erişim sağlayan get ve set bloklarıdır." },
    new SyntaxModel { Kelime = "generic", Aciklama = "Tipi sonradan belirlenen, esnek ve tip güvenli yapılar oluşturmayı sağlar." },
    new SyntaxModel { Kelime = "abstract", Aciklama = "Sadece kalıtım vermek amacıyla oluşturulan, örneği alınamayan sınıflardır." },
    new SyntaxModel { Kelime = "inheritance", Aciklama = "Bir sınıfın özelliklerini başka bir sınıfa aktarması (Kalıtım) işlemidir." },
    new SyntaxModel { Kelime = "encapsulation", Aciklama = "Verilerin dışarıdan erişimini kısıtlayarak koruma altına alınmasıdır." },
    new SyntaxModel { Kelime = "polymorphism", Aciklama = "Bir nesnenin farklı biçimlerde davranabilmesi (Çok Biçimlilik) özelliğidir." },
    new SyntaxModel { Kelime = "override", Aciklama = "Üst sınıftan gelen bir metodu alt sınıfta yeniden tanımlamak için kullanılır." },
    new SyntaxModel { Kelime = "readonly", Aciklama = "Sadece tanımlandığı an veya constructor içinde değer atanabilen değişkendir." },
    new SyntaxModel { Kelime = "interface", Aciklama = "Sınıfların uyması gereken kuralları belirleyen bir sözleşmedir." },
};

        List<SyntaxModel> sorulanlar = new List<SyntaxModel>();
        Random rnd = new Random();
        int toplamPuan = 0;
        int kalanCan = 3;
        int dogruSoruSayaci = 0;
        int seviyeDurumu = 1;
        string sonKelime = "";

        while (kalanCan > 0)
        {
            if (dogruSoruSayaci >= 4)
            {
                if (seviyeDurumu < 3)
                {
                    seviyeDurumu++;
                    dogruSoruSayaci = 0;
                    sorulanlar.Clear();
                }
            }

            List<SyntaxModel> aktifListe;
            string zorlukEtiketi;

            if (seviyeDurumu == 1) { aktifListe = kolayKelimeler; zorlukEtiketi = "KOLAY"; }
            else if (seviyeDurumu == 2) { aktifListe = ortaKelimeler; zorlukEtiketi = "ORTA"; }
            else { aktifListe = zorKelimeler; zorlukEtiketi = "ZOR"; }

            if (sorulanlar.Count >= aktifListe.Count) sorulanlar.Clear();

            SyntaxModel secilenModel;
            do
            {
                secilenModel = aktifListe[rnd.Next(aktifListe.Count)];
            } while (secilenModel.Kelime == sonKelime || sorulanlar.Contains(secilenModel));

            sorulanlar.Add(secilenModel);
            sonKelime = secilenModel.Kelime;
            string karisik = new string(secilenModel.Kelime.ToCharArray().OrderBy(x => rnd.Next()).ToArray());

            Console.Clear();
            Console.WriteLine("================================================================");
            Console.ForegroundColor = ConsoleColor.Red;
            string canlar = "";
            for (int i = 0; i < kalanCan; i++) canlar += "♥ ";
            Console.WriteLine($" SAĞLIK: {canlar} | SKOR: {toplamPuan} | SEVİYE: {zorlukEtiketi} | İLERLEME: {dogruSoruSayaci}/4");
            Console.ResetColor();
            Console.WriteLine("================================================================");

            Console.Write("\n ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("NE İŞE YARAR = ");
            Console.ResetColor();
            Console.WriteLine(secilenModel.Aciklama);

            Console.WriteLine("\n----------------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" KARIŞIK HARFLER: {karisik.ToUpper()}");
            Console.ResetColor();
            Console.WriteLine("----------------------------------------------------------------");

            Console.Write("\n Tahminin: ");
            string tahmin = Console.ReadLine()?.ToLower();

            if (tahmin == "q") break;

            if (tahmin == secilenModel.Kelime)
            {
                toplamPuan += 20;
                dogruSoruSayaci++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n DOĞRU! Harika gidiyorsun.");
                Console.ResetColor();
                Console.WriteLine("\n Sonraki soruya geçmek için [ENTER]...");
                Console.ReadLine();
            }
            else
            {
                kalanCan--;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n YANLIŞ! Kelimenin doğrusu: {secilenModel.Kelime.ToUpper()}");

                if (kalanCan > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($" Bir can kaybettin! Kalan can: {kalanCan}");
                    Console.ResetColor();
                    Console.WriteLine("\n Devam etmek için [ENTER]...");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n MAALESEF CANIN BİTTİ!");
                    Console.ResetColor();
                    Console.WriteLine("\n Skorunu görmek için [ENTER] tuşuna bas...");
                }
                Console.ReadLine(); // Yanlışı gösterdikten sonra bekleme noktası
            }
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("\n *************************************************");
        Console.WriteLine("              O Y U N   B İ T T İ !               ");
        Console.ResetColor();
        Console.WriteLine($"            TOPLAM SKORUN: {toplamPuan}          ");
        Console.WriteLine(" *************************************************");
        Console.WriteLine("\n Çıkmak için bir tuşa bas...");
        Console.ReadKey();
    }
}