using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Proje_Tugce
{
    internal class quiz_sistemi
    {
        private List<Soru> sorular;

        private void sorulariHazirla()
        {
            sorular = new List<Soru>()
        {
            // SORU 1
            new Soru(
                "Aşağıdakilerden hangisi C#'ta bir referans tipi (Reference Type) olduğu için doğrudan değer tipi (Value Type) değildir?",
                new List<string> { "int", "struct", "class", "bool" },
                2 // class
            ),
            // SORU 2
            new Soru(
                "Bir koleksiyonun her öğesi üzerinde sırasıyla döngü yapmak ve indeks bilgisine ihtiyaç duymamak için en uygun C# döngü yapısı hangisidir?",
                new List<string> { "while", "for", "foreach", "do-while" },
                2 // foreach
            ),
            // SORU 3
            new Soru(
                "Bir sınıfın içindeki verilerin (alanların) doğrudan erişimini kısıtlamak ve sadece public metotlar aracılığıyla erişime izin vermek hangi Nesne Yönelimli Programlama (OOP) ilkesidir?",
                new List<string> { "Kalıtım (Inheritance)", "Polimorfizm (Polymorphism)", "Kapsülleme (Encapsulation)", "Soyutlama (Abstraction)" },
                2 // Kapsülleme (Encapsulation)
            ),
            // SORU 4
            new Soru(
                "Bir üyenin yalnızca tanımlandığı sınıf içinde ve o sınıftan türetilen alt sınıflar içinde erişilebilir olmasını sağlayan erişim belirleyicisi hangisidir?",
                new List<string> { "public", "private", "protected", "internal" },
                2 // protected
            ),
            // SORU 5
            new Soru(
                "Bir try-catch bloğunda, hata oluşsa da oluşmasa da kaynakları serbest bırakmak için her zaman çalıştırılacak kod bloğu hangisidir?",
                new List<string> { "catch", "throw", "finally", "using" },
                2 // finally
            ),
            // SORU 6
            new Soru(
                "C#'ta bir string (dize) nesnesinin temel özelliklerinden biri aşağıdakilerden hangisidir?",
                new List<string> { "Değiştirilebilir (Mutable) olması", "Yığın (Stack) üzerinde depolanması", "Değiştirilemez (Immutable) olması", "Sadece sayısal veri tutabilmesi" },
                2 // Değiştirilemez (Immutable) olması
            ),
            // SORU 7
            new Soru(
                "Bir metoda bir değişkeni gönderirken, metot içinde yapılan değişikliklerin orijinal değişkene de yansımasını sağlayan ve değişkenin metot çağrılmadan önce başlatılmasını zorunlu kılan anahtar kelime hangisidir?",
                new List<string> { "out", "params", "ref", "in" },
                2 // ref
            ),
            // SORU 8
            new Soru(
                "Bir arayüz (interface) ile ilgili aşağıdakilerden hangisi doğrudur?",
                new List<string> { "Yapıcı (constructor) metotlara sahip olabilir", "Alan (field) tanımlayabilir", "Bir sınıf birden fazla arayüzü uygulayabilir", "Statik (static) metotlar içeremez" },
                2 // Bir sınıf birden fazla arayüzü uygulayabilir
            ),
            // SORU 9
            new Soru(
                "LINQ (Language Integrated Query) teknolojisinin C# diline getirdiği temel yenilik nedir?",
                new List<string> { "Sadece XML dosyalarını okumak için kullanılır", "Nesne koleksiyonları üzerinde sorgulama yapmak için ortak bir söz dizimi sunar", "Konsol uygulaması arayüzü tasarlamak için kullanılır", "Asenkron işlemleri yönetmek için kullanılır" },
                1 // Nesne koleksiyonları üzerinde sorgulama yapmak için ortak bir söz dizimi sunar
            ),
            // SORU 10
            new Soru(
                "Bir sınıfta herhangi bir parametre almayan ve nesne yaratıldığında otomatik çağrılan yapıcı metot türü nedir?",
                new List<string> { "Statik yapıcı", "Parametreli yapıcı", "Varsayılan yapıcı (Default Constructor)", "Kopyalama yapıcısı" },
                2 // Varsayılan yapıcı (Default Constructor)
            ),
            // SORU 11
            new Soru(
                "C#'ta, bir nesnenin null olup olmadığını kontrol ettikten sonra bir üyeye güvenli bir şekilde erişmek için kullanılan operatör hangisidir? (Örnek: nesne?.Ozellik)",
                new List<string> { "??", "?:", "?.", "!!" },
                2 // ?.
            ),
            // SORU 12
            new Soru(
                "Statik bir üye (metot veya alan) ile ilgili aşağıdakilerden hangisi yanlıştır?",
                new List<string> { "Statik üyelere sınıf adı üzerinden erişilir", "Statik üyeler nesne (instance) üzerinden erişilemez", "Statik üyeler bellekte yalnızca bir kez oluşturulur", "Statik metotlar this anahtar kelimesini kullanabilir" },
                3 // Statik metotlar this anahtar kelimesini kullanabilir
            ),
            // SORU 13
            new Soru(
                "C#'ta bir sınıfın başka bir sınıftan türediğini (kalıtım) veya bir arayüzü uyguladığını belirtmek için hangi sembol kullanılır?",
                new List<string> { ",", ":", "->", "::" },
                1 // :
            ),
            // SORU 14
            new Soru(
                "Türetilmiş bir sınıfta, temel sınıfta virtual olarak işaretlenmiş bir metodu, farklı bir uygulama ile yeniden yazmaya ne ad verilir?",
                new List<string> { "Metot Aşırı Yükleme (Overloading)", "Metot Ezme (Overriding)", "Kapsülleme (Encapsulation)", "Soyutlama (Abstraction)" },
                1 // Metot Ezme (Overriding)
            ),
            // SORU 15
            new Soru(
                "Aşağıdaki koleksiyon türlerinden hangisi generic değildir ve değer tiplerini depolarken boxing/unboxing işlemlerine neden olarak performansı düşürebilir?",
                new List<string> { "List<T>", "Dictionary<TKey, TValue>", "ArrayList", "HashSet<T>" },
                2 // ArrayList
            ),
            // SORU 16
            new Soru(
                "C#'ta bellekte artık uygulama tarafından erişilemeyen nesneleri otomatik olarak temizlemekle sorumlu olan .NET mekanizması hangisidir?",
                new List<string> { "Bellek Yöneticisi (Memory Manager)", "Heap Temizleyici (Heap Cleaner)", "Çöp Toplayıcı (Garbage Collector - GC)", "Otomatik Bellek Serbest Bırakıcı (Automatic Memory Releaser)" },
                2 // Çöp Toplayıcı (Garbage Collector - GC)
            ),
            // SORU 17
            new Soru(
                "Bir metot tanımında async anahtar kelimesinin kullanılmasının temel amacı nedir?",
                new List<string> { "Metodu senkron (eş zamanlı) hale getirmek", "Metodun diğer metotlar tarafından çağrılmasını engellemek", "Metot içinde await anahtar kelimesinin kullanılmasına izin vermek", "Metodun geri dönüş tipini zorunlu olarak void yapmak" },
                2 // Metot içinde await anahtar kelimesinin kullanılmasına izin vermek
            ),
            // SORU 18
            new Soru(
                "struct (yapı) tipleri ile class (sınıf) tipleri arasındaki en belirgin fark nedir?",
                new List<string> { "struct tipleri kalıtımı desteklerken, class tipleri desteklemez", "struct tipleri değer tipleri, class tipleri referans tipleridir", "struct tipleri üyeleri için yapıcı metot tanımlayamaz", "struct tipleri heap'te, class tipleri stack'te depolanır" },
                1 // struct tipleri değer tipleri, class tipleri referans tipleridir
            ),
            // SORU 19
            new Soru(
                "C#'ta using anahtar kelimesinin yazılımdaki kullanım amaçları nelerdir?",
                new List<string> { "Sadece IDisposable nesneleri otomatik olarak serbest bırakmak için", "Sadece döngü kurmak için", "Namespace'leri dahil etmek için *veya* IDisposable nesneleri otomatik olarak serbest bırakmak için", "Sadece koşullu ifade oluşturmak için" },
                2 // Namespace'leri dahil etmek için *veya* IDisposable nesneleri otomatik olarak serbest bırakmak için
            ),
            // SORU 20
            new Soru(
                "C#'ta bir temsilci (delegate) ne işe yarar?",
                new List<string> { "Bir arayüzü uygulamak için kullanılır", "Bir metodun referansını güvenli (type-safe) bir şekilde tutar", "Veritabanı bağlantılarını yönetir", "Sadece asenkron metotları işaretler" },
                1 // Bir metodun referansını güvenli (type-safe) bir şekilde tutar
            )
        };
        }
    }
}
