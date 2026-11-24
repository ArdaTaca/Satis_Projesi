# Satış Projesi (C# + SQL Server)

C# Windows Forms ve SQL Server ile yapılmış basit bir satış uygulaması.

## Özellikler
- Ürün, müşteri ve firma ComboBox'tan seçilir (DisplayMember / ValueMember).
- Ürün seçilince satış fiyatı otomatik gelir.
- Adet girilir, stok kontrol edilir ve satış kaydedilir.
- Satış sonrası ürün stoğu adet kadar düşer.
- Yapılan satışlar tabloda (DataGridView) listelenir.

## Veritabanı
`SATIS_proje` veritabanı ve tabloları:
- **URUNLER** — ID, AD, ALISFIYAT, SATISFIYAT, STOK
- **MUSTERİLER** — ID, ADSOYAD
- **PERSONELLER** — ID, AD
- **FIRMALAR** — ID, AD
- **HAREKETLER** — HAREKETID, URUN, MUSTERI, PERSONEL, FIRMA, ADET, FİYAT
- **Projee** (saklı yordam) — satışları ürün, müşteri, personel ve firma adlarıyla listeler

## Çalıştırma
1. SQL Server'da `SATIS_proje` veritabanını oluşturun.
2. `Form2.cs` içindeki bağlantı satırında sunucu adını kendi bilgisayarınıza göre değiştirin.
3. `Satisproje_sql.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın.
