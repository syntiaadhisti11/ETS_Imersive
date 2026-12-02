

\# 🏫 Simulasi Ruang Kelas 3D Interaktif — ETS Immersive



Proyek pengembangan lingkungan ruang kelas 3D prosedural (\*Procedural 3D Environment\*) menggunakan \*\*Unity 6 (6000.3.29f1) Universal Render Pipeline (URP)\*\*. Seluruh struktur arsitektur ruangan, furnitur, tekstur prosedural, pencahayaan, hingga elemen interaktif dibangun melalui skrip C# (`ClassroomGenerator.cs`) tanpa bergantung pada aset eksternal berat.



\## ✨ Fitur Utama



\* \*\*Arsitektur \& Furnitur Prosedural Lengkap:\*\* Pembuatan otomatis lantai keramik porselen, plafon dengan balok kayu \*walnut\* dan lampu linear, jendela panoramik bergaya Jepang dengan gorden ganda, pintu modern berpanel kaca, podium dosen, serta 9 set meja dan kursi siswa lengkap dengan buku catatan dan alat tulis.



\* \*\*Tekstur Prosedural Anti-Melar (\*Auto-Tiling UV\*):\*\* Generator tekstur \*runtime\* untuk keramik porselen bermotif marmer halus, serat kayu \*Hinoki\* dan \*Walnut\*, tenunan kain kursi, serta plester dinding.



\* \*\*Smart TV Interaktif \& Kontrol Play/Pause:\*\* Layar Smart TV 3D yang terintegrasi dengan komponen `VideoPlayer` dan `AudioSource`, dikendalikan langsung melalui tombol \*touchscreen\* interaktif di pojok kanan bawah papan tulis.



\* \*\*Detail \& Dekorasi Ruang Kelas:\*\*

&#x20; \* Papan tulis hijau lengkap dengan penghapus dan kapur warna.

&#x20; \* Jam digital LED \*seven-segment\* (`14:30`), unit AC modern, rak buku belakang penuh berisi 18 slot buku dan tas, serta galeri dinding.



\## 🛠️ Tahapan Pengembangan \& Dokumentasi Visual



\### 1. Tahap Awal: Konstruksi Dasar Ruang Kelas (Blok \& Proporsi)



Pada tahap ini dibangun struktur dasar ruangan mulai dari bidang lantai utama (`12 x 10`), empat sisi dinding pembatas, bukaan pintu serta jendela, hingga penempatan blok meja dan kursi pengajar maupun siswa.



| Tahap 1: Pembuatan Lantai | Tahap 2: Dinding Pembatas Ruangan | 

| :---: | :---: | 

| !\[Tahap 1: Pembuatan Lantai](docs/images/01\_lantai.png) | !\[Tahap 2: Dinding Pembatas Ruangan](docs/images/02\_dinding.png) | 



| Tahap 3: Pintu \& Bukaan Jendela | Tahap 4: Tata Letak Meja | 

| :---: | :---: | 

| !\[Tahap 3: Pintu \& Bukaan Jendela](docs/images/03\_pintu\_jendela.png) | !\[Tahap 4: Tata Letak Meja](docs/images/04\_meja.png) | 



| Tahap 5: Penambahan Kursi | Tahap 6: Papan Tulis \& Layar TV Awal | 

| :---: | :---: | 

| !\[Tahap 5: Penambahan Kursi](docs/images/05\_kursi.png) | !\[Tahap 6: Papan Tulis \& Layar TV Awal](docs/images/06\_papan\_tv.png) | 



\### 2. Tahap Menengah: Penambahan Furnitur \& Tekstur Ruangan



Pengembangan dilanjutkan dengan penambahan plafon, lampu ruangan, AC, jam dinding, rak buku, mading, tanaman sudut, serta penerapan material dan tekstur kayu maupun lantai keramik.



| Penambahan Elemen \& Plafon | Penerapan Tekstur Kayu \& Keramik | Sudut Pandang Jendela \& Galeri | 

| :---: | :---: | :---: | 

| !\[Penambahan Elemen \& Plafon](docs/images/07\_tambahan\_plafon.png) | !\[Penerapan Tekstur Kayu \& Keramik](docs/images/08\_tekstur\_kiri.png) | !\[Sudut Pandang Jendela \& Galeri](docs/images/09\_tekstur\_kanan.png) | 



\### 3. Tahap Final: Ruang Kelas 3D Elit \& Interaktif



Penyempurnaan akhir meliputi pencahayaan natural hangat, podium kayu \*Hinoki\*, jam digital LED merah, tombol interaktif \*Play/Pause\* di papan tulis, serta tampilan media pada Smart TV.



\#### 📸 Pengambilan dari Belakang Kelas (Menghadap Papan Tulis \& Smart TV)



!\[Pengambilan dari Belakang Kelas](docs/images/10\_final\_belakang.png)



\#### 📸 Pengambilan dari Sudut Kanan \& Sudut Kiri



| Pengambilan dari Sudut Kanan | Pengambilan dari Sudut Kiri | 

| :---: | :---: | 

| !\[Pengambilan dari Sudut Kanan](docs/images/11\_final\_kanan.png) | !\[Pengambilan dari Sudut Kiri](docs/images/12\_final\_kiri.png) | 



\#### 📸 Pengambilan dari Depan Kelas (Menghadap Area Siswa \& Rak Buku)



!\[Pengambilan dari Depan Kelas](docs/images/13\_final\_depan.png)



\## 📁 Struktur Proyek



```text

My project (1)/

├── Assets/

│   ├── Scrips/

│   │   └── ClassroomGenerator.cs   # Skrip utama pembangun kelas 3D \& interaksi TV

│   ├── Scenes/

│   │   └── tia.unity               # Scene utama ruang kelas

├── docs/

│   └── images/                     # Dokumentasi gambar untuk README.md

│       ├── 01\_lantai.png

│       ├── 02\_dinding.png

│       ├── ...

│       └── 13\_final\_depan.png

├── Packages/

├── ProjectSettings/

└── README.md

```



\## 🚀 Cara Menjalankan Proyek



1\. \*\*Clone Repositori:\*\*

&#x20;  ```bash

&#x20;  git clone https://github.com/syntiaadhisti11/ETS\_Imersive.git

&#x20;  ```



2\. \*\*Buka di Unity:\*\*

&#x20;  \* Buka proyek menggunakan \*\*Unity 6 (6000.3.29f1)\*\* atau versi URP yang kompatibel.

&#x20;  \* Buka scene utama \*\*`tia`\*\* di dalam folder `Assets/Scenes`.



3\. \*\*Jalankan Simulasi:\*\*

&#x20;  \* Tekan tombol \*\*Play\*\* di Unity Editor (gunakan `Shift + Spasi` pada tab \*Game\* untuk tampilan layar penuh).

&#x20;  \* Klik tombol \*\*Play/Pause\*\* hijau di pojok kanan bawah papan tulis untuk memutar atau menjeda media pada Smart TV.



