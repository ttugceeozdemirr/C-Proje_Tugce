using System;
using System.Collections;

// Soru ve doğru cevabını tutmak için bir sınıf
public class Soru
{
    public string SoruMetni { get; set; }
    public List<string> Secenekler { get; set; }
    // DoğruCevapIndeksi: Seçenekler listesindeki doğru cevabın 0'dan başlayan indeksi
    public int DogruCevapIndeksi { get; set; } 

    public Soru(string metin, List<string> secenekler, int dogruIndeks)
    {
        SoruMetni = metin;
        Secenekler = secenekler;
        DogruCevapIndeksi = dogruIndeks;
    }
}

public class QuizSistemi
{
    private List<Soru> sorular;
    private int puan = 0;

    public QuizSistemi()
    {
        // Yapıcı metotta soruları hazırlıyoruz
        sorulariHazirla();
    }

    private void sorulariHazirla()
    {
        throw new NotImplementedException();
    }

    // 20 soruyu sisteme entegre eden metot

    public void QuiziBaslat()
    {
        Console.WriteLine("=======================================");
        Console.WriteLine("C# ve Yazılım Temelleri Quizine Hoş Geldiniz!");
        Console.WriteLine($"Toplam {sorular.Count} soru sorulacaktır.");
        Console.WriteLine("Cevaplamak için şık numarasını (1, 2, 3 veya 4) girin.");
        Console.WriteLine("=======================================");
        
        // Rastgele sıra için soruları karıştırabilirsiniz (isteğe bağlı)
        // sorular = sorular.OrderBy(s => Guid.NewGuid()).ToList(); 

        for (int i = 0; i < sorular.Count; i++)
        {
            var soru = sorular[i];
            Console.WriteLine($"\n--- Soru {i + 1} / {sorular.Count} ---");
            SoruyuGoster(soru);
            int kullaniciCevabi = CevapAl(soru.Secenekler.Count);
            CevabiKontrolEt(soru, kullaniciCevabi);
        }

        SonucuGoster();
    }

    private void SoruyuGoster(Soru soru)
    {
        Console.WriteLine($"Soru: {soru.SoruMetni}");
        for (int i = 0; i < soru.Secenekler.Count; i++)
        {
            // Seçenekleri 1, 2, 3... şeklinde gösteririz
            Console.WriteLine($"{i + 1}. {soru.Secenekler[i]}");
        }
        Console.Write("Cevabınızın numarasını girin: ");
    }

    private int CevapAl(int secenekSayisi)
    {
        int cevap = -1;
        while (true)
        {
            string girdi = Console.ReadLine();
            // Kullanıcının girdiği sayının geçerli bir tam sayı ve şık aralığında olup olmadığını kontrol et
            if (int.TryParse(girdi, out cevap) && cevap >= 1 && cevap <= secenekSayisi) 
            {
                // Kullanıcının girdiği 1 tabanlı cevabı, 0 tabanlı indekse çevirerek döndür
                return cevap - 1; 
            }
            else
            {
                Console.WriteLine($"Geçersiz giriş. Lütfen sadece 1 ile {secenekSayisi} arasında bir numara girin.");
                Console.Write("Cevabınızın numarasını girin: ");
            }
        }
    }

    private void CevabiKontrolEt(Soru soru, int kullaniciCevabiIndeksi)
    {
        if (kullaniciCevabiIndeksi == soru.DogruCevapIndeksi)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Doğru! Tebrikler.");
            puan++;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            // Doğru indeksi 1 tabanlı numaraya çevirip kullanıcıya göster
            Console.WriteLine($"Yanlış. Doğru cevap: {soru.DogruCevapIndeksi + 1}. {soru.Secenekler[soru.DogruCevapIndeksi]}");
        }
        Console.ResetColor(); // Renk ayarını sıfırla
    }

    private void SonucuGoster()
    {
        Console.WriteLine("\n\n==== QUIZ SONUÇLARI ====");
        Console.WriteLine($"Toplam Soru Sayısı: {sorular.Count}");
        Console.WriteLine($"Doğru Cevap Sayısı: {puan}");
        
        double basariOrani = ((double)puan / sorular.Count) * 100;
        
        Console.WriteLine($"Başarı Oranı: {basariOrani:F2}%");
        Console.WriteLine("========================");
    }
}

// Ana Program sınıfı
public class Program
{
    public static void Main(string[] args)
    {
        QuizSistemi quiz = new QuizSistemi();
        quiz.QuiziBaslat();

        // Konsolun hemen kapanmasını engellemek için
        Console.WriteLine("\nÇıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}