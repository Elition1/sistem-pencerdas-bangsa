# Risk Register — ECO-CLASS

| Risiko | Dampak | Kontrol yang ada | Risiko tersisa / tindak lanjut |
| --- | --- | --- | --- |
| Sensor suhu/CO₂ tidak valid atau data tidak tersedia | Keputusan ventilasi bisa salah | Validasi nilai; `VERIFY_SENSOR` saat data sensor tidak valid/tidak diketahui | Input konsol suhu dan CO₂ wajib diisi; sistem belum menguji sensor fisik. Pertahankan keputusan manusia. |
| Kipas tidak bekerja meski ACK diterima | Kebutuhan ventilasi tidak terpenuhi | Feedback mensyaratkan `ACK=OK` dan `fan_rpm > 0`; selain itu `ESCALATE_TECH` | RPM positif tidak membuktikan aliran udara atau penurunan CO₂. Pemeriksaan teknisi tetap diperlukan. |
| Ambang tetap (29°C dan 1000 ppm) tidak sesuai konteks ruang | Tindakan bisa terlalu cepat atau terlambat | Ambang ditampilkan sebagai konstanta dan dijelaskan sebagai aturan simulasi | Belum ada validasi ahli atau data lapangan. Jangan gunakan sebagai kendali nyata tanpa peninjauan. |
| Data penghuni dipakai berlebihan | Risiko privasi | Program hanya memakai jumlah penghuni; dataset tidak memiliki nama/identitas | Jangan menambahkan identitas atau pelacakan individu tanpa kebutuhan dan perlindungan yang jelas. |

**Pengawasan manusia:** hasil program hanya rekomendasi simulasi. Operator/teknisi menilai kondisi dan menentukan tindakan nyata.  
**Pemilik risiko dan tanggal tinjau:** lengkapi nama anggota tim dan tanggal pembaruan sebelum pengumpulan.
