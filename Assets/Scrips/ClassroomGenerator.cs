using UnityEngine;

public class ClassroomGenerator : MonoBehaviour
{
    void Start()
    {
        // ==========================================
        // INISIALISASI MATERIAL BERTEKSTUR PROSEDURAL
        // ==========================================
        Material matLantai = CreateTileMat(new Color(0.86f, 0.84f, 0.80f), new Color(0.68f, 0.66f, 0.62f), 12f, 10f);
        Material matDinding = CreatePlasterMat(new Color(0.96f, 0.94f, 0.89f), 6f);
        Material matDindingAksen = CreatePlasterMat(new Color(0.88f, 0.92f, 0.90f), 6f);
        Material matPlafon = CreatePlasterMat(new Color(0.98f, 0.98f, 0.98f), 8f);

        Material matKayuGelap = CreateWoodMat(new Color(0.45f, 0.25f, 0.12f), new Color(0.28f, 0.14f, 0.06f), 0.35f);
        Material matKayuPintu = CreateWoodMat(new Color(0.58f, 0.34f, 0.17f), new Color(0.38f, 0.20f, 0.09f), 0.40f);
        Material matKayuMejaMhs = CreateWoodMat(new Color(0.76f, 0.56f, 0.35f), new Color(0.56f, 0.38f, 0.20f), 0.38f);

        Material matKainKursiMhs = CreateFabricMat(new Color(0.20f, 0.36f, 0.60f), new Color(0.13f, 0.25f, 0.45f));
        Material matKainKursiDosen = CreateFabricMat(new Color(0.22f, 0.22f, 0.26f), new Color(0.12f, 0.12f, 0.15f));
        Material matKainHorden = CreateFabricMat(new Color(0.24f, 0.44f, 0.50f), new Color(0.16f, 0.32f, 0.38f));
        Material matGabusMading = CreatePlasterMat(new Color(0.76f, 0.58f, 0.38f), 18f);

        Material matKaca = CreateTransparentMat(new Color(0.65f, 0.88f, 1f, 0.38f));
        Material matMetal = CreateMat(new Color(0.75f, 0.77f, 0.8f), 0.85f, 0.75f);
        Material matRangkaKursi = CreateMat(new Color(0.16f, 0.16f, 0.18f), 0.75f, 0.65f);

        // ==========================================
        // 1. STRUKTUR RUANG (Lantai Keramik, Dinding Plester, Plafon, Lis)
        // ==========================================
        CreateBox("Lantai", new Vector3(0, 0, 0), new Vector3(12, 0.2f, 10), matLantai);
        CreateBox("Plafon", new Vector3(0, 4.05f, 0), new Vector3(12.2f, 0.15f, 10.2f), matPlafon);

        CreateBox("Dinding_Depan_Kelas", new Vector3(0, 2, 5), new Vector3(12, 4, 0.2f), matDindingAksen);
        CreateBox("Dinding_Belakang_Kelas", new Vector3(0, 2, -5), new Vector3(12, 4, 0.2f), matDinding);
        CreateBox("Dinding_Kiri", new Vector3(-6, 2, 0), new Vector3(0.2f, 4, 10), matDinding);
        CreateBox("Dinding_Kanan", new Vector3(6, 2, 0), new Vector3(0.2f, 4, 10), matDinding);

        // Lis Dinding Bawah (Kayu Gelap)
        CreateBox("Lis_Depan", new Vector3(0, 0.16f, 4.88f), new Vector3(11.8f, 0.14f, 0.05f), matKayuGelap);
        CreateBox("Lis_Belakang", new Vector3(0, 0.16f, -4.88f), new Vector3(11.8f, 0.14f, 0.05f), matKayuGelap);
        CreateBox("Lis_Kanan", new Vector3(5.88f, 0.16f, 0), new Vector3(0.05f, 0.14f, 9.8f), matKayuGelap);
        CreateBox("Lis_Kiri_Belakang", new Vector3(-5.88f, 0.16f, -1.0f), new Vector3(0.05f, 0.14f, 7.6f), matKayuGelap);

        // Lampu Plafon LED
        Material matLampu = CreateEmissiveMat(Color.white, Color.white * 1.8f);
        CreateBox("Lampu_Plafon_1", new Vector3(-2.5f, 3.96f, 2.0f), new Vector3(1.6f, 0.05f, 0.5f), matLampu);
        CreateBox("Lampu_Plafon_2", new Vector3(2.5f, 3.96f, 2.0f), new Vector3(1.6f, 0.05f, 0.5f), matLampu);
        CreateBox("Lampu_Plafon_3", new Vector3(-2.5f, 3.96f, -2.0f), new Vector3(1.6f, 0.05f, 0.5f), matLampu);
        CreateBox("Lampu_Plafon_4", new Vector3(2.5f, 3.96f, -2.0f), new Vector3(1.6f, 0.05f, 0.5f), matLampu);

        // ==========================================
        // 2. PINTU & JENDELA + HORDEN BERTEKSTUR KAIN
        // ==========================================
        CreateBox("Pintu", new Vector3(-5.86f, 1.25f, 3.5f), new Vector3(0.12f, 2.4f, 1.15f), matKayuPintu);
        CreateBox("Kusen_Pintu_Atas", new Vector3(-5.84f, 2.48f, 3.5f), new Vector3(0.18f, 0.1f, 1.3f), matKayuGelap);
        CreateBox("Kusen_Pintu_Kiri", new Vector3(-5.84f, 1.25f, 4.1f), new Vector3(0.18f, 2.5f, 0.1f), matKayuGelap);
        CreateBox("Kusen_Pintu_Kanan", new Vector3(-5.84f, 1.25f, 2.9f), new Vector3(0.18f, 2.5f, 0.1f), matKayuGelap);
        CreateBox("Gagang_Pintu", new Vector3(-5.76f, 1.15f, 3.05f), new Vector3(0.08f, 0.06f, 0.18f), matMetal);

        CreateWindowWithCurtain("Jendela_1", 1.8f, matKaca, matKayuGelap, matMetal, matKainHorden);
        CreateWindowWithCurtain("Jendela_2", -1.8f, matKaca, matKayuGelap, matMetal, matKainHorden);

        // ==========================================
        // 3. AREA PENGAJAR / DOSEN + AKSESORI + AC
        // ==========================================
        Material matPapan = CreatePlasterMat(new Color(0.13f, 0.35f, 0.21f), 14f);
        Material matFrameTV = CreateMat(new Color(0.07f, 0.07f, 0.09f), 0.2f, 0.6f);
        Material matLayarTV = CreateEmissiveMat(new Color(0.16f, 0.45f, 0.72f), new Color(0.1f, 0.3f, 0.55f));

        CreateBox("Bingkai_Papan_Tulis", new Vector3(-1.3f, 2.15f, 4.86f), new Vector3(4.4f, 1.75f, 0.08f), matKayuGelap);
        CreateBox("Papan_Tulis", new Vector3(-1.3f, 2.15f, 4.83f), new Vector3(4.2f, 1.55f, 0.08f), matPapan);
        CreateBox("Tatakan_Spidol", new Vector3(-1.3f, 1.26f, 4.78f), new Vector3(4.2f, 0.05f, 0.14f), matKayuGelap);
        CreateBox("Penghapus_Papan", new Vector3(-2.4f, 1.32f, 4.77f), new Vector3(0.18f, 0.06f, 0.08f), CreateMat(new Color(0.2f, 0.2f, 0.2f), 0f, 0.2f));
        CreateBox("Spidol_Merah", new Vector3(-2.0f, 1.30f, 4.77f), new Vector3(0.15f, 0.025f, 0.025f), CreateMat(Color.red, 0.1f, 0.5f));

        CreateWallClock("Jam_Dinding", new Vector3(-1.3f, 3.42f, 4.86f), matKayuGelap, matMetal);
        CreateAirConditioner("AC_Ruang_Kelas", new Vector3(2.8f, 3.42f, 4.76f));

        CreateBox("Frame_TV", new Vector3(2.8f, 2.15f, 4.86f), new Vector3(2.4f, 1.4f, 0.1f), matFrameTV);
        CreateBox("Layar_Presentasi_TV", new Vector3(2.8f, 2.15f, 4.82f), new Vector3(2.25f, 1.25f, 0.1f), matLayarTV);
        CreateBox("Header_Slide_TV", new Vector3(2.8f, 2.55f, 4.79f), new Vector3(1.9f, 0.16f, 0.06f), CreateMat(Color.white, 0f, 0.2f));
        CreateBox("Lampu_Power_TV", new Vector3(3.85f, 1.50f, 4.80f), new Vector3(0.05f, 0.03f, 0.03f), CreateEmissiveMat(Color.green, Color.green * 2f));

        // Meja Kayu Bertekstur & Kursi Kain + Rangka Besi Dosen
        CreateTable("Meja_Pengajar", new Vector3(-1.5f, 0, 3.2f), new Vector3(2.0f, 0.8f, 0.9f), matKayuPintu, matKayuGelap);
        CreateChair("Kursi_Pengajar", new Vector3(-1.5f, 0, 3.95f), 180f, matKainKursiDosen, matRangkaKursi);
        CreateLaptop("Laptop_Dosen", new Vector3(-1.3f, 0.84f, 3.25f), 180f, matMetal);
        CreateBox("Buku_Absensi", new Vector3(-2.05f, 0.855f, 3.15f), new Vector3(0.32f, 0.035f, 0.24f), CreateFabricMat(new Color(0.65f, 0.18f, 0.18f), new Color(0.45f, 0.10f, 0.10f)));

        // ==========================================
        // 4. AREA MAHASISWA (Meja Kayu & Kursi Kain Bertekstur)
        // ==========================================
        Color[] warnaBuku = {
            new Color(0.82f, 0.32f, 0.28f),
            new Color(0.25f, 0.55f, 0.78f),
            new Color(0.28f, 0.65f, 0.42f),
            new Color(0.88f, 0.68f, 0.22f)
        };

        float[] posisiX = { -2.2f, 2.2f };
        float[] posisiZ = { 0.8f, -1.0f, -2.8f };
        int nomor = 1;

        for (int baris = 0; baris < posisiZ.Length; baris++)
        {
            for (int kolom = 0; kolom < posisiX.Length; kolom++)
            {
                Vector3 posMeja = new Vector3(posisiX[kolom], 0, posisiZ[baris]);
                CreateTable("Meja_Mahasiswa_" + nomor, posMeja, new Vector3(1.6f, 0.75f, 0.75f), matKayuMejaMhs, matKayuGelap);

                Vector3 posKursi = new Vector3(posisiX[kolom], 0, posisiZ[baris] - 0.65f);
                CreateChair("Kursi_Mahasiswa_" + nomor, posKursi, 0f, matKainKursiMhs, matRangkaKursi);

                Material matBuku = CreateFabricMat(warnaBuku[(nomor - 1) % warnaBuku.Length], warnaBuku[(nomor - 1) % warnaBuku.Length] * 0.7f);
                CreateBox("Buku_Mhs_" + nomor, posMeja + new Vector3(-0.25f, 0.80f, 0.05f), new Vector3(0.26f, 0.025f, 0.34f), matBuku);
                CreateBox("Kertas_Catatan_" + nomor, posMeja + new Vector3(0.22f, 0.795f, -0.02f), new Vector3(0.22f, 0.01f, 0.30f), CreateMat(Color.white, 0f, 0.2f));

                nomor++;
            }
        }

        // ==========================================
        // 5. PENGISI AREA KOSONG (Mading Gabus, Rak Kayu, Dispenser, Poster)
        // ==========================================
        CreateNoticeBoard("Papan_Mading_Kelas", new Vector3(-5.86f, 2.05f, 1.35f), matKayuGelap, matGabusMading);
        CreateBookshelf("Rak_Buku_Kelas", new Vector3(-5.62f, 0.1f, -1.1f), matKayuPintu, warnaBuku);
        CreateWaterDispenser("Dispenser_Air", new Vector3(-5.35f, 0.1f, -4.25f), matMetal);

        CreatePoster("Poster_Belakang_1", new Vector3(-3.2f, 2.25f, -4.86f), matKayuGelap, new Color(0.24f, 0.48f, 0.68f));
        CreatePoster("Poster_Belakang_2", new Vector3(0.0f, 2.25f, -4.86f), matKayuGelap, new Color(0.26f, 0.58f, 0.44f));
        CreatePoster("Poster_Belakang_3", new Vector3(3.2f, 2.25f, -4.86f), matKayuGelap, new Color(0.82f, 0.46f, 0.25f));

        // ==========================================
        // 6. DEKORASI SUDUT RUANGAN
        // ==========================================
        CreatePlantPot("Tanaman_Sudut_Kiri", new Vector3(-5.2f, 0.1f, 4.3f));
        CreatePlantPot("Tanaman_Sudut_Kanan", new Vector3(5.2f, 0.1f, 4.3f));
        CreatePlantPot("Tanaman_Belakang_Kanan", new Vector3(5.2f, 0.1f, -4.3f));
        CreateTrashBin("Tempat_Sampah", new Vector3(-5.3f, 0.1f, 2.45f), matMetal);
    }

    // ==========================================
    // GENERATOR TEKSTUR PROSEDURAL (Texture2D)
    // ==========================================
    Material CreateWoodMat(Color warnaTerang, Color warnaSerat, float smoothness)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = x / (float)size * 14f;
                float ny = y / (float)size * 2.5f;
                float grain = Mathf.Sin(nx * Mathf.PI + Mathf.PerlinNoise(nx * 0.6f, ny * 2.5f) * 5f) * 0.5f + 0.5f;
                float fine = Mathf.PerlinNoise(x * 0.25f, y * 0.04f) * 0.25f;
                tex.SetPixel(x, y, Color.Lerp(warnaSerat, warnaTerang, Mathf.Clamp01(grain * 0.8f + fine)));
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    Material CreateFabricMat(Color warnaUtama, Color warnaBenang)
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Pola anyaman benang horizontal & vertikal + variasi halus
                bool benangX = (x % 4 == 0);
                bool benangY = (y % 4 == 0);
                float noise = Mathf.PerlinNoise(x * 0.18f, y * 0.18f) * 0.25f;
                float faktor = (benangX || benangY) ? 0.35f : 0.85f;
                tex.SetPixel(x, y, Color.Lerp(warnaBenang, warnaUtama, Mathf.Clamp01(faktor + noise)));
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.mainTextureScale = new Vector2(4f, 4f);
        mat.SetFloat("_Smoothness", 0.12f);
        return mat;
    }

    Material CreateTileMat(Color warnaKeramik, Color warnaNat, float ulangX, float ulangY)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool garisNat = (x < 4 || y < 4);
                if (garisNat)
                {
                    tex.SetPixel(x, y, warnaNat);
                }
                else
                {
                    float marmer = Mathf.PerlinNoise(x * 0.04f, y * 0.04f) * 0.08f;
                    tex.SetPixel(x, y, warnaKeramik - new Color(marmer, marmer, marmer, 0f));
                }
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.mainTextureScale = new Vector2(ulangX, ulangY);
        mat.SetFloat("_Smoothness", 0.45f);
        return mat;
    }

    Material CreatePlasterMat(Color warnaDasar, float skalaNoise)
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = (Mathf.PerlinNoise(x / (float)size * skalaNoise, y / (float)size * skalaNoise) - 0.5f) * 0.07f;
                tex.SetPixel(x, y, new Color(
                    Mathf.Clamp01(warnaDasar.r + n),
                    Mathf.Clamp01(warnaDasar.g + n),
                    Mathf.Clamp01(warnaDasar.b + n)
                ));
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.mainTextureScale = new Vector2(3f, 3f);
        mat.SetFloat("_Smoothness", 0.18f);
        return mat;
    }

    // ==========================================
    // HELPER OBJEK & FURNITUR
    // ==========================================
    void CreateTable(string nama, Vector3 pos, Vector3 size, Material matDaun, Material matKaki)
    {
        GameObject meja = new GameObject(nama);
        meja.transform.position = pos;

        float tinggi = size.y;
        float tebalPapan = 0.08f;
        float kakiW = 0.08f;

        CreateBox("Daun_Meja", pos + new Vector3(0, tinggi, 0), new Vector3(size.x, tebalPapan, size.z), matDaun, meja.transform);
        // Rangka penguat di bawah daun meja
        CreateBox("Rangka_Meja", pos + new Vector3(0, tinggi - 0.06f, 0), new Vector3(size.x - 0.18f, 0.06f, size.z - 0.18f), matKaki, meja.transform);

        float offsetX = (size.x / 2f) - kakiW;
        float offsetZ = (size.z / 2f) - kakiW;
        CreateBox("Kaki_1", pos + new Vector3(-offsetX, tinggi / 2f, -offsetZ), new Vector3(kakiW, tinggi, kakiW), matKaki, meja.transform);
        CreateBox("Kaki_2", pos + new Vector3(offsetX, tinggi / 2f, -offsetZ), new Vector3(kakiW, tinggi, kakiW), matKaki, meja.transform);
        CreateBox("Kaki_3", pos + new Vector3(-offsetX, tinggi / 2f, offsetZ), new Vector3(kakiW, tinggi, kakiW), matKaki, meja.transform);
        CreateBox("Kaki_4", pos + new Vector3(offsetX, tinggi / 2f, offsetZ), new Vector3(kakiW, tinggi, kakiW), matKaki, meja.transform);
    }

    void CreateChair(string nama, Vector3 pos, float rotY, Material matKain, Material matRangka)
    {
        GameObject kursi = new GameObject(nama);
        kursi.transform.position = pos;

        float tinggiDuduk = 0.45f;
        float lebar = 0.46f;

        // Bantalan dudukan kain + rangka bawah dudukan
        CreateBox("Dudukan_Kain", pos + new Vector3(0, tinggiDuduk + 0.02f, 0), new Vector3(lebar, 0.06f, lebar), matKain, kursi.transform);
        CreateBox("Alas_Rangka", pos + new Vector3(0, tinggiDuduk - 0.02f, 0), new Vector3(lebar - 0.03f, 0.03f, lebar - 0.03f), matRangka, kursi.transform);

        // Bantalan sandaran kain + tiang sandaran logam
        CreateBox("Sandaran_Kain", pos + new Vector3(0, tinggiDuduk + 0.28f, -lebar / 2f + 0.03f), new Vector3(lebar, 0.34f, 0.06f), matKain, kursi.transform);
        CreateBox("Tiang_Sandaran_Kiri", pos + new Vector3(-lebar / 2f + 0.05f, tinggiDuduk + 0.14f, -lebar / 2f + 0.03f), new Vector3(0.04f, 0.28f, 0.04f), matRangka, kursi.transform);
        CreateBox("Tiang_Sandaran_Kanan", pos + new Vector3(lebar / 2f - 0.05f, tinggiDuduk + 0.14f, -lebar / 2f + 0.03f), new Vector3(0.04f, 0.28f, 0.04f), matRangka, kursi.transform);

        // 4 Kaki Rangka Besi
        float off = (lebar / 2f) - 0.04f;
        CreateBox("Kaki_1", pos + new Vector3(-off, tinggiDuduk / 2f, -off), new Vector3(0.045f, tinggiDuduk, 0.045f), matRangka, kursi.transform);
        CreateBox("Kaki_2", pos + new Vector3(off, tinggiDuduk / 2f, -off), new Vector3(0.045f, tinggiDuduk, 0.045f), matRangka, kursi.transform);
        CreateBox("Kaki_3", pos + new Vector3(-off, tinggiDuduk / 2f, off), new Vector3(0.045f, tinggiDuduk, 0.045f), matRangka, kursi.transform);
        CreateBox("Kaki_4", pos + new Vector3(off, tinggiDuduk / 2f, off), new Vector3(0.045f, tinggiDuduk, 0.045f), matRangka, kursi.transform);

        kursi.transform.rotation = Quaternion.Euler(0, rotY, 0);
    }

    void CreateNoticeBoard(string nama, Vector3 pos, Material matBingkai, Material matGabus)
    {
        GameObject mading = new GameObject(nama);
        CreateBox("Bingkai_Mading", pos, new Vector3(0.06f, 1.35f, 2.1f), matBingkai, mading.transform);
        CreateBox("Papan_Gabus", pos + new Vector3(0.02f, 0, 0), new Vector3(0.04f, 1.22f, 1.96f), matGabus, mading.transform);

        Color[] warnaKertas = {
            Color.white,
            new Color(1f, 0.95f, 0.65f),
            new Color(0.75f, 0.90f, 1f),
            new Color(1f, 0.80f, 0.80f),
            new Color(0.80f, 1f, 0.82f),
            Color.white
        };

        float[] offZ = { 0.62f, 0.0f, -0.62f, 0.62f, 0.0f, -0.62f };
        float[] offY = { 0.28f, 0.28f, 0.28f, -0.28f, -0.28f, -0.28f };

        for (int i = 0; i < 6; i++)
        {
            CreateBox("Kertas_Info_" + (i + 1), pos + new Vector3(0.045f, offY[i], offZ[i]), new Vector3(0.01f, 0.42f, 0.46f), CreateMat(warnaKertas[i], 0f, 0.2f), mading.transform);
        }
    }

    void CreateBookshelf(string nama, Vector3 pos, Material matKayu, Color[] warnaBuku)
    {
        GameObject rak = new GameObject(nama);
        float tinggi = 2.1f;
        float lebarZ = 1.65f;
        float dalamX = 0.46f;

        CreateBox("Belakang_Rak", pos + new Vector3(-dalamX / 2f, tinggi / 2f, 0), new Vector3(0.04f, tinggi, lebarZ), matKayu, rak.transform);
        CreateBox("Sisi_Kiri_Rak", pos + new Vector3(0, tinggi / 2f, lebarZ / 2f), new Vector3(dalamX, tinggi, 0.05f), matKayu, rak.transform);
        CreateBox("Sisi_Kanan_Rak", pos + new Vector3(0, tinggi / 2f, -lebarZ / 2f), new Vector3(dalamX, tinggi, 0.05f), matKayu, rak.transform);

        for (int tingkat = 0; tingkat <= 4; tingkat++)
        {
            float y = 0.05f + (tingkat * 0.50f);
            CreateBox("Ambalan_" + tingkat, pos + new Vector3(0, y, 0), new Vector3(dalamX, 0.04f, lebarZ), matKayu, rak.transform);

            if (tingkat < 3)
            {
                for (int b = 0; b < 9; b++)
                {
                    float zBuku = (lebarZ / 2f) - 0.16f - (b * 0.14f);
                    float tinggiBuku = 0.28f + ((b % 3) * 0.04f);
                    Material matBuku = CreateFabricMat(warnaBuku[(b + tingkat) % warnaBuku.Length], warnaBuku[(b + tingkat) % warnaBuku.Length] * 0.7f);
                    CreateBox("Buku_Rak_" + tingkat + "_" + b, pos + new Vector3(0.02f, y + (tinggiBuku / 2f) + 0.02f, zBuku), new Vector3(0.28f, tinggiBuku, 0.08f), matBuku, rak.transform);
                }
            }
        }
    }

    void CreateWaterDispenser(string nama, Vector3 pos, Material matMetal)
    {
        GameObject disp = new GameObject(nama);
        Material matPutih = CreateMat(new Color(0.95f, 0.96f, 0.98f), 0.1f, 0.6f);
        Material matGalon = CreateTransparentMat(new Color(0.22f, 0.62f, 0.95f, 0.55f));

        CreateBox("Bodi_Dispenser", pos + new Vector3(0, 0.48f, 0), new Vector3(0.42f, 0.96f, 0.42f), matPutih, disp.transform);
        CreateBox("Ceruk_Keran", pos + new Vector3(0.18f, 0.72f, 0), new Vector3(0.08f, 0.22f, 0.28f), matMetal, disp.transform);
        CreateBox("Keran_Panas", pos + new Vector3(0.18f, 0.79f, 0.06f), new Vector3(0.04f, 0.05f, 0.04f), CreateMat(Color.red, 0f, 0.4f), disp.transform);
        CreateBox("Keran_Dingin", pos + new Vector3(0.18f, 0.79f, -0.06f), new Vector3(0.04f, 0.05f, 0.04f), CreateMat(Color.blue, 0f, 0.4f), disp.transform);

        GameObject galon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        galon.name = "Galon_Air";
        galon.transform.SetParent(disp.transform);
        galon.transform.position = pos + new Vector3(0, 1.22f, 0);
        galon.transform.localScale = new Vector3(0.32f, 0.26f, 0.32f);
        galon.GetComponent<Renderer>().material = matGalon;
    }

    void CreatePoster(string nama, Vector3 pos, Material matBingkai, Color warnaTema)
    {
        GameObject poster = new GameObject(nama);
        CreateBox("Bingkai_Poster", pos, new Vector3(1.45f, 1.85f, 0.05f), matBingkai, poster.transform);
        CreateBox("Latar_Poster", pos + new Vector3(0, 0, 0.02f), new Vector3(1.30f, 1.70f, 0.03f), CreateMat(Color.white, 0f, 0.2f), poster.transform);
        CreateBox("Header_Poster", pos + new Vector3(0, 0.55f, 0.03f), new Vector3(1.12f, 0.35f, 0.02f), CreateMat(warnaTema, 0f, 0.3f), poster.transform);
        CreateBox("Konten_Poster_1", pos + new Vector3(0, 0.05f, 0.03f), new Vector3(1.12f, 0.42f, 0.02f), CreateMat(new Color(0.88f, 0.90f, 0.92f), 0f, 0.2f), poster.transform);
        CreateBox("Konten_Poster_2", pos + new Vector3(0, -0.48f, 0.03f), new Vector3(1.12f, 0.42f, 0.02f), CreateMat(warnaTema * 0.85f, 0f, 0.3f), poster.transform);
    }

    void CreateAirConditioner(string nama, Vector3 pos)
    {
        GameObject ac = new GameObject(nama);
        Material matBodyAC = CreateMat(new Color(0.95f, 0.96f, 0.98f), 0.05f, 0.65f);
        Material matVent = CreateMat(new Color(0.15f, 0.16f, 0.18f), 0.1f, 0.3f);
        Material matStrip = CreateMat(new Color(0.75f, 0.78f, 0.82f), 0.7f, 0.7f);
        Material matLED = CreateEmissiveMat(Color.green, Color.green * 2.2f);

        CreateBox("Bodi_AC", pos, new Vector3(1.35f, 0.34f, 0.26f), matBodyAC, ac.transform);
        CreateBox("Lis_Silver_AC", pos + new Vector3(0, 0.02f, -0.132f), new Vector3(1.33f, 0.02f, 0.01f), matStrip, ac.transform);
        CreateBox("Ventilasi_AC", pos + new Vector3(0, -0.11f, -0.125f), new Vector3(1.18f, 0.06f, 0.03f), matVent, ac.transform);
        CreateBox("Sirip_Angin_AC", pos + new Vector3(0, -0.12f, -0.145f), new Vector3(1.16f, 0.015f, 0.04f), matBodyAC, ac.transform);
        CreateBox("Indikator_LED_AC", pos + new Vector3(0.55f, -0.04f, -0.133f), new Vector3(0.05f, 0.02f, 0.01f), matLED, ac.transform);
    }

    void CreateWindowWithCurtain(string nama, float posZ, Material matKaca, Material matKusen, Material matMetal, Material matHorden)
    {
        GameObject grup = new GameObject(nama + "_Grup");

        CreateBox(nama + "_Kaca", new Vector3(5.88f, 2.2f, posZ), new Vector3(0.08f, 1.5f, 2.6f), matKaca, grup.transform);

        CreateBox("Kusen_Atas", new Vector3(5.84f, 2.98f, posZ), new Vector3(0.14f, 0.08f, 2.74f), matKusen, grup.transform);
        CreateBox("Kusen_Bawah", new Vector3(5.84f, 1.42f, posZ), new Vector3(0.16f, 0.08f, 2.74f), matKusen, grup.transform);
        CreateBox("Kusen_Sisi_A", new Vector3(5.84f, 2.2f, posZ + 1.33f), new Vector3(0.14f, 1.5f, 0.08f), matKusen, grup.transform);
        CreateBox("Kusen_Sisi_B", new Vector3(5.84f, 2.2f, posZ - 1.33f), new Vector3(0.14f, 1.5f, 0.08f), matKusen, grup.transform);
        CreateBox("Kusen_Tengah", new Vector3(5.84f, 2.2f, posZ), new Vector3(0.12f, 1.5f, 0.06f), matKusen, grup.transform);

        CreateBox("Rel_Gorden", new Vector3(5.72f, 3.18f, posZ), new Vector3(0.04f, 0.04f, 3.2f), matMetal, grup.transform);
        CreateBox("Bracket_A", new Vector3(5.80f, 3.18f, posZ + 1.45f), new Vector3(0.14f, 0.05f, 0.05f), matMetal, grup.transform);
        CreateBox("Bracket_B", new Vector3(5.80f, 3.18f, posZ - 1.45f), new Vector3(0.14f, 0.05f, 0.05f), matMetal, grup.transform);

        for (int i = 0; i < 4; i++)
        {
            float gelombang = (i % 2 == 0) ? 5.71f : 5.75f;
            CreateBox("Horden_Kiri_" + i, new Vector3(gelombang, 2.15f, posZ + 1.15f + (i * 0.11f)), new Vector3(0.05f, 2.05f, 0.12f), matHorden, grup.transform);
            CreateBox("Horden_Kanan_" + i, new Vector3(gelombang, 2.15f, posZ - 1.15f - (i * 0.11f)), new Vector3(0.05f, 2.05f, 0.12f), matHorden, grup.transform);
        }
    }

    void CreateLaptop(string nama, Vector3 pos, float rotY, Material matBody)
    {
        GameObject laptop = new GameObject(nama);
        laptop.transform.position = pos;

        CreateBox("Base_Keyboard", pos, new Vector3(0.36f, 0.02f, 0.25f), matBody, laptop.transform);
        GameObject layar = CreateBox("Layar_Laptop", pos + new Vector3(0, 0.12f, -0.11f), new Vector3(0.36f, 0.23f, 0.015f), matBody, laptop.transform);
        layar.transform.localRotation = Quaternion.Euler(-15f, 0, 0);

        GameObject screenGlow = CreateBox("Display_Laptop", pos + new Vector3(0, 0.12f, -0.102f), new Vector3(0.33f, 0.20f, 0.005f), CreateEmissiveMat(new Color(0.2f, 0.6f, 0.9f), new Color(0.15f, 0.4f, 0.7f)), laptop.transform);
        screenGlow.transform.localRotation = Quaternion.Euler(-15f, 0, 0);

        laptop.transform.rotation = Quaternion.Euler(0, rotY, 0);
    }

    void CreateWallClock(string nama, Vector3 pos, Material matBingkai, Material matJarum)
    {
        GameObject jam = new GameObject(nama);
        GameObject badan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        badan.name = "Bingkai_Jam";
        badan.transform.SetParent(jam.transform);
        badan.transform.position = pos;
        badan.transform.rotation = Quaternion.Euler(90f, 0, 0);
        badan.transform.localScale = new Vector3(0.45f, 0.03f, 0.45f);
        badan.GetComponent<Renderer>().material = matBingkai;

        GameObject muka = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        muka.name = "Muka_Jam";
        muka.transform.SetParent(jam.transform);
        muka.transform.position = pos + new Vector3(0, 0, -0.01f);
        muka.transform.rotation = Quaternion.Euler(90f, 0, 0);
        muka.transform.localScale = new Vector3(0.39f, 0.03f, 0.39f);
        muka.GetComponent<Renderer>().material = CreateMat(Color.white, 0f, 0.2f);

        CreateBox("Jarum_Jam", pos + new Vector3(0.04f, 0.04f, -0.03f), new Vector3(0.11f, 0.015f, 0.01f), matJarum, jam.transform);
        CreateBox("Jarum_Menit", pos + new Vector3(0, 0.07f, -0.03f), new Vector3(0.015f, 0.14f, 0.01f), matJarum, jam.transform);
    }

    void CreatePlantPot(string nama, Vector3 pos)
    {
        GameObject tanaman = new GameObject(nama);
        Material matPot = CreatePlasterMat(new Color(0.76f, 0.42f, 0.28f), 16f);
        Material matDaun = CreatePlasterMat(new Color(0.18f, 0.52f, 0.24f), 22f);

        GameObject pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pot.name = "Pot";
        pot.transform.SetParent(tanaman.transform);
        pot.transform.position = pos + new Vector3(0, 0.22f, 0);
        pot.transform.localScale = new Vector3(0.42f, 0.22f, 0.42f);
        pot.GetComponent<Renderer>().material = matPot;

        GameObject daun1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        daun1.name = "Rimbun_1";
        daun1.transform.SetParent(tanaman.transform);
        daun1.transform.position = pos + new Vector3(0, 0.58f, 0);
        daun1.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
        daun1.GetComponent<Renderer>().material = matDaun;

        GameObject daun2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        daun2.name = "Rimbun_2";
        daun2.transform.SetParent(tanaman.transform);
        daun2.transform.position = pos + new Vector3(0.12f, 0.78f, -0.08f);
        daun2.transform.localScale = new Vector3(0.38f, 0.42f, 0.38f);
        daun2.GetComponent<Renderer>().material = matDaun;
    }

    void CreateTrashBin(string nama, Vector3 pos, Material mat)
    {
        GameObject tong = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tong.name = nama;
        tong.transform.position = pos + new Vector3(0, 0.22f, 0);
        tong.transform.localScale = new Vector3(0.32f, 0.22f, 0.32f);
        tong.GetComponent<Renderer>().material = mat;
    }

    GameObject CreateBox(string nama, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = nama;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        if (parent != null) obj.transform.SetParent(parent);
        obj.GetComponent<Renderer>().material = mat;
        return obj;
    }

    Material CreateMat(Color warna, float metallic = 0f, float smoothness = 0.25f)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = warna;
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    Material CreateEmissiveMat(Color warna, Color emisi)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = warna;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", emisi);
        return mat;
    }

    Material CreateTransparentMat(Color warna)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetFloat("_Surface", 1);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        mat.color = warna;
        return mat;
    }
}