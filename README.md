# ETS Immersive — Simulasi Ruang Kelas 3D Interaktif

Proyek pengembangan lingkungan ruang kelas 3D interaktif yang dibangun secara prosedural menggunakan **Unity 6 (6000.3.29f1)** dan bahasa pemrograman **C#**. Proyek ini dirancang sebagai bagian dari Evaluasi Tengah Semester (ETS) mata kuliah Immersive Technology.

## Fitur Utama
- **Pembangunan Ruangan Prosedural (`ClassroomGenerator.cs`)**: Seluruh struktur geometri ruang kelas—mulai dari lantai, dinding, plafon, jendela, hingga perabotan—dibangun secara terstruktur melalui skrip C#.
- **Detail Arsitektur & Pencahayaan**: Dilengkapi sistem lampu plafon linear, balok plafon, panel kayu dinding, pintu modern, jendela berteralis, serta pencahayaan *Universal Render Pipeline (URP)*.
- **Perabotan & Fasilitas Kelas Lengkap**: Mencakup podium dosen, meja dan kursi pengajar, laptop, meja serta kursi mahasiswa, papan tulis utama lengkap dengan penghapus dan kapur, Smart TV, jam dinding digital, unit AC, rak buku, hingga dispenser air.

## Tahapan Pengembangan (Development Progress)

### 1. Konstruksi Struktur Dasar & Tata Letak Furnitur
Tahap awal berfokus pada pembuatan kerangka ruangan, bukaan pintu dan jendela, serta penempatan blok meja dan kursi pengajar maupun mahasiswa.

| Tahap 1: Pembuatan Lantai | Tahap 2: Dinding Pembatas Ruangan |
| :---: | :---: |
| ![Tahap 1: Pembuatan Lantai](docs/images/01_lantai.png) | ![Tahap 2: Dinding Pembatas Ruangan](docs/images/02_dinding.png) |

| Tahap 3: Pintu & Bukaan Jendela | Tahap 4: Tata Letak Meja |
| :---: | :---: |
| ![Tahap 3: Pintu & Bukaan Jendela](docs/images/03_pintu_jendela.png) | ![Tahap 4: Tata Letak Meja](docs/images/04_meja.png) |

| Tahap 5: Penambahan Kursi | Tahap 6: Papan Tulis & Layar Awal |
| :---: | :---: |
| ![Tahap 5: Penambahan Kursi](docs/images/05_kursi.png) | ![Tahap 6: Papan Tulis & Layar Awal](docs/images/06_papan_layar.png) |

### 2. Penambahan Detail Interior & Penerapan Tekstur
Peningkatan visual ruangan dengan menambahkan plafon, pencahayaan lampu, unit AC, jam dinding, tirai jendela, rak buku, serta material tekstur keramik dan kayu.

| Detail Interior & Pencahayaan | Tekstur Dinding & Rak Buku | Tekstur Jendela & Tirai |
| :---: | :---: | :---: |
| ![Detail Interior](docs/images/07_interior.png) | ![Tekstur Dinding](docs/images/08_tekstur_kiri.png) | ![Tekstur Jendela](docs/images/09_tekstur_kanan.png) |

### 3. Hasil Akhir (Final Render)
Tampilan akhir ruang kelas 3D dari berbagai sudut pandang kamera di dalam Unity.

| Tampilan dari Belakang | Tampilan dari Sudut Kanan |
| :---: | :---: |
| ![Final Belakang](docs/images/10_final_belakang.png) | ![Final Sudut Kanan](docs/images/11_final_kanan.png) |

| Tampilan dari Sudut Kiri | Tampilan dari Depan |
| :---: | :---: |
| ![Final Sudut Kiri](docs/images/12_final_kiri.png) | ![Final Depan](docs/images/13_final_depan.png) |

## Struktur Proyek
```text
My project (1)/
├── Assets/
│   ├── Materials/         # Material permukaan dan warna objek
│   ├── Models/            # Aset model 3D
│   ├── Scenes/            # Scene utama ruang kelas (tia.unity)
│   ├── Scrips/            # Skrip C# pembangun kelas (ClassroomGenerator.cs)
│   ├── Settings/          # Konfigurasi Universal Render Pipeline (URP)
│   └── Textures/          # Tekstur lantai keramik, kayu, dan dinding
├── Packages/              # Daftar dependensi paket Unity
├── ProjectSettings/       # Pengaturan proyek Unity
└── docs/images/           # Dokumentasi tangkapan layar pengembangan