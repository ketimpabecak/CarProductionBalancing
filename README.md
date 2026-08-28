# Production Balancing API - Backend Assessment

Candidate Token: VEH-Jerry_CODE
Track: Back-end
Runtime: .NET 8.0
Database: SQLite (Embedded, no external setup required)

****Struktur Project****

<img width="382" height="458" alt="Screenshot 2026-08-29 020442" src="https://github.com/user-attachments/assets/94b6798f-5ef0-4104-93dc-e79806296425" />


**Case 1**

Test 1:

    FUNCTION Balance(rencanaAwal)
        // Validasi input (memastikan tidak 0 atau negatif)
        FOR setiap nilai dalam rencanaAwal DO
            IF nilai < 0 THEN
                TAMPILKAN "Tidak boleh negatif"
                STOP
            ENDIF
        ENDFOR
    
        // Hitung total input
        total ← 0
        FOR i ← 0 TO panjang(rencanaAwal) - 1 DO
            total ← total + rencanaAwal[i]
        ENDFOR
    
        // Cari slot aktif (nilai > 0)
        slotAktif ← list kosong
    
        FOR i ← 0 TO panjang(rencanaAwal) - 1 DO
            IF rencanaAwal[i] > 0 THEN
                TAMBAHKAN i ke slotAktif
            ENDIF
        ENDFOR
    
        jumlahAktif ← jumlah elemen pada slotAktif
    
        // Edge case: Semua nol
        IF jumlahAktif = 0 THEN
            RETURN rencanaAwal
        ENDIF
    
        // Hitung nilai dasar dan sisa
        nilaiDasar ← total DIV jumlahAktif
        sisa ← total MOD jumlahAktif
    
        // Urutkan slot aktif(Prioritas: Nilai awal terbesar dan jika nilai sama diurutkan berdasarkan index terkecil)
        URUTKAN slotAktif berdasarkan:
            1. rencanaAwal[index] menurun
            2. index menaik
    
        // Buat hasil akhir
        hasil ← array baru berukuran sama dengan rencanaAwal
        ISI semua elemen hasil dengan 0
    
        FOR i ← 0 TO jumlahAktif - 1 DO
            indexSlot ← slotAktif[i]
    
            IF i < sisa THEN
                hasil[indexSlot] ← nilaiDasar + 1
            ELSE
                hasil[indexSlot] ← nilaiDasar
            ENDIF
        ENDFOR
    
        RETURN hasil
    END FUNCTION

Test 2:
- Jalankan dotnet run di folder BalancingConsole

Test 3,4, dan 5 (Menguji pure function, invariants, dan edge cases):
- Jalankan dotnet test di folder BalancingAlgorithm.Test

**Case 2**
- Jalankan dotnet run di folder BalancingApi
- Buka browser dan akses Swagger UI untuk dokumentasi dan testing interaktif
- request post dapat menggunakan JSON berikut
          {
              "requestCode": "VEH-JERRY_CODE",
              "candidateToken": "VEH-JERRY",
              "slots": [
                { "slotOrder": 1, "slotName": "Senin", "originalQuantity": 4 },
                { "slotOrder": 2, "slotName": "Selasa", "originalQuantity": 5 },
                { "slotOrder": 3, "slotName": "Rabu", "originalQuantity": 1 },
                { "slotOrder": 4, "slotName": "Kamis", "originalQuantity": 7 },
                { "slotOrder": 5, "slotName": "Jumat", "originalQuantity": 6 },
                { "slotOrder": 6, "slotName": "Sabtu", "originalQuantity": 4 },
                { "slotOrder": 7, "slotName": "Minggu", "originalQuantity": 0 }
              ]
            }
- Integration Test (Menguji alur API dari request hingga persistence) dapat dites dengan menjalankan dotnet test di folder BalancingApi.IntegrationTest

**Case 3**
- File dapat diakses di dalam folder BalancingApi/Scripts/Case3.sql


**Asumsi & Trade-offs**
Database Case 2: Saya menggunakan SQLite agar assessor dapat langsung menjalankan dan menguji aplikasi tanpa perlu menginstal dan mengonfigurasi SQL Server/PostgreSQL. Namun, arsitektur EF Core memungkinkan perpindahan ke RDBMS lain hanya dengan mengubah Connection String.
Jumlah Slot: Algoritma tidak di-hardcode untuk 7 hari. Ia dapat menerima array dengan panjang N slot apa pun.
Tipe Data: Menggunakan int untuk quantity. Asumsi bisnis adalah nilai produksi tidak akan melebihi batas int.MaxValue (2.147.483.647).
Status: Field Status pada tabel Planning diisi dengan 'SUCCESS', 'FAILED', atau 'IDEMPOTENT' untuk memudahkan tracking di history query.
