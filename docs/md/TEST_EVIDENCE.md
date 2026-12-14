# ECO-CLASS — Test Evidence

**Tanggal pengujian:** 14 Desember 2026

**Versi/runtime:** .NET SDK 10.0.405, target `net10.0`

**Folder kerja:** folder proyek yang berisi `sistem-pencerdas.csproj` dan `K01_ECO_CLASS.csv`

## Cara mereproduksi

Build verifikasi menggunakan output terpisah berikut dan berhasil menghasilkan program dari source saat ini:

```powershell
dotnet build --no-restore -p:OutputPath=obj\fixes-2026-12-14\ -p:UseAppHost=false
```

Jalankan dari folder proyek:

```powershell
dotnet .\obj\fixes-2026-12-14\sistem-pencerdas.dll
```

Pilih menu `2` untuk test skenario, menu `3` untuk dataset, dan menu `4` untuk keluar.

## Hasil pengujian skenario

Menu `2` menjalankan 14 skenario: **14 lulus, 0 gagal**. Tabel berikut memuat contoh yang mencakup kondisi wajib di Modul 15. Semua actual berikut berasal dari run tersebut.

| ID | Input | Expected | Actual | Status | Alasan |
| --- | --- | --- | --- | --- | --- |
| C1 | 26°C, CO₂ 800, penghuni 12, sensor 1, kipas 1 | `MONITOR` | `MONITOR` | PASS | Data valid dan kedua ambang belum tercapai. |
| T2 | 29°C, CO₂ 800, penghuni 12, sensor 1, kipas 1, ACK OK, RPM 1200 | `VENTILATE` | `VENTILATE` | PASS | Suhu tepat mencapai ambang. |
| T3 | 27°C, CO₂ 1000, penghuni 12, sensor 1, kipas 1, ACK OK, RPM 1200 | `VENTILATE` | `VENTILATE` | PASS | CO₂ tepat mencapai ambang. |
| C5 | 30°C, CO₂ 1600, penghuni 24, sensor 0, kipas 1 | `VERIFY_SENSOR` | `VERIFY_SENSOR` | PASS | Sensor tidak valid; validasi sensor diprioritaskan. |
| T5 | 27°C, CO₂ 800, penghuni tidak diketahui, sensor 1, kipas 1 | `VERIFY_SENSOR` | `VERIFY_SENSOR` | PASS | Jumlah penghuni tidak tersedia. |
| T6 | 30°C, CO₂ 1600, penghuni 24, sensor 0, kipas 0 | `VERIFY_SENSOR` | `VERIFY_SENSOR` | PASS | Sensor dan kipas bermasalah; sensor diprioritaskan. |
| T7 | 30°C, CO₂ 1600, penghuni 24, sensor 1, kipas 1, ACK OK, RPM 0 | `ESCALATE_TECH` | `ESCALATE_TECH` | PASS | ACK diterima, tetapi putaran kipas tidak terkonfirmasi. |
| T8 | 30°C, CO₂ 1600, penghuni 24, sensor 1, kipas 1, ACK ERROR, RPM 1200 | `ESCALATE_TECH` | `ESCALATE_TECH` | PASS | ACK gagal walaupun RPM positif. |

Menu runner juga mencetak `Total pengujian: 14`, `Lulus: 14`, `Gagal: 0`. PASS berarti actual cocok dengan expected yang sudah ditetapkan di skenario.

## Hasil dataset awal

Menu `3` membaca `K01_ECO_CLASS.csv` dan membandingkan keputusan awal yang dikembalikan `EcoClassAgent.Decide` dengan expected.

| ID | Expected | Actual | Status |
| --- | --- | --- | --- |
| C1 | `MONITOR` | `MONITOR` | PASS |
| C2 | `VENTILATE` | `VENTILATE` | PASS |
| C3 | `VENTILATE` | `VENTILATE` | PASS |
| C4 | `ECO_IDLE` | `ECO_IDLE` | PASS |
| C5 | `VERIFY_SENSOR` | `VERIFY_SENSOR` | PASS |
| C6 | `ESCALATE_TECH` | `ESCALATE_TECH` | PASS |

**Total: 6 PASS, 0 FAIL.** CSV tidak memuat ACK/RPM; karena itu C2 dan C3 menguji keputusan awal `VENTILATE`, bukan keberhasilan kipas.

## Pemeriksaan input sensor tidak tersedia

Dua simulasi manual dijalankan dengan data lain valid dan satu pengukuran dikosongkan:

| Input kosong | Tampilan hasil | Keputusan |
| --- | --- | --- |
| Suhu | Suhu: `Tidak tersedia`; CO₂: 800 ppm | `VERIFY_SENSOR` |
| CO₂ | Suhu: 26°C; CO₂: `Tidak tersedia` | `VERIFY_SENSOR` |

## Trace awal

Input normal yang dijalankan melalui menu `1`: suhu 26°C, CO₂ 800 ppm, penghuni 12, sensor 1, kipas 1.

```text
MENERIMA_DATA
VALIDASI_SENSOR
VALIDASI_KIPAS
CEK_PENGHUNI
EVALUASI_KONDISI
Keputusan akhir: MONITOR
Penjelasan: Suhu dan CO2 masih aman. Pantau ruangan
```

## Fault injection dan hasil pemulihan

Gangguan yang disuntikkan: kondisi meminta ventilasi (30°C, CO₂ 1600 ppm, 24 penghuni, sensor/kipas valid), ACK `OK`, tetapi `fan_rpm = 0`.

```text
State sebelum feedback: ... EVALUASI_KONDISI
Event: feedback ACK=OK, fan_rpm=0
Tindakan: ESCALATE_TECH
State log berakhir: VERIFIKASI_FEEDBACK
```

Siklus berikutnya dijalankan lagi setelah kondisi kipas disimulasikan pulih dengan ACK `OK` dan `fan_rpm = 1200`. Hasil siklus baru: `VENTILATE`, feedback terkonfirmasi. Ini adalah dua siklus simulasi manual; program tidak memperbaiki kipas atau menjalankan recovery fisik secara otomatis.

## Catatan revisi dan regression test

- **Temuan sebelum revisi:** helper input yang membatasi nilai ke `0`/`1` sempat dipakai untuk jumlah penghuni. Akibatnya nilai seperti `12` akan ditolak berulang kali.
- **Akar penyebab:** input bilangan biasa dan input status biner memakai batas nilai yang sama.
- **Perubahan:** `GetOptionalInt` menerima bilangan bulat atau kosong; `GetOptionalBinary` membatasi status sensor/kipas ke `0`, `1`, atau kosong.
- **Regression test sesudah revisi:** input normal dengan 12 penghuni dijalankan; program menerima nilai tersebut dan menghasilkan `MONITOR`.
- **Batas bukti:** run gagal sebelum revisi tidak direkam sebagai transcript pada saat itu. Temuan awal berasal dari pemeriksaan kode; jangan menyajikannya sebagai output eksekusi yang pernah direkam.

## Bukti yang perlu dilampirkan saat pengumpulan

Simpan tangkapan layar terminal untuk trace normal, tabel enam tes, dataset 6/6, dan fault injection/recovery. Isi juga nama tiga anggota serta log kontribusi masing-masing. Tabel di atas adalah transkrip hasil run yang dicatat; screenshot presentasi sebaiknya diambil langsung dari terminal saat demonstrasi.

| Anggota | Perubahan/fungsi/tes yang ditangani | Bukti atau file terkait | Siap mendemonstrasikan seluruh sistem? |
| --- | --- | --- | --- |
| Nama anggota 1 | Lengkapi | Lengkapi | Ya / belum |
| Nama anggota 2 | Lengkapi | Lengkapi | Ya / belum |
| Nama anggota 3 | Lengkapi | Lengkapi | Ya / belum |
