# FNF Overlay — Değişiklik Günlüğü

Bu günlük, **v0.0.1a** temel sürümünden sonra yapılan ve mevcut **v1.1.2** derlemesine ulaşan değişiklikleri özetler.

## v1.1.2

### Eklendi
- **Yeni Tema Seçenekleri:** Ayarlar paneline **Vibrix Apocalypse** ve **Vibrix Apocalypse Scrapped** temaları eklendi.
- **Özel Tema Animasyonları:** `AnimationController` içerisine Vibrix Apocalypse için yükselen kıyamet kıvılcımları ve tehlike parlaması; Scrapped teması için ise paslı tarama çizgileri ve hurda parazit efektleri eklendi.

### İyileştirildi
- Ayarlar panelindeki tema kartı düzeni ve pencere yüksekliği 8 temayı destekleyecek şekilde genişletildi.
- `SettingsPanel` penceresine çift tamponlama (`DoubleBuffered`) eklenerek ekran yenileme sırasındaki titreme (flicker) sorunu giderildi ve küçük ekranlara tam sığan kompakt yerleşime geçildi.
- Yapımcı kartı ve kapanış ekranındaki eski sürüm etiketleri güncel sürümle eşitlendi.

### Düzeltildi
- Ayarlar paneli açılırken uygulama ikonunun okunamamasından kaynaklanan `ArgumentOutOfRangeException` çökme hatası giderildi.

## v1.1.1

### Eklendi
- **Prism Crew Kod İmzalama:** Derlenen uygulamaya Prism Crew dijital kod imzası eklendi.

### İyileştirildi
- Proje dosyaları ve derleme yapılandırması güncellendi, derleme süreci iyileştirildi.
- Küçük hata düzeltmeleri ve genel proje bakımı yapıldı.

## v0.0.7

### Eklendi
- **Ayarlar paneli:** Oyun tuşlarını ve temayı uygulama içinden değiştirme; ayarları `%AppData%\FNFOverlay\settings.ini` dosyasına kaydetme.
- **Altı ayrı tuş ayarı:** Sol, Aşağı, Taunt, Yukarı, Sağ ve Dodge. Dodge varsayılan olarak `Space` tuşuna atanır.
- **Alt + S kısayolu:** Ayarlar panelini açıp kapatır.
- **Tema seçenekleri:** BFAli, BFLec, Siyah-Beyaz, Sarı-Kırmızı, Açık Mavi-Kırmızı ve Corruption.
- **Ortak tema paleti:** Overlay, ayarlar, yükleme, bilgi, yapımcı ve veda panellerinde seçilen temanın renkleri kullanılır.
- **Tema animasyonları:** Yeni `AnimationController` ile tüm temalara hareketli ışık bantları, desenler ve parçacık efektleri eklendi. Corruption temasında ayrıca siyah-kırmızı glitch efektleri bulunur.
- **Uzun nota (sustain) göstergesi:** Bir tuş basılı tutulduğunda nota gövdesi uzar. Kısa basışta normal nota gösterilir; uzun nota eşiği sabit 8 oyun karesidir.
- **Desteklenen oyun listesi:** Friday Night Funkin', Psych Engine, Prism Engine, Further Engine, Codename Engine, Kade Engine ve diğer oyun adları `config\supported_games.json` dosyasından okunur.
- **Tek EXE desteği:** Desteklenen oyun listesi ve uygulama ikonu derleme sırasında EXE içine gömülür. Yanında JSON dosyası bulunmasa da gömülü liste kullanılabilir.
- **Bilgi panelinde** kısayollar ve yapılandırılmış oyun tuşlarının gösterilmesi.

### İyileştirildi
- Borderless tasarımlı ayarlar paneli, tema kartları, tuş yakalama kontrolleri ve kapatma düğmesi eklendi.
- Loading, bilgi, yapımcı ve veda panellerinin görsel tasarımı ve tema uyumu geliştirildi.
- Tuş göstergelerine basılı tutma sırasında tekrarlı nota başları üretmek yerine sustain animasyonu eklendi.
- Ayarlar ve tema tercihleri kalıcı hale getirildi; önceki beş tuşlu ayar dosyaları yeni Dodge tuşuna uyumlu şekilde taşınır.
- Tam ekranda katmanlı overlay çizimi için alfa biçimi düzeltildi. Overlay aynı konumdayken gereksiz pencere taşıma çağrıları azaltıldı.
- Ayarlar paneli etkin ekranın kullanılabilir boyutuna göre sığar; küçük ekranlarda içerik kaydırılabilir. Ana FNF overlay'i orijinal 334×320 boyutunda kalır.
- `B.bat` ve `D.bat` derleme listeleri yeni kaynak dosyaları ve gömülü kaynaklarla güncellendi.

### Düzeltildi
- Ayarlar panelindeki tuş adlarının ve satır içeriklerinin görünmemesine neden olan kontrol yerleşimi sorunu giderildi.
- Ayarlar kısayolu ve bilgi metinleri `Alt + S` ile tutarlı hale getirildi.
- Orta yön göstergesi kaldırılarak Taunt tuşu olarak düzenlendi.
- Kısa tuş basışlarının uzun nota olarak görünmesi engellendi.
- Ayarlar paneli kapandığında animasyon zamanlayıcısının durması sağlandı.
