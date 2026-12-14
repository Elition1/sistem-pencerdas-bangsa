# System Card — ECO-CLASS

**Jenis sistem:** prototipe sistem pendukung keputusan berbasis aturan (*rule-based*), bukan model machine learning.  
**Versi/runtime:** prototipe kelas, .NET 10.  
**Tim:** lengkapi nama tiga anggota dan penanggung jawab.

## Tujuan dan penggunaan yang dimaksud

ECO-CLASS mendemonstrasikan keputusan awal tentang ventilasi ruang kelas dari input suhu, CO₂, jumlah penghuni, dan status sensor/kipas. Pengguna yang dituju dalam simulasi adalah operator atau pengelola ruang yang memasukkan kondisi secara manual. Hasil hanya rekomendasi simulasi untuk pembelajaran.

## Input, mekanisme, dan output

Input: suhu (−10 sampai 50°C), CO₂ nonnegatif, jumlah penghuni nonnegatif atau tidak diketahui, status sensor/kipas (`1`, `0`, atau tidak diketahui), serta ACK dan RPM kipas saat ventilasi direkomendasikan.

Agen memakai aturan berurutan: sensor harus valid; status kipas harus valid; data penghuni diperiksa; bila penghuni lebih dari nol dan suhu ≥29°C atau CO₂ ≥1000 ppm, ventilasi direkomendasikan. Ventilasi hanya terkonfirmasi jika ACK `OK` dan RPM >0. Data sensor tidak valid menghasilkan `VERIFY_SENSOR`; kipas bermasalah/tidak diketahui atau feedback gagal menghasilkan `ESCALATE_TECH`; ruang kosong menghasilkan `ECO_IDLE`; kondisi normal menghasilkan `MONITOR`. Program menampilkan keputusan, penjelasan, dan state log.

## Kemampuan dan evaluasi

Program menjalankan aturan atas input baru, memvalidasi rentang/nilai yang dikenal, menangani nilai tidak diketahui, membaca dataset awal, dan menampilkan trace. Pada pengujian 14 Desember 2026, enam baris dataset cocok dengan expected (6/6); runner skenario menghasilkan 14 lulus dari 14. Angka ini hanya menunjukkan kecocokan terhadap expected pada skenario simulasi tersebut, bukan akurasi dunia nyata.

## Batasan dan risiko

Program tidak membaca sensor, tidak mengirim perintah ke kipas, dan tidak memeriksa apakah aliran udara benar-benar terjadi. Dataset berisi enam baris; ambang aturan merupakan asumsi tugas dan belum divalidasi untuk penggunaan nyata. Sensor salah/tidak tersedia dapat membuat rekomendasi keliru; validasi meminta pemeriksaan sensor, sedangkan kipas atau feedback gagal dieskalasikan ke teknisi. ACK dan RPM positif hanya menunjukkan feedback simulasi, bukan bukti kualitas ventilasi. Jumlah penghuni berupa hitungan tanpa identitas; hindari menambah data pribadi. Keputusan nyata memerlukan pemeriksaan dan persetujuan manusia.

**Data:** `K01_ECO_CLASS.csv`, dataset awal yang diberikan untuk proyek; enam record tanpa nama/identitas personal.  
**Dependensi:** .NET SDK 10; proyek tidak mendeklarasikan paket pihak ketiga.  
**Penggunaan AI/sumber luar:** lengkapi sesuai sumber yang benar-benar digunakan tim.  
**Kontribusi:** lengkapi log perubahan, fungsi, dan tes untuk masing-masing dari tiga anggota.
