# Yurt Kayıt Sistemi
## Yazılım Gereksinim Analizi Raporu

**Hazırlayan:** Ali Toprak  
**Numara:** K20240999  
**Tarih:** 15.04.2026

## 1. Sistem Tanımı

Bu proje kapsamında geliştirdiğim **Yurt Kayıt Sistemi**, öğrenci yurtlarında yapılan kayıt, ödeme, oda yerleştirme, personel takibi ve gider işlemlerini tek bir sistem üzerinden yürütmek amacıyla hazırlanmış bir masaüstü yazılımıdır. Projenin temel amacı, elde tutulan ya da farklı yerlerde dağınık biçimde saklanan bilgileri bir araya getirerek yurt yönetimini daha düzenli, daha hızlı ve daha güvenilir hâle getirmektir.

Bu yazılım, doğrudan öğrenciler tarafından kullanılan bir sistem değildir. Sistemi esas olarak **yurt yöneticisi**, **kayıt görevlisi** ve **ödeme işlemlerinden sorumlu personel** kullanacaktır. Bunun yanında öğrenciler, veliler ve kurum yönetimi de sistemde tutulan bilgilerden dolaylı olarak etkilenmektedir.

Sistemde yönetici girişi yapıldıktan sonra ana ekranda öğrenci listesi görüntülenebilmektedir. Ayrıca öğrenci ekleme, öğrenci bilgilerini güncelleme, bölüm işlemleri, ödeme alma, gider ekleme, giderleri listeleme, personel işlemleri ve gelir istatistiklerini görüntüleme gibi temel işlemler gerçekleştirilebilmektedir. Bu yönüyle sistem, yalnızca öğrenci kaydı tutan basit bir program değil; yurt yönetim sürecini bütün olarak destekleyen bir otomasyon yazılımıdır.

Proje, **Windows Forms** teknolojisi kullanılarak geliştirilmiştir ve **Windows işletim sistemi** üzerinde çalışmaktadır. Veriler ise **SQL Server** veritabanında saklanmaktadır. Bu nedenle sistemin çalışabilmesi için ilgili bilgisayarda Windows ortamının, uygulamanın ve veritabanı bağlantısının hazır olması gerekmektedir.

Bu yazılım hangi problemi çözüyor?

- Öğrenci kayıt bilgilerinin dağınık biçimde tutulmasını önler.
- Oda yerleştirme ve doluluk takibinin daha düzenli yapılmasını sağlar.
- Öğrencilerin borç ve ödeme bilgilerinin karışmasını engeller.
- Gider ve gelir bilgilerinin tek bir yerden takip edilmesine yardımcı olur.
- Personel ve yönetici bilgilerinin daha kontrollü biçimde saklanmasını sağlar.

Kimler kullanacak?

- Yurt yöneticisi
- Kayıt kabul görevlisi
- Ödeme işlemlerini takip eden görevli
- Personel işlemlerinden sorumlu görevli
- Dolaylı olarak öğrenciler, veliler ve kurum yönetimi

Sistem hangi temel işlevleri yerine getirecek?

- Yönetici girişini kontrol edecektir.
- Öğrenci kayıt işlemlerini gerçekleştirecektir.
- Öğrenci listeleme ve güncelleme işlemlerini yapacaktır.
- Bölüm ekleme, silme ve güncelleme işlemlerini destekleyecektir.
- Oda seçimi ve doluluk takibini yapacaktır.
- Borç ve ödeme takibini gerçekleştirecektir.
- Gider kayıtlarını tutacaktır.
- Personel ve yönetici bilgilerini yönetecektir.
- Gelir istatistiklerini gösterecektir.

Sistem hangi ortamda çalışacak?

- Windows tabanlı masaüstü ortamda çalışacaktır.
- Windows Forms arayüzü ile kullanılacaktır.
- SQL Server veritabanı ile bağlantılı olacaktır.
- Tek bilgisayarda ya da yerel ağ ortamında kullanılmaya uygun olacaktır.

## 2. Paydaş Analizi

Paydaş analizi, sistemden doğrudan ya da dolaylı biçimde etkilenen kişi ve grupların belirlenmesini ifade eder. Bir yazılım geliştirilirken gereksinimlerin doğru çıkarılabilmesi için önce sistemle ilişkili tüm paydaşların tanımlanması gerekir. Çünkü sistemin nasıl çalışacağı, büyük ölçüde bu paydaşların ihtiyaçlarına göre şekillenir.

Bu projede yer alan başlıca paydaşlar şunlardır:

**Birincil kullanıcılar**

- **Yurt yöneticisi:** Sistemin genel kullanımından sorumludur. Öğrenci, personel, ödeme, gider ve yönetici işlemlerini kontrol eder.
- **Kayıt görevlisi:** Yeni öğrenci kayıtlarını oluşturur, öğrencilerin kişisel ve iletişim bilgilerini sisteme girer.
- **Ödeme görevlisi:** Öğrencilerin borç durumlarını takip eder ve yapılan ödemeleri sisteme işler.

**İkincil kullanıcılar**

- **Öğrenciler:** Oda, kayıt ve ödeme bilgilerinin sistemde tutulmasından doğrudan etkilenir.
- **Veliler:** Öğrencinin iletişim ve ödeme bilgilerinin düzenli biçimde takip edilmesinden dolaylı olarak etkilenir.
- **Yurt personeli:** Kendi personel bilgilerinin sistemde tutulması nedeniyle sistemin dolaylı paydaşları arasında yer alır.

**Diğer paydaşlar**

- **Teknik destek veya sistem yöneticisi:** Kurulum, veritabanı bağlantısı ve teknik sorunlarla ilgilenir.
- **Kurum yönetimi veya işletme sahibi:** Yurdun genel işleyişini, gelir-gider durumunu ve kayıt düzenini bu sistem üzerinden daha sağlıklı takip edebilir.

## 3. Fonksiyonel Gereksinimler

Fonksiyonel gereksinimler, sistemin hangi işlemleri yapması gerektiğini ifade eder. Bu gereksinimler sistemin davranışlarını ve kullanıcıya sunduğu işlevleri açıklar.

- Sistem, yönetici kullanıcı adı ve şifre bilgileri ile giriş yapılmasını sağlamalıdır.
- Sistem, hatalı giriş denemelerinde kullanıcıya uyarı mesajı göstermelidir.
- Sistem, giriş yapıldıktan sonra ana ekranda öğrenci listesini görüntülemelidir.
- Sistem, öğrencilerin numara, ad, soyad ve oda bilgilerini listeleyebilmelidir.
- Sistem, yeni öğrenci kaydı oluşturulmasına izin vermelidir.
- Sistem, öğrenci kaydı sırasında ad, soyad, TC kimlik numarası, telefon, doğum tarihi, bölüm, e-posta, oda numarası, veli adı soyadı, veli telefonu ve adres bilgilerini kaydetmelidir.
- Sistem, yeni öğrenci kaydı oluşturulduğunda ilgili öğrenci için borç kaydı da açmalıdır.
- Sistem, kayıt sırasında yalnızca dolmamış odaları seçilebilir olarak göstermelidir.
- Sistem, öğrenci bir odaya yerleştirildiğinde oda doluluk bilgisini güncellemelidir.
- Sistem, öğrenci listesinden seçilen kaydı düzenleme ekranına aktarabilmelidir.
- Sistem, öğrencinin mevcut bilgilerini güncelleyebilmelidir.
- Sistem, bölüm ekleme işlemini desteklemelidir.
- Sistem, bölüm silme işlemini desteklemelidir.
- Sistem, bölüm bilgilerinin güncellenmesini sağlamalıdır.
- Sistem, öğrencilerin kalan borç bilgilerini listeleyebilmelidir.
- Sistem, yapılan ödemeyi sisteme kaydetmeli ve kalan borç tutarını güncellemelidir.
- Sistem, alınan ödemeleri kasa kaydı olarak saklamalıdır.
- Sistem, elektrik, su, doğalgaz, internet, gıda, personel ve diğer gider kalemlerini sisteme kaydedebilmelidir.
- Sistem, gider listesini görüntüleyebilmelidir.
- Sistem, seçilen gider kaydını güncelleyebilmelidir.
- Sistem, personel ekleme işlemini desteklemelidir.
- Sistem, personel listesini görüntüleyebilmelidir.
- Sistem, seçilen personel kaydını silebilmelidir.
- Sistem, yönetici hesaplarını listeleyebilmelidir.
- Sistem, yeni yönetici hesabı ekleyebilmelidir.
- Sistem, mevcut yönetici hesabını silebilmelidir.
- Sistem, kasadaki toplam ödeme tutarını gösterebilmelidir.
- Sistem, seçilen aya göre toplam gelir bilgisini hesaplayıp görüntüleyebilmelidir.
- Sistem, ana ekranda tarih ve saat bilgisini güncel olarak göstermelidir.

## 4. Fonksiyonel Olmayan Gereksinimler

Fonksiyonel olmayan gereksinimler, sistemin hangi işleri yaptığıyla değil, bu işleri **nasıl** yaptığıyla ilgilidir. Bu gereksinimler; performans, güvenlik, kullanılabilirlik, güvenilirlik ve uyumluluk gibi kalite özelliklerini kapsar.

### 4.1 Performans

- Sistem, normal kullanım koşullarında temel ekran geçişlerini ve veri sorgularını birkaç saniye içinde tamamlamalıdır.
- Sistem, öğrenci ve ödeme listelerini beklemeye neden olmayacak şekilde görüntüleyebilmelidir.

### 4.2 Güvenlik

- Sistem, yalnızca yetkili kullanıcıların giriş yapmasına izin vermelidir.
- Sistem, öğrenci, veli, personel ve yönetici bilgilerini güvenli biçimde saklamalıdır.
- Sistem, kritik işlemlere yetkisiz erişimi engellemelidir.

### 4.3 Kullanılabilirlik

- Sistem, sade ve anlaşılır bir masaüstü arayüze sahip olmalıdır.
- Menü isimleri ve işlem butonları kullanıcı tarafından kolay anlaşılabilir olmalıdır.
- Veri giriş alanları açık ve düzenli biçimde yerleştirilmiş olmalıdır.

### 4.4 Güvenilirlik

- Sistem, veritabanı bağlantısında sorun oluştuğunda kullanıcıya anlaşılır bir hata mesajı göstermelidir.
- Sistem, uzun süreli kullanımda kararlı çalışmalı ve temel işlemler sırasında çökme oluşturmamalıdır.
- Sistem, veri kaybını önlemek amacıyla yedeklemeye uygun bir yapıda olmalıdır.

### 4.5 Uyumluluk

- Sistem, Windows işletim sistemi üzerinde sorunsuz çalışmalıdır.
- Sistem, SQL Server veritabanı ile uyumlu biçimde çalışmalıdır.
- Sistem, yurt yönetiminde kullanılan masaüstü bilgisayarlarda rahatlıkla kullanılabilecek yapıda olmalıdır.

## 5. Genel Değerlendirme

Hazırladığım bu gereksinim analizi doğrultusunda, Yurt Kayıt Sistemi'nin yalnızca öğrenci kayıt işlemlerini yapan bir uygulama olmadığı açıkça görülmektedir. Sistem; kayıt, oda yerleştirme, borç takibi, ödeme alma, gider yönetimi, personel işlemleri ve gelir istatistikleri gibi birçok süreci bir arada yürütebilmektedir. Bu durum, projenin yurt yönetiminde günlük işleri kolaylaştıran bütünleşik bir otomasyon sistemi olduğunu göstermektedir.

Bana göre bu sistemin en önemli katkısı, bilgilerin tek merkezde toplanmasını sağlamasıdır. Böylece hem zaman kaybı azalmakta hem de işlemler daha düzenli bir şekilde yürütülebilmektedir. İlerleyen aşamalarda sisteme raporlama, yedekleme, yetki seviyeleri, öğrenci silme ve daha gelişmiş güvenlik önlemleri eklenerek proje daha da güçlü hâle getirilebilir.
