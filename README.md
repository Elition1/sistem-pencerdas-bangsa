# ECO-CLASS

ECO-CLASS adalah prototipe program konsol berbasis C# untuk membantu menentukan tindakan ventilasi ruang kelas berdasarkan data kondisi ruangan. Program menerapkan aturan keputusan berurutan, mencatat state yang dilalui, lalu memeriksa feedback kipas jika ventilasi direkomendasikan.

Program ini berjalan sebagai simulasi. Data sensor dan feedback kipas dimasukkan secara manual. Namun, aplikasi belum terhubung ke sensor, kipas, atau perangkat keras sungguhan.

## Tujuan

- Mendemonstrasikan sistem cerdas berbasis aturan (*rule-based system*).
- Menentukan tindakan berdasarkan suhu, CO₂, jumlah penghuni, dan validitas sensor serta kipas.
- Menunjukkan prioritas aturan, jejak state, dan verifikasi feedback setelah tindakan ventilasi.

## Apa yang dilakukan program?

Program meminta data kondisi ruangan, memeriksa validitasnya, lalu memilih salah satu tindakan berikut:

| Tindakan | Arti |
| --- | --- |
| `VERIFY_SENSOR` | Data sensor atau jumlah penghuni perlu diverifikasi. |
| `ESCALATE_TECH` | Status kipas bermasalah atau ventilasi tidak berhasil dikonfirmasi; teknisi perlu memeriksa. |
| `ECO_IDLE` | Ruangan kosong, sehingga sistem memilih kondisi hemat energi. |
| `VENTILATE` | Ambang suhu atau CO₂ tercapai dan feedback kipas mengonfirmasi ventilasi. |
| `MONITOR` | Kondisi masih di bawah ambang; ruangan tetap dipantau. |

### Urutan aturan keputusan

Aturan diperiksa berurutan. Jika sebuah aturan menghasilkan tindakan, aturan berikutnya tidak dijalankan.

1. **Validasi sensor:** jika data suhu atau CO₂ tidak tersedia, atau sensor tidak valid, hasilnya `VERIFY_SENSOR`.
2. **Validasi kipas:** jika status kipas tidak tersedia atau kipas tidak valid, hasilnya `ESCALATE_TECH`.
3. **Jumlah penghuni:** jika tidak tersedia, hasilnya `VERIFY_SENSOR`; jika nilainya nol, hasilnya `ECO_IDLE`.
4. **Kebutuhan ventilasi:** jika penghuni lebih dari nol dan suhu **≥ 29 °C** atau CO₂ **≥ 1000 ppm**, program meminta feedback ventilasi.
5. **Verifikasi feedback:** ventilasi dikonfirmasi hanya jika ACK adalah `OK` dan `fan_rpm` lebih dari nol. Jika syarat tidak terpenuhi, hasil akhirnya `ESCALATE_TECH`.
6. Jika semua kondisi sebelumnya lolos dan ambang tidak tercapai, hasilnya `MONITOR`.

Validasi input membatasi suhu ke rentang **−10 sampai 50 °C**, CO₂ tidak boleh negatif, dan jumlah penghuni tidak boleh negatif. Status sensor dan kipas menerima `1`, `0`, atau input kosong untuk menyatakan status tidak diketahui.

## Manfaat

- Membantu memahami cara aturan dan prioritas dapat membentuk keputusan sistem cerdas.
- Menyediakan alasan keputusan dan jejak state agar hasil simulasi lebih mudah ditelusuri.
- Memisahkan antarmuka konsol, model data, dan logika keputusan agar kode lebih mudah dipahami dan dikembangkan.
- Memungkinkan skenario kondisi normal, ruangan kosong, sensor bermasalah, dan feedback kipas diuji tanpa perangkat keras.

Manfaat tersebut berlaku untuk pembelajaran dan simulasi. Program ini belum mengukur kualitas udara secara langsung atau mengendalikan ventilasi nyata.

## Persyaratan

- .NET SDK 10.
- Terminal yang dibuka pada folder proyek, yaitu folder yang berisi `sistem-pencerdas.csproj`.

## Menjalankan program

Dari folder proyek, jalankan:

```powershell
dotnet run
```

Menu yang tersedia:

1. `Simulasi keputusan ruangan` — memasukkan data satu ruangan.
2. `Jalankan seluruh pengujian` — menjalankan skenario contoh yang tersedia.
3. `Proses dataset awal` — membaca dan mengevaluasi baris pada `K01_ECO_CLASS.csv`.
4. `Keluar` — menutup program.

Pada simulasi interaktif, isi suhu, CO₂, jumlah penghuni, validitas sensor, dan kondisi kipas. Untuk status sensor atau kipas, masukkan `1` jika valid/berfungsi, `0` jika tidak valid/bermasalah, atau kosongkan jika statusnya tidak diketahui. Kosongkan jumlah penghuni jika datanya tidak tersedia. Jika kondisi memerlukan ventilasi, program meminta ACK dan nilai `fan_rpm`.

## Cara menguji

### Pengujian skenario bawaan

1. Jalankan `dotnet run`.
2. Pilih menu `2`.
3. Periksa kolom `EXPECTED`, `ACTUAL`, dan `STATUS`.
4. Skenario dinyatakan lulus jika hasil aktual sesuai dengan hasil yang diharapkan.

Pengujian bawaan mencakup kondisi normal, ambang suhu dan CO₂, ruangan kosong, data tidak tersedia, sensor atau kipas bermasalah, dan feedback ventilasi. Hasil pengujian ditampilkan di terminal.

Menu ini merupakan runner skenario yang berada di dalam aplikasi, belum berupa proyek unit test otomatis terpisah.

### Pengujian dataset awal

Pastikan `K01_ECO_CLASS.csv` berada di folder utama proyek, lalu:

1. Jalankan `dotnet run` dari folder yang berisi `sistem-pencerdas.csproj`.
2. Pilih menu `3`.
3. Bandingkan kolom `EXPECTED` dan `ACTUAL`; baris berstatus `PASS` berarti keduanya sama.

Dataset memiliki kolom `id`, `temp_c`, `co2_ppm`, `people`, `sensor_ok`, dan `fan_ok`. Pemrosesan dataset menjalankan keputusan awal melalui `EcoClassAgent.Decide`. Karena CSV belum berisi ACK dan `fan_rpm`, hasil `VENTILATE` pada C2 dan C3 adalah rekomendasi awal; dataset ini tidak menguji konfirmasi feedback kipas.

Expected yang digunakan oleh menu dataset:

| ID | Expected |
| --- | --- |
| C1 | `MONITOR` |
| C2 | `VENTILATE` |
| C3 | `VENTILATE` |
| C4 | `ECO_IDLE` |
| C5 | `VERIFY_SENSOR` |
| C6 | `ESCALATE_TECH` |

### Pengujian manual melalui simulasi

Pilih menu `1`, lalu masukkan data berikut sesuai prompt:

| Skenario | Suhu | CO₂ | Penghuni | Sensor | Kipas | Feedback jika diminta | Hasil yang diharapkan |
| --- | ---: | ---: | ---: | ---: | ---: | --- | --- |
| Kondisi normal | 26 | 800 | 12 | 1 | 1 | Tidak diminta | `MONITOR` |
| Ambang suhu tercapai | 29 | 800 | 12 | 1 | 1 | ACK `OK`, RPM `1200` | `VENTILATE` |
| Ambang CO₂ tercapai | 27 | 1000 | 12 | 1 | 1 | ACK `OK`, RPM `1200` | `VENTILATE` |
| Ruangan kosong | 24 | 650 | 0 | 1 | 1 | Tidak diminta | `ECO_IDLE` |
| Penghuni tidak diketahui | 27 | 800 | kosong | 1 | 1 | Tidak diminta | `VERIFY_SENSOR` |
| Sensor tidak valid | 30 | 1600 | 24 | 0 | 1 | Tidak diminta | `VERIFY_SENSOR` |
| Kipas tidak valid | 30 | 1600 | 24 | 1 | 0 | Tidak diminta | `ESCALATE_TECH` |
| Feedback kipas gagal | 30 | 1600 | 24 | 1 | 1 | ACK `OK`, RPM `0` | `ESCALATE_TECH` |

Untuk menguji input angka non-finite, coba masukkan `NaN` atau `Infinity` pada prompt suhu. Program seharusnya menolak nilai tersebut dan meminta angka lain.

## Susunan kode

- `Program.cs` — titik masuk aplikasi dan pembuatan `ConsoleApp`.
- `program/ConsoleApp.cs` — menu, input, output, simulasi, dan runner skenario.
- `program/EcoClassAgent.cs` — validasi data, aturan keputusan, dan verifikasi feedback.
- `program/AgentModels.cs` — enum dan record untuk data serta hasil keputusan.

## Dokumen pendukung UAS

- [`TEST_EVIDENCE.md`](TEST_EVIDENCE.md) — hasil skenario, dataset, trace, gangguan, dan catatan revisi.
- [`SYSTEM_CARD.md`](SYSTEM_CARD.md) — tujuan, kemampuan, batasan, evaluasi, dan pengawasan manusia.
- [`RISK_REGISTER.md`](RISK_REGISTER.md) — risiko utama, kontrol, dan tindak lanjut.

## Batasan simulasi

- Data suhu, CO₂, status sensor, dan status kipas dimasukkan manual.
- Pesan pengiriman `VENTILATE` hanya simulasi; aplikasi tidak mengirim perintah ke kipas sungguhan.
- ACK dan RPM juga dimasukkan manual, bukan dibaca dari perangkat.
- Ambang keputusan mengikuti konstanta yang ditetapkan di kode dan perlu disesuaikan sebelum digunakan pada lingkungan nyata.

## Penggunaan AI
- ChatGPT: digunakan sebagai pembantu dalam mengoreksi pekerjaan
- Claude: digunakan sebagai pembimbing dalam mengerjakan supaya tidak kemana-mana

## Kontribusi Proyek
- Edgar : State dan Action
- Ahong : Membuat Logic dan Algoritma
- Theo : Testing

