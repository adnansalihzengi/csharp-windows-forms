# C# Windows Forms çalışmaları

Meslek lisesindeki programlama dersinde yazdığımız Windows Forms uygulamaları. Projelere hocamızın verdiği dosyalar üzerinde derste çalıştık. Öğrenci adları uydurmadır, kart görselleri sonradan yeniden çizildi.

*C# Windows Forms exercises from my vocational high school programming class, built on files provided by our teacher.*

## Projeler

### Bul Karayı Al Parayı
Üç karttan doğru olanı bulma oyunu. 20 saniye içinde en çok puanı toplamaya çalışırsın.
Konular: `Timer`, `PictureBox`, `Random`

![Bul Karayı Al Parayı](ekran/bul-karayi.png)

### Marmaray Bilet Ücreti
Biniş ve iniş durağına göre durak sayısını bulur, yolcu ve öğrenci sayısından toplam ücreti hesaplar. Ücretler dersin yapıldığı döneme aittir.
Konular: `ComboBox`, `RadioButton`, koşullar, hatalı giriş kontrolü

![Marmaray Bilet Ücreti](ekran/marmaray.png)

### Öğrenci Kayıt
Numarayla öğrenci arar, bilgilerini gösterir ve günceller.
Konular: `ListView`, sınıf yazma, özellikler (property)

![Öğrenci Kayıt](ekran/ogrenci-kayit.png)

### Grup Dağıtıcı
Sınıf listesini rastgele iki gruba böler, öğrencileri gruplar arasında taşır.
Konular: `ListBox`, `Random`

![Grup Dağıtıcı](ekran/grup-dagitici.png)

### Alıştırmalar
`Alistirmalar` klasöründe ListBox ve ComboBox üzerine üç küçük örnek var.

## Eksikler
- **Bul Karayı Al Parayı:** Açılmış karta tekrar basınca puan yine artıyor.
- **Öğrenci Kayıt:** Ekleme, silme ve kayıtlar arasında gezme düğmeleri henüz çalışmıyor.
- **Grup Dağıtıcı:** Gruptaki eleman sayısı güncellenmiyor.

## Çalıştırma
Visual Studio ile ilgili klasördeki `.sln` dosyasını aç ve F5'e bas. .NET Framework 4.7.2 gerekir.
