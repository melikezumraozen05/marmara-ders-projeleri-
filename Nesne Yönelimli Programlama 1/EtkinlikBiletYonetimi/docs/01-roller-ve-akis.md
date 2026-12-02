# 1. Roller ve Akış

## Roller

| Rol | Ne yapar? | Kullandığı ekranlar |
|---|---|---|
| **Organizatör** | Mekanları tanımlar (ad, adres, kapasite). Etkinlik oluşturur, günceller, siler (tür, tarih, mekan, kapasite, temel fiyat). Doluluk ve gelir raporlarını görür. | Mekan tanımlama, Etkinlik listeleme, Raporlar |
| **Gişe görevlisi** | Katılımcıyı kaydeder ya da kayıtlı katılımcıyı bulur. Bilet satar (VIP/standart, koltuk, öğrenci indirimi). Etkinlik günü girişte bilet kontrolü yapar. | Bilet satış, Giriş kontrolü |
| **Katılımcı** | Bilet satın alır, bilet numarasıyla etkinliğe girer. Sistemi kendisi kullanmaz; işlemleri gişe görevlisi onun adına yapar. | – |

## Ana akış

```mermaid
flowchart LR
    A["Organizatör<br/>mekan ve etkinlik oluşturur"] --> B["Gişe görevlisi<br/>katılımcıyı kaydeder"]
    B --> C{"Etkinlik geçmişte mi?"}
    C -- Evet --> X["Satış yapılamaz"]
    C -- Hayır --> D{"Kapasite dolu mu?"}
    D -- Evet --> Y["Satış reddedilir<br/>(KapasiteDoluException)"]
    D -- Hayır --> E["Fiyat hesaplanır,<br/>bilet no üretilir (TKT-0001)"]
    E --> F["Etkinlik günü<br/>giriş kontrolü"]
    F --> G{"Bilet geçerli ve<br/>daha önce kullanılmamış mı?"}
    G -- Evet --> H["Giriş onaylandı"]
    G -- Hayır --> Z["Giriş reddedildi"]
```

### 1. Etkinlik oluşturma (Organizatör)
1. Mekan yoksa önce mekan tanımlanır.
2. Etkinlik bilgileri girilir: ad, tür (Konser / Tiyatro / Seminer), tarih, mekan, kapasite, temel fiyat.
3. Türe özel bilgi girilir: konserde sanatçı, tiyatroda yönetmen, seminerde konuşmacı.
4. Etkinlik kapasitesi mekan kapasitesinden büyük olamaz.

### 2. Bilet satışı (Gişe görevlisi)
1. Etkinlik seçilir.
2. Katılımcı e-posta ile aranır, kayıtlı değilse yeni kayıt açılır.
3. Türe göre seçim yapılır: konserde VIP/standart, tiyatroda koltuk, seminerde öğrenci mi.
4. Fiyat hesaplanır, bilet kaydedilir, bilet numarası katılımcıya verilir.

### 3. Giriş kontrolü (Gişe görevlisi)
1. Bilet numarası girilir.
2. Bilet bu etkinliğe aitse ve daha önce kullanılmamışsa giriş onaylanır, giriş saati kaydedilir.
3. Aksi halde giriş reddedilir ve nedeni gösterilir.

## İş kuralları

| # | Kural | Uygulanacağı hafta |
|---|---|---|
| 1 | Kapasite dolduysa bilet satılamaz (`KapasiteDoluException`). | Hafta 3 |
| 2 | Konserde VIP bilet temel fiyatın 2 katıdır. | Hafta 3 |
| 3 | Tiyatroda koltuk numarası zorunludur ve aynı koltuk iki kez satılamaz. | Hafta 3 |
| 4 | Seminerde öğrenci bileti %50 indirimlidir. | Hafta 3 |
| 5 | Bir bilet ile yalnızca bir kez giriş yapılabilir. | Hafta 4 |
| 6 | Geçmiş tarihli etkinliğe bilet satılamaz. | Hafta 5 |
| 7 | E-posta formatı kontrol edilir ve aynı e-posta iki kez kaydedilemez. | Hafta 5 |
| 8 | Etkinlik kapasitesi, mekan kapasitesini aşamaz. | Hafta 2 |

> Fiyat oranları (2 kat, %50) taslaktır; Hafta 3'te kesinleşecektir.
