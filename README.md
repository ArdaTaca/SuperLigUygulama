# Süper Lig Fikstür Uygulaması

C# Windows Forms ve SQL Server ile yaptığım basit bir lig uygulaması. Takımlar veritabanına ekleniyor, ardından tüm takımların birbiriyle bir kez karşılaştığı haftalık fikstür otomatik oluşturuluyor.

## Özellikler

- Takım ekleme ve silme
- Tek tıkla fikstür oluşturma (round-robin / döner sistem)
- Takım sayısı tek ise bir "BAY" eklenir, BAY'a denk gelen takım o hafta maç yapmaz
- Fikstür hafta sırasına göre ev sahibi ve deplasman takım adlarıyla listelenir
- Fikstür yeniden oluşturulduğunda eski maçlar silinir

## Kullanılanlar

- C# / Windows Forms (.NET Framework)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter, SqlDataReader)

## Veritabanı

Veritabanının adı `SuperLig`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLTAKIMLAR | ID, AD |
| TBLMACLAR | ID, HAFTA, EVSAHIBIID, DEPLASMANID, EVSAHIBIGOL, DEPLASMANGOL |

## Fikstür nasıl oluşturuluyor?

1. Tüm takımların ID'leri listeye alınır, sayı tek ise listeye `0` (BAY) eklenir.
2. `n` takım için `n - 1` hafta oluşturulur.
3. Her hafta listenin baştaki takımı sondakiyle, ikinci takım sondan ikinciyle eşleşir.
4. Hafta bitince ilk takım sabit kalır, sondaki takım 2. sıraya taşınır ve döngü devam eder.

## Çalıştırma

1. SQL Server'da `SuperLig` veritabanını ve yukarıdaki tabloları oluşturun.
2. `Form1.cs` içindeki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `SuperLigUygulama.sln` dosyasını Visual Studio ile açıp çalıştırın.
