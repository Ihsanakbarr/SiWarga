# Progres database SiWarga

Diperbarui pada 29 Desember 2026. Nama tabel mengikuti kamus data SDD V2 kelompok.

| No tahap | Nama tahapan | Selesai |
|---|---|---|
| 1 | Akun dan Data Warga — roles, warga, users | Selesai |
| 2 | Dashboard dan Pengumuman — pengumuman | Selesai |
| 3 | Bantuan Sosial — bansos, penerima_bansos | Selesai |
| 4 | Galeri dan Denah RT — galeri, denah_lokasi | Selesai |
| 5 | Sapa Pak RT dan Janji Temu — janji_temu | Selesai |
| 6 | Kas RT — kas_transaksi | Selesai |
| 7 | E-Surat — jenis_surat, permohonan_surat, dokumen_surat | Belum |
| 8 | Inventaris dan Peminjaman — inventaris, peminjaman_inventaris | Belum |
## Hasil pengujian tahap 4

- Build solusi berhasil dengan 0 error. Dua peringatan NU1902/NU1903 paket transitif System.Security.Cryptography.Pkcs 9.0.4 masih ada.
- Pemeriksaan model SQL Server dan snapshot migrasi lolos. Migrasi tahap 4 hanya menambah dua tabel sesuai SDD.
- Migrasi telah dipasang pada LocalDB SiWargaDB. Kedua tabel terlihat di SQL Server Object Explorer. Aplikasi berhasil dijalankan kembali melalui F5.
- Uji integrasi menggunakan database dan direktori media terpisah, melalui tests/Gallery-Smoke.ps1, lolos untuk tambah/edit/hapus foto dan lokasi, ganti gambar denah, pembacaan warga, penolakan foto kosong/palsu/lebih dari 5 MB, encoding teks, konfirmasi hapus, CSRF, serta pembersihan berkas foto lama.
- Uji regresi akun, pengumuman, dan bansos di skrip yang sama lolos.

| Peran | Metode uji tahap 4 | Hasil akses saat ini |
|---|---|---|
| Admin RT | Login dan permintaan HTTP ke aplikasi dengan SQL Server | Mengelola dokumentasi, gambar denah, dan lokasi |
| Warga | Login dan permintaan HTTP ke aplikasi dengan SQL Server | Membaca denah/galeri; GET dan POST pengelolaan admin ditolak |
| Belum login | Permintaan HTTP tanpa cookie | Halaman warga/admin dan foto galeri mengharuskan login |
| Bendahara RT | Evaluasi kebijakan ASP.NET di tests/SchemaCheck | Ditolak dari pengelolaan galeri/denah dan media; login/kewenangan khusus belum diterapkan |
| Superadmin | Evaluasi kebijakan ASP.NET di tests/SchemaCheck | Ditolak dari pengelolaan galeri/denah dan media; login/kewenangan khusus belum diterapkan |

Peran inventaris khusus belum dibuat. Pembagian kewenangan pengurus ditunda sesuai keputusan pengguna. Uji kebijakan role berbeda dari uji login dan alur lengkap; keduanya harus dilaporkan terpisah pada tahap berikutnya.

Integrasi tahap 4 tersedia di Admin RT → Dokumentasi/Denah RT dan Warga → Denah & Galeri. Gambar disimpan di App_Data/Media; galeri.path_foto menyimpan nama berkas. denah_lokasi berisi nama, kategori, dan deskripsi lokasi, tanpa koordinat sesuai SDD.

## Pengujian tahap 5

Build berhasil dengan dua peringatan paket transitif yang sama. Uji SQL Server pada database SiWargaJanjiUji terpisah lolos untuk pengajuan dua akun, pemisahan riwayat, penolakan pemalsuan pemilik/status, tanggal lampau, keperluan kosong, duplikat aktif, benturan waktu mulai, persetujuan, jadwal ulang, penyelesaian, penolakan, akses warga/admin/anonim, dan CSRF. Regresi tahap 1–4 juga lolos. Kebijakan ASP.NET untuk empat role diperiksa melalui SchemaCheck; login Bendahara/Superadmin tetap belum diterapkan.

Sapa Pak RT pada tahap ini adalah keperluan dengan usulan jadwal dalam janji_temu, sesuai enam kolom SDD. Percakapan/balasan teks terpisah memerlukan perincian skema lebih lanjut.

## Pengujian tahap 6

Tabel kas_transaksi sudah dipasang di SiWargaDB melalui migrasi 20261229000400_CashTransactions. Delapan kolom mengikuti SDD V2 Tabel 13; keterangan TEXT direpresentasikan sebagai varchar(max) SQL Server.

Build Release lulus 0 error (dua peringatan paket transitif NU1902/NU1903 yang sudah ada). SchemaCheck membuktikan snapshot cocok dengan migrasi dan skema akun lama tetap utuh. Uji integrasi tests/Appointment-Smoke.ps1 memakai database SQL Server LocalDB terisolasi: pemasukan, pengeluaran, saldo awal dan akhir lintas periode, validasi nominal, jenis, tanggal dan konfirmasi, bukti transaksi, encoding, pemalsuan id_user, CSRF serta regresi tahap 1–5 lulus.

| Peran | Uji tahap 6 | Hasil |
|---|---|---|
| Admin RT | Login dan HTTP | Menambah transaksi setelah verifikasi, membaca bukti transaksi |
| Warga | Login dan HTTP | Membaca ringkasan per bulan; penambahan transaksi/bukti ditolak |
| Anonim | HTTP | Login diwajibkan |
| Bendahara RT | Pemeriksaan kebijakan ASP.NET | Belum diizinkan oleh kebijakan Admin RT; login khusus ditunda |
| Superadmin | Pemeriksaan kebijakan ASP.NET | Belum diizinkan oleh kebijakan Admin RT; login khusus ditunda |

SDD tidak menyediakan kolom status verifikasi. Untuk memenuhi SRS tanpa menambah kolom, pengurus wajib memeriksa dan mengonfirmasi transaksi sebelum disimpan; transaksi yang belum dikonfirmasi tidak masuk database maupun ringkasan. Tidak ada data contoh yang dimasukkan ke database asli. Proses verifikasi terpisah antarpetugas perlu skema tambahan bila kelompok menghendakinya. Pembagian hak akses Bendahara RT dan Superadmin tetap tahap lanjutan.
