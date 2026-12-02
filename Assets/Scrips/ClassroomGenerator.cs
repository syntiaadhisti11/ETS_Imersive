using UnityEngine;
using UnityEngine.Video;

public class ClassroomGenerator : MonoBehaviour
{
    void Start()
    {
        SetupLightingAndEnvironment();

        // ==========================================
        // INISIALISASI MATERIAL KONTRAS & ELEGAN
        // ==========================================
        Material matKeramikLantai = CreateCeramicTileMat(
            new Color(0.91f, 0.92f, 0.94f),
            new Color(0.72f, 0.74f, 0.77f),
            0.72f
        );

        Material matKayuHinoki = CreateWoodMat(
            new Color(0.89f, 0.76f, 0.58f),
            new Color(0.81f, 0.67f, 0.49f),
            0.40f
        );

        Material matKayuWalnut = CreateWoodMat(
            new Color(0.45f, 0.29f, 0.18f),
            new Color(0.35f, 0.21f, 0.12f),
            0.44f
        );

        Material matDaunPintuModern = CreateMat(new Color(0.86f, 0.83f, 0.78f), 0.05f, 0.48f);
        Material matDindingPutih = CreatePlasterMat(new Color(0.98f, 0.97f, 0.94f), 0.16f);
        Material matPlafonPutih = CreatePlasterMat(new Color(0.99f, 0.99f, 0.98f), 0.10f);

        Material matKacaJendela = CreateTransparentMat(new Color(0.78f, 0.91f, 0.98f, 0.26f));
        Material matKacaPintu = CreateTransparentMat(new Color(0.82f, 0.92f, 0.97f, 0.42f));
        Material matTiraiTipis = CreateTransparentMat(new Color(0.98f, 0.97f, 0.95f, 0.74f));
        Material matTiraiSamping = CreateFabricMat(new Color(0.36f, 0.41f, 0.46f), new Color(0.30f, 0.35f, 0.40f));

        Material matBesiHitam = CreateMat(new Color(0.16f, 0.16f, 0.18f), 0.75f, 0.62f);
        Material matAluminium = CreateMat(new Color(0.84f, 0.86f, 0.89f), 0.88f, 0.80f);
        Material matKainKursi = CreateFabricMat(new Color(0.26f, 0.32f, 0.39f), new Color(0.21f, 0.27f, 0.34f));
        Material matEmas = CreateMat(new Color(0.88f, 0.72f, 0.28f), 0.92f, 0.82f);

        // ==========================================
        // 1. ARSITEKTUR RUANG KELAS ELIT
        // ==========================================
        CreateBox("Lantai_Keramik_Porselen", new Vector3(0, 0, 0), new Vector3(12.4f, 0.2f, 10.4f), matKeramikLantai, null, true, 0.85f);
        CreateBox("Plafon_Utama", new Vector3(0, 4.15f, 0), new Vector3(12.4f, 0.15f, 10.4f), matPlafonPutih, null, true, 0.5f);

        Material matLampuWarm = CreateEmissiveMat(new Color(1f, 0.96f, 0.88f), new Color(1f, 0.92f, 0.78f) * 2.0f);
        for (int i = -2; i <= 2; i++)
        {
            float zPos = i * 2.1f;
            CreateBox("Balok_Plafon_" + i, new Vector3(0, 4.02f, zPos), new Vector3(12.0f, 0.14f, 0.18f), matKayuWalnut, null, true, 0.5f);
            if (i % 2 != 0)
            {
                CreateBox("Lampu_Linear_Kiri_" + i, new Vector3(-2.6f, 3.94f, zPos), new Vector3(3.2f, 0.04f, 0.12f), matLampuWarm);
                CreateBox("Lampu_Linear_Kanan_" + i, new Vector3(2.6f, 3.94f, zPos), new Vector3(3.2f, 0.04f, 0.12f), matLampuWarm);
            }
        }

        CreateBox("Dinding_Depan", new Vector3(0, 2.1f, 5.1f), new Vector3(12.4f, 4.2f, 0.2f), matDindingPutih, null, true, 0.5f);
        CreateBox("Dinding_Belakang", new Vector3(0, 2.1f, -5.1f), new Vector3(12.4f, 4.2f, 0.2f), matDindingPutih, null, true, 0.5f);
        CreateBox("Dinding_Kiri", new Vector3(-6.1f, 2.1f, 0), new Vector3(0.2f, 4.2f, 10.4f), matDindingPutih, null, true, 0.5f);

        CreateBox("Dinding_Kanan_Bawah", new Vector3(6.1f, 0.55f, 0), new Vector3(0.22f, 1.1f, 10.4f), matDindingPutih, null, true, 0.5f);
        CreateBox("Dinding_Kanan_Atas", new Vector3(6.1f, 3.75f, 0), new Vector3(0.22f, 0.9f, 10.4f), matDindingPutih, null, true, 0.5f);
        CreateBox("Pilar_Kanan_Depan", new Vector3(6.1f, 2.1f, 4.3f), new Vector3(0.26f, 4.2f, 1.6f), matDindingPutih, null, true, 0.5f);
        CreateBox("Pilar_Kanan_Tengah", new Vector3(6.1f, 2.1f, 0.0f), new Vector3(0.26f, 4.2f, 0.8f), matDindingPutih, null, true, 0.5f);
        CreateBox("Pilar_Kanan_Belakang", new Vector3(6.1f, 2.1f, -4.3f), new Vector3(0.26f, 4.2f, 1.6f), matDindingPutih, null, true, 0.5f);

        CreateBox("Panel_Kayu_Depan", new Vector3(0, 0.58f, 4.98f), new Vector3(12.0f, 0.96f, 0.04f), matKayuHinoki, null, true, 0.8f);
        CreateBox("List_Kayu_Depan", new Vector3(0, 1.07f, 4.97f), new Vector3(12.0f, 0.05f, 0.06f), matKayuWalnut, null, true, 0.8f);
        CreateBox("Panel_Kayu_Kiri", new Vector3(-5.98f, 0.58f, 0), new Vector3(0.04f, 0.96f, 10.0f), matKayuHinoki, null, true, 0.8f);
        CreateBox("List_Kayu_Kiri", new Vector3(-5.97f, 1.07f, 0), new Vector3(0.06f, 0.05f, 10.0f), matKayuWalnut, null, true, 0.8f);
        CreateBox("Panel_Kayu_Kanan", new Vector3(5.97f, 0.58f, 0), new Vector3(0.04f, 0.96f, 10.0f), matKayuHinoki, null, true, 0.8f);
        CreateBox("List_Kayu_Kanan", new Vector3(5.96f, 1.07f, 0), new Vector3(0.06f, 0.05f, 10.0f), matKayuWalnut, null, true, 0.8f);

        // ==========================================
        // 2. DUA PINTU MODERN DI DINDING KIRI
        // ==========================================
        CreateModernDoor("Pintu_Modern_Depan", new Vector3(-5.96f, 0.1f, 3.6f), matDaunPintuModern, matKayuWalnut, matKacaPintu, matAluminium);
        CreateModernDoor("Pintu_Modern_Belakang", new Vector3(-5.96f, 0.1f, -3.6f), matDaunPintuModern, matKayuWalnut, matKacaPintu, matAluminium);

        // ==========================================
        // 3. JENDELA PANORAMIK & GORDEN GANDA (DINDING KANAN)
        // ==========================================
        CreatePanoramicJapaneseWindow("Jendela_Elit_1", 1.95f, matKacaJendela, matKayuWalnut, matAluminium, matTiraiTipis, matTiraiSamping);
        CreatePanoramicJapaneseWindow("Jendela_Elit_2", -1.95f, matKacaJendela, matKayuWalnut, matAluminium, matTiraiTipis, matTiraiSamping);

        // ==========================================
        // 4. PODIUM & AREA PENGAJAR ELIT
        // ==========================================
        CreateBox("Podium_Dosen", new Vector3(0, 0.16f, 4.15f), new Vector3(11.6f, 0.14f, 1.7f), matKayuWalnut, null, true, 0.6f);
        CreateBox("Lantai_Podium", new Vector3(0, 0.235f, 4.15f), new Vector3(11.5f, 0.02f, 1.62f), matKayuHinoki, null, true, 0.8f);

        Material matPapanJepang = CreatePlasterMat(new Color(0.11f, 0.29f, 0.18f), 0.22f);
        CreateBox("Bingkai_Papan_Utama", new Vector3(-1.45f, 2.22f, 4.96f), new Vector3(4.8f, 1.78f, 0.07f), matKayuWalnut, null, true, 0.7f);
        CreateBox("Papan_Tulis_Utama", new Vector3(-1.45f, 2.22f, 4.93f), new Vector3(4.62f, 1.62f, 0.06f), matPapanJepang, null, true, 0.5f);
        CreateBox("Tatakan_Papan", new Vector3(-1.45f, 1.32f, 4.89f), new Vector3(4.8f, 0.05f, 0.14f), matKayuWalnut, null, true, 0.7f);
        CreateBox("Penghapus_Jepang", new Vector3(-2.6f, 1.37f, 4.88f), new Vector3(0.20f, 0.05f, 0.08f), matBesiHitam);
        CreateBox("Kapur_Putih_1", new Vector3(-2.2f, 1.355f, 4.88f), new Vector3(0.10f, 0.018f, 0.018f), CreateMat(Color.white, 0f, 0.2f));
        CreateBox("Kapur_Kuning", new Vector3(-2.05f, 1.355f, 4.88f), new Vector3(0.10f, 0.018f, 0.018f), CreateMat(new Color(1f, 0.85f, 0.3f), 0f, 0.2f));

        // TULISAN "hihuu" KECIL-SEDANG DI PAPAN TULIS HIJAU
        CreateChalkTextOnBoard("Tulisan_Hihuu", "hihuu", new Vector3(-1.45f, 2.28f, 4.895f));

        // BINGKAI FOTO PRESIDEN & WAKIL PRESIDEN DI ATAS PAPAN TULIS
        CreatePresidentialFrames("Bingkai_Presiden_Wapres", new Vector3(-1.45f, 3.55f, 4.96f), matKayuWalnut, matEmas);

        // ==========================================
        // SMART TV + TOMBOL PLAY INTERAKTIF DI PAPAN TULIS
        // ==========================================
        VideoPlayer tvPlayer = CreateSmartTVWithBroadcast(new Vector3(2.85f, 2.22f, 4.95f), matBesiHitam);
        CreateBoardPlayButton(new Vector3(0.62f, 1.50f, 4.89f), tvPlayer, matBesiHitam, matAluminium);

        // Jam Digital LED Modern di Atas Smart TV
        CreateDigitalClock("Jam_Digital_LED", new Vector3(1.85f, 3.55f, 4.96f), matBesiHitam, matAluminium);
        CreateModernAC("AC_Modern_Kelas", new Vector3(3.45f, 3.55f, 4.86f));

        CreateTeacherDesk("Meja_Pengajar_Elit", new Vector3(-1.5f, 0.24f, 3.85f), matKayuHinoki, matKayuWalnut);
        CreateChair("Kursi_Pengajar_Elit", new Vector3(-1.5f, 0.24f, 4.55f), 180f, matKainKursi, matBesiHitam);
        CreateLaptop("Laptop_Pengajar", new Vector3(-1.25f, 1.095f, 3.88f), 0f, matAluminium);
        CreateBox("Map_Materi_Dosen", new Vector3(-2.05f, 1.105f, 3.85f), new Vector3(0.32f, 0.03f, 0.24f), CreateFabricMat(new Color(0.20f, 0.30f, 0.44f), new Color(0.16f, 0.24f, 0.36f)), null, true, 3f);

        // ==========================================
        // 5. MEJA & KURSI SISWA BERGAYA JEPANG PREMIUM
        // ==========================================
        Color[] warnaBukuJepang = {
            new Color(0.24f, 0.36f, 0.48f),
            new Color(0.68f, 0.32f, 0.28f),
            new Color(0.28f, 0.46f, 0.36f),
            new Color(0.76f, 0.62f, 0.38f)
        };

        float[] posX = { -3.1f, 0.0f, 3.1f };
        float[] posZ = { 1.55f, -0.35f, -2.25f };
        int indeks = 1;

        for (int b = 0; b < posZ.Length; b++)
        {
            for (int k = 0; k < posX.Length; k++)
            {
                Vector3 lokasiMeja = new Vector3(posX[k], 0.1f, posZ[b]);
                CreateJapaneseStudentDesk("Meja_Siswa_" + indeks, lokasiMeja, matKayuHinoki, matBesiHitam, matAluminium);

                Vector3 lokasiKursi = new Vector3(posX[k], 0.1f, posZ[b] - 0.58f);
                CreateJapaneseStudentChair("Kursi_Siswa_" + indeks, lokasiKursi, 0f, matKayuHinoki, matKainKursi, matBesiHitam);

                Color colBuku = warnaBukuJepang[(indeks - 1) % warnaBukuJepang.Length];
                Material matBuku = CreateFabricMat(colBuku, colBuku * 0.85f);
                CreateBox("Buku_Catatan_" + indeks, lokasiMeja + new Vector3(-0.18f, 0.78f, 0.02f), new Vector3(0.24f, 0.022f, 0.32f), matBuku, null, true, 4f);
                CreateBox("Lembar_Kerja_" + indeks, lokasiMeja + new Vector3(0.16f, 0.775f, -0.02f), new Vector3(0.21f, 0.008f, 0.29f), CreateMat(Color.white, 0f, 0.2f));
                CreateBox("Tempat_Pensil_" + indeks, lokasiMeja + new Vector3(0.28f, 0.79f, 0.16f), new Vector3(0.18f, 0.04f, 0.06f), matKainKursi, null, true, 4f);

                indeks++;
            }
        }

        // ==========================================
        // 6. RAK BUKU KAYU BELAKANG KELAS TERISI PENUH
        // ==========================================
        CreateFilledJapaneseBookcase("Rak_Buku_Belakang_Penuh", new Vector3(0.0f, 0.1f, -4.68f), matKayuHinoki, matKayuWalnut);

        // ==========================================
        // 7. HIASAN DINDING & GALERI FOTO
        // ==========================================
        CreateJapaneseNoticeBoard("Mading_Kayu_Kiri", new Vector3(-5.96f, 2.15f, -0.65f), matKayuWalnut, CreatePlasterMat(new Color(0.86f, 0.79f, 0.65f), 0.22f));
        CreateWallArtTrioLeft("Galeri_Foto_Kiri", new Vector3(-5.96f, 2.25f, 1.55f), matKayuWalnut);
        CreateWallDisplayShelvesRight("Rak_Pajangan_Dinding_Kanan", new Vector3(5.92f, 2.15f, 0.0f), matKayuWalnut, matEmas, matAluminium);
        CreateBackWallGallery("Hiasan_Dinding_Belakang", new Vector3(0.0f, 2.55f, -4.96f), matKayuWalnut, matKayuHinoki, matEmas);

        // ==========================================
        // 8. TANAMAN HANYA 1 + HIASAN SUDUT KELAS
        // ==========================================
        CreateLuxuryPlant("Tanaman_Sudut_Depan_Kanan", new Vector3(5.25f, 0.24f, 4.45f), matKayuWalnut);
        CreateStandingEaselBoard("Papan_Jadwal_Berdiri", new Vector3(-5.15f, 0.24f, 4.35f), matKayuWalnut, matKayuHinoki);
        CreateWaterDispenser("Dispenser_Air_Kelas", new Vector3(5.25f, 0.1f, -4.45f), matAluminium, matBesiHitam);
        CreateMinimalistBin("Tempat_Sampah_Kayu", new Vector3(-5.35f, 0.1f, 2.45f), matKayuWalnut, matBesiHitam);
    }

    // ==========================================
    // TULISAN KAPUR "hihuu" DI PAPAN TULIS
    // ==========================================
    void CreateChalkTextOnBoard(string nama, string teks, Vector3 pos)
    {
        GameObject textObj = new GameObject(nama);
        textObj.transform.position = pos;
        textObj.transform.rotation = Quaternion.Euler(0, 0, 0);
        textObj.transform.localScale = new Vector3(0.042f, 0.042f, 0.042f);

        TextMesh tm = textObj.AddComponent<TextMesh>();
        tm.text = teks;
        tm.fontSize = 64;
        tm.characterSize = 1.0f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontStyle = FontStyle.Normal;
        tm.color = new Color(0.96f, 0.96f, 0.93f, 0.92f);
    }

    // ==========================================
    // TOMBOL PLAY/PAUSE KECIL-SEDANG DI PAPAN TULIS
    // ==========================================
    void CreateBoardPlayButton(Vector3 pos, VideoPlayer tvPlayer, Material matBodi, Material matFrame)
    {
        GameObject btnRoot = new GameObject("Tombol_Play_Papan_Tulis");
        btnRoot.transform.position = pos;

        CreateBox("Frame_Tombol_Play", pos, new Vector3(0.28f, 0.14f, 0.025f), matFrame, btnRoot.transform);
        GameObject panelKlik = CreateBox("Panel_Klik_Play", pos + new Vector3(0, 0, -0.008f), new Vector3(0.25f, 0.11f, 0.02f), matBodi, btnRoot.transform);

        GameObject iconPlay = new GameObject("Ikon_Play_Segitiga");
        iconPlay.transform.SetParent(btnRoot.transform);
        iconPlay.transform.position = pos + new Vector3(0, 0, -0.022f);
        MeshFilter mf = iconPlay.AddComponent<MeshFilter>();
        MeshRenderer mr = iconPlay.AddComponent<MeshRenderer>();
        Mesh triMesh = new Mesh();
        triMesh.vertices = new Vector3[]
        {
            new Vector3(-0.025f,  0.032f, 0f),
            new Vector3(-0.025f, -0.032f, 0f),
            new Vector3( 0.035f,  0.000f, 0f)
        };
        triMesh.triangles = new int[] { 0, 2, 1 };
        triMesh.RecalculateNormals();
        mf.mesh = triMesh;
        Material matIconPlay = CreateEmissiveMat(new Color(0.20f, 0.90f, 0.45f), new Color(0.20f, 0.90f, 0.45f) * 2.2f);
        mr.material = matIconPlay;

        GameObject iconPause = new GameObject("Ikon_Pause_Bar");
        iconPause.transform.SetParent(btnRoot.transform);
        iconPause.transform.position = pos + new Vector3(0, 0, -0.022f);
        Material matIconPause = CreateEmissiveMat(new Color(1.0f, 0.72f, 0.20f), new Color(1.0f, 0.72f, 0.20f) * 2.2f);
        CreateBox("Pause_Bar_Kiri", pos + new Vector3(-0.016f, 0, -0.022f), new Vector3(0.014f, 0.056f, 0.006f), matIconPause, iconPause.transform);
        CreateBox("Pause_Bar_Kanan", pos + new Vector3(0.016f, 0, -0.022f), new Vector3(0.014f, 0.056f, 0.006f), matIconPause, iconPause.transform);

        TVPlayButtonTrigger trigger = panelKlik.AddComponent<TVPlayButtonTrigger>();
        trigger.videoPlayer = tvPlayer;
        trigger.playIcon = iconPlay;
        trigger.pauseIcon = iconPause;
        trigger.buttonRenderer = panelKlik.GetComponent<Renderer>();
        trigger.idleColor = new Color(0.14f, 0.20f, 0.18f);
        trigger.playingColor = new Color(0.24f, 0.18f, 0.12f);
        trigger.RefreshVisual();
    }

    // ==========================================
    // SMART TV SIARAN VIDEO ("windah_gta6") / FOTO ("layar_tv")
    // ==========================================
    VideoPlayer CreateSmartTVWithBroadcast(Vector3 pos, Material matFrame)
    {
        CreateBox("Frame_SmartTV", pos, new Vector3(2.8f, 1.60f, 0.08f), matFrame);

        VideoClip clipSiaran = Resources.Load<VideoClip>("windah_gta6");
        if (clipSiaran != null)
        {
            Material matScreen = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            matScreen.color = Color.white;

            GameObject layarVideo = CreatePhotoQuad(
                "Layar_SmartTV_Siaran",
                pos + new Vector3(0, 0, -0.045f),
                Quaternion.Euler(0, 0, 0),
                new Vector2(2.68f, 1.48f),
                matScreen,
                null
            );

            VideoPlayer vp = layarVideo.AddComponent<VideoPlayer>();
            vp.clip = clipSiaran;
            vp.isLooping = true;
            vp.playOnAwake = false;
            vp.renderMode = VideoRenderMode.MaterialOverride;
            vp.targetMaterialRenderer = layarVideo.GetComponent<Renderer>();
            vp.targetMaterialProperty = "_BaseMap";

            AudioSource audioTV = layarVideo.AddComponent<AudioSource>();
            audioTV.spatialBlend = 0.5f;
            audioTV.volume = 0.75f;
            vp.audioOutputMode = VideoAudioOutputMode.AudioSource;
            vp.SetTargetAudioSource(0, audioTV);

            vp.Prepare();
            return vp;
        }

        Texture2D texTV = Resources.Load<Texture2D>("layar_tv");
        if (texTV != null)
        {
            Material matTVPhoto = CreatePhotoMat("layar_tv", Color.white);
            CreatePhotoQuad("Layar_SmartTV_Foto", pos + new Vector3(0, 0, -0.045f), Quaternion.Euler(0, 0, 0), new Vector2(2.68f, 1.48f), matTVPhoto, null);
        }
        else
        {
            Material matLayarSmart = CreateEmissiveMat(new Color(0.14f, 0.38f, 0.62f), new Color(0.08f, 0.24f, 0.42f));
            CreateBox("Layar_SmartTV", pos + new Vector3(0, 0, -0.03f), new Vector3(2.68f, 1.48f, 0.06f), matLayarSmart);
            CreateBox("UI_Header_TV", pos + new Vector3(0, 0.52f, -0.06f), new Vector3(2.45f, 0.18f, 0.03f), CreateMat(new Color(0.95f, 0.96f, 0.98f), 0f, 0.3f));
            CreateBox("UI_Card_Kiri", pos + new Vector3(-0.65f, -0.14f, -0.06f), new Vector3(1.15f, 0.82f, 0.03f), CreateMat(new Color(0.88f, 0.92f, 0.96f), 0f, 0.3f));
            CreateBox("UI_Card_Kanan", pos + new Vector3(0.65f, -0.14f, -0.06f), new Vector3(1.15f, 0.82f, 0.03f), CreateMat(new Color(0.88f, 0.92f, 0.96f), 0f, 0.3f));
        }
        return null;
    }

    // ==========================================
    // BINGKAI RESMI PRESIDEN & WAKIL PRESIDEN ("presiden" & "wapres")
    // ==========================================
    void CreatePresidentialFrames(string nama, Vector3 centerPos, Material matKayu, Material matEmas)
    {
        GameObject group = new GameObject(nama);

        Vector3 posPres = centerPos + new Vector3(-1.35f, 0, 0);
        CreateOfficialPortraitFrame("Bingkai_Presiden", posPres, "presiden", new Color(0.68f, 0.16f, 0.16f), matKayu, matEmas, group.transform);

        Vector3 posGaruda = centerPos + new Vector3(0, 0.04f, 0);
        CreateBox("Bingkai_Garuda", posGaruda, new Vector3(0.46f, 0.54f, 0.04f), matKayu, group.transform);
        CreateBox("List_Emas_Garuda", posGaruda + new Vector3(0, 0, -0.015f), new Vector3(0.40f, 0.48f, 0.02f), matEmas, group.transform);
        Material matGaruda = CreatePhotoMat("garuda", new Color(0.85f, 0.68f, 0.22f));
        CreatePhotoQuad("Lambang_Garuda", posGaruda + new Vector3(0, 0, -0.028f), Quaternion.Euler(0, 0, 0), new Vector2(0.36f, 0.44f), matGaruda, group.transform);

        Vector3 posWapres = centerPos + new Vector3(1.35f, 0, 0);
        CreateOfficialPortraitFrame("Bingkai_Wakil_Presiden", posWapres, "wapres", new Color(0.68f, 0.16f, 0.16f), matKayu, matEmas, group.transform);
    }

    void CreateOfficialPortraitFrame(string nama, Vector3 pos, string resourceName, Color fallbackBg, Material matKayu, Material matEmas, Transform parent)
    {
        GameObject frameObj = new GameObject(nama);
        frameObj.transform.SetParent(parent);

        CreateBox("Bingkai_Luar", pos, new Vector3(0.56f, 0.72f, 0.045f), matKayu, frameObj.transform);
        CreateBox("List_Dalam_Emas", pos + new Vector3(0, 0, -0.018f), new Vector3(0.48f, 0.64f, 0.02f), matEmas, frameObj.transform);
        CreateBox("Matte_Putih", pos + new Vector3(0, 0.02f, -0.024f), new Vector3(0.44f, 0.56f, 0.01f), CreateMat(new Color(0.98f, 0.97f, 0.94f), 0f, 0.2f), frameObj.transform);

        Material matFoto = CreatePhotoMat(resourceName, fallbackBg);
        CreatePhotoQuad("Foto_" + resourceName, pos + new Vector3(0, 0.03f, -0.031f), Quaternion.Euler(0, 0, 0), new Vector2(0.38f, 0.48f), matFoto, frameObj.transform);

        CreateBox("Plat_Nama_Emas", pos + new Vector3(0, -0.255f, -0.031f), new Vector3(0.32f, 0.045f, 0.008f), matEmas, frameObj.transform);
    }

    // ==========================================
    // HELPER UPLOAD & RENDER FOTO DARI ASSETS/RESOURCES
    // ==========================================
    Material CreatePhotoMat(string resourceName, Color fallbackColor)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        Texture2D tex = Resources.Load<Texture2D>(resourceName);
        if (tex != null)
        {
            mat.mainTexture = tex;
            mat.color = Color.white;
        }
        else
        {
            mat.color = fallbackColor;
        }
        mat.SetFloat("_Smoothness", 0.35f);
        return mat;
    }

    GameObject CreatePhotoQuad(string nama, Vector3 pos, Quaternion rot, Vector2 size, Material mat, Transform parent)
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = nama;
        quad.transform.position = pos;
        quad.transform.rotation = rot;
        quad.transform.localScale = new Vector3(size.x, size.y, 1f);
        if (parent != null) quad.transform.SetParent(parent);
        quad.GetComponent<Renderer>().material = mat;
        return quad;
    }

    // ==========================================
    // HIASAN DINDING KIRI (MENDUKUNG FOTO "foto1", "foto2", "foto3")
    // ==========================================
    void CreateWallArtTrioLeft(string nama, Vector3 pos, Material matBingkai)
    {
        GameObject galeri = new GameObject(nama);
        Color[] warnaAksen = {
            new Color(0.18f, 0.32f, 0.46f),
            new Color(0.68f, 0.30f, 0.26f),
            new Color(0.24f, 0.44f, 0.34f)
        };

        for (int i = 0; i < 3; i++)
        {
            float zOff = (i - 1) * 0.72f;
            Vector3 p = pos + new Vector3(0, 0, zOff);
            CreateBox("Bingkai_Kiri_" + i, p, new Vector3(0.04f, 0.92f, 0.56f), matBingkai, galeri.transform);

            string namaFoto = "foto" + (i + 1);
            Material matFoto = CreatePhotoMat(namaFoto, warnaAksen[i]);
            CreatePhotoQuad("Foto_Kiri_" + (i + 1), p + new Vector3(0.023f, 0, 0), Quaternion.Euler(0, -90f, 0), new Vector2(0.46f, 0.80f), matFoto, galeri.transform);
        }
    }

    // ==========================================
    // HIASAN DINDING BELAKANG (MENDUKUNG FOTO "foto4" s/d "foto7")
    // ==========================================
    void CreateBackWallGallery(string nama, Vector3 pos, Material matWalnut, Material matHinoki, Material matEmas)
    {
        GameObject galeri = new GameObject(nama);

        CreateBox("Bingkai_Motto_Utama", pos, new Vector3(2.4f, 0.85f, 0.05f), matWalnut, galeri.transform);
        CreateBox("Papan_Motto_Hinoki", pos + new Vector3(0, 0, 0.02f), new Vector3(2.22f, 0.70f, 0.03f), matHinoki, galeri.transform);
        CreateBox("Aksen_Motto_1", pos + new Vector3(-0.55f, 0, 0.038f), new Vector3(0.45f, 0.42f, 0.01f), matWalnut, galeri.transform);
        CreateBox("Aksen_Motto_2", pos + new Vector3(0.0f, 0, 0.038f), new Vector3(0.45f, 0.42f, 0.01f), matWalnut, galeri.transform);
        CreateBox("Aksen_Motto_3", pos + new Vector3(0.55f, 0, 0.038f), new Vector3(0.45f, 0.42f, 0.01f), matWalnut, galeri.transform);

        float[] xOffsets = { -3.6f, -2.15f, 2.15f, 3.6f };
        Color[] warnaKarya = {
            new Color(0.24f, 0.40f, 0.56f),
            new Color(0.72f, 0.36f, 0.30f),
            new Color(0.28f, 0.48f, 0.38f),
            new Color(0.76f, 0.58f, 0.28f)
        };

        for (int i = 0; i < 4; i++)
        {
            Vector3 p = pos + new Vector3(xOffsets[i], 0, 0);
            CreateBox("Bingkai_Belakang_" + i, p, new Vector3(1.05f, 0.78f, 0.04f), matWalnut, galeri.transform);

            string namaFoto = "foto" + (i + 4);
            Material matFoto = CreatePhotoMat(namaFoto, warnaKarya[i]);
            CreatePhotoQuad("Foto_Belakang_" + (i + 4), p + new Vector3(0, 0, 0.023f), Quaternion.Euler(0, 180f, 0), new Vector2(0.92f, 0.65f), matFoto, galeri.transform);
        }
    }

    // ==========================================
    // PENCAHAYAAN NATURAL
    // ==========================================
    void SetupLightingAndEnvironment()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.66f, 0.64f, 0.60f);

        Light sun = Object.FindFirstObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = new Color(1.0f, 0.94f, 0.84f);
            sun.intensity = 1.55f;
            sun.transform.rotation = Quaternion.Euler(34f, -65f, 0f);
            sun.shadows = LightShadows.Soft;
        }
    }

    // ==========================================
    // JAM DIGITAL LED MODERN
    // ==========================================
    void CreateDigitalClock(string nama, Vector3 pos, Material matBodi, Material matList)
    {
        GameObject jam = new GameObject(nama);
        CreateBox("Bodi_Jam_Digital", pos, new Vector3(0.76f, 0.30f, 0.05f), matBodi, jam.transform);
        CreateBox("Bezel_Dalam_Jam", pos + new Vector3(0, 0, -0.022f), new Vector3(0.70f, 0.24f, 0.015f), matList, jam.transform);
        CreateBox("Layar_Hitam_LED", pos + new Vector3(0, 0, -0.028f), new Vector3(0.66f, 0.20f, 0.01f), CreateMat(new Color(0.05f, 0.06f, 0.08f), 0.1f, 0.85f), jam.transform);

        Material matLED = CreateEmissiveMat(new Color(1.0f, 0.22f, 0.18f), new Color(1.0f, 0.22f, 0.18f) * 2.8f);
        float zLED = pos.z - 0.035f;
        float yCenter = pos.y;

        CreateSevenSegmentDigit(jam.transform, new Vector3(pos.x - 0.22f, yCenter, zLED), 1, matLED);
        CreateSevenSegmentDigit(jam.transform, new Vector3(pos.x - 0.09f, yCenter, zLED), 4, matLED);

        CreateBox("Colon_Top", new Vector3(pos.x, yCenter + 0.032f, zLED), new Vector3(0.018f, 0.018f, 0.008f), matLED, jam.transform);
        CreateBox("Colon_Bot", new Vector3(pos.x, yCenter - 0.032f, zLED), new Vector3(0.018f, 0.018f, 0.008f), matLED, jam.transform);

        CreateSevenSegmentDigit(jam.transform, new Vector3(pos.x + 0.09f, yCenter, zLED), 3, matLED);
        CreateSevenSegmentDigit(jam.transform, new Vector3(pos.x + 0.22f, yCenter, zLED), 0, matLED);
    }

    void CreateSevenSegmentDigit(Transform parent, Vector3 center, int digit, Material matLED)
    {
        float w = 0.062f;
        float h = 0.055f;
        float t = 0.013f;
        float d = 0.006f;

        bool[] seg = new bool[7];
        switch (digit)
        {
            case 0: seg = new bool[] { true, false, true, true, true, true, true }; break;
            case 1: seg = new bool[] { false, false, false, false, false, true, true }; break;
            case 3: seg = new bool[] { true, true, true, false, false, true, true }; break;
            case 4: seg = new bool[] { false, true, false, true, false, true, true }; break;
        }

        if (seg[0]) CreateBox("Seg_T", center + new Vector3(0, h, 0), new Vector3(w, t, d), matLED, parent);
        if (seg[1]) CreateBox("Seg_M", center, new Vector3(w, t, d), matLED, parent);
        if (seg[2]) CreateBox("Seg_B", center + new Vector3(0, -h, 0), new Vector3(w, t, d), matLED, parent);
        if (seg[3]) CreateBox("Seg_TL", center + new Vector3(-w / 2f, h / 2f, 0), new Vector3(t, h, d), matLED, parent);
        if (seg[4]) CreateBox("Seg_BL", center + new Vector3(-w / 2f, -h / 2f, 0), new Vector3(t, h, d), matLED, parent);
        if (seg[5]) CreateBox("Seg_TR", center + new Vector3(w / 2f, h / 2f, 0), new Vector3(t, h, d), matLED, parent);
        if (seg[6]) CreateBox("Seg_BR", center + new Vector3(w / 2f, -h / 2f, 0), new Vector3(t, h, d), matLED, parent);
    }

    // ==========================================
    // LAPTOP PENGAJAR MENGHADAP KE KURSI PENGAJAR
    // ==========================================
    void CreateLaptop(string nama, Vector3 pos, float rotY, Material matBody)
    {
        GameObject laptop = new GameObject(nama);
        laptop.transform.position = pos;

        Material matKeyboard = CreateMat(new Color(0.15f, 0.16f, 0.18f), 0.2f, 0.4f);

        CreateBox("Base_Keyboard", pos, new Vector3(0.38f, 0.016f, 0.26f), matBody, laptop.transform);
        CreateBox("Tombol_Keyboard", pos + new Vector3(0, 0.010f, 0.02f), new Vector3(0.32f, 0.005f, 0.13f), matKeyboard, laptop.transform);
        CreateBox("Touchpad", pos + new Vector3(0, 0.010f, 0.095f), new Vector3(0.11f, 0.005f, 0.065f), CreateMat(new Color(0.75f, 0.77f, 0.80f), 0.7f, 0.7f), laptop.transform);

        GameObject layarPivot = new GameObject("Pivot_Layar");
        layarPivot.transform.SetParent(laptop.transform);
        layarPivot.transform.position = pos + new Vector3(0, 0.008f, -0.12f);

        CreateBox("Casing_Layar", pos + new Vector3(0, 0.125f, -0.12f), new Vector3(0.38f, 0.24f, 0.012f), matBody, layarPivot.transform);
        CreateBox("Bezel_Layar", pos + new Vector3(0, 0.125f, -0.115f), new Vector3(0.365f, 0.225f, 0.006f), matKeyboard, layarPivot.transform);
        CreateBox("Display_Laptop", pos + new Vector3(0, 0.125f, -0.112f), new Vector3(0.345f, 0.205f, 0.004f), CreateEmissiveMat(new Color(0.22f, 0.56f, 0.88f), new Color(0.18f, 0.45f, 0.72f)), layarPivot.transform);

        layarPivot.transform.localRotation = Quaternion.Euler(-14f, 0, 0);
        laptop.transform.rotation = Quaternion.Euler(0, rotY, 0);
    }

    // ==========================================
    // RAK BUKU BELAKANG KELAS TERISI PENUH (18 SLOT)
    // ==========================================
    void CreateFilledJapaneseBookcase(string nama, Vector3 pos, Material matHinoki, Material matWalnut)
    {
        GameObject rak = new GameObject(nama);
        float totalW = 5.4f;
        float tinggi = 1.42f;
        float dalam = 0.44f;

        CreateBox("Top_Rak", pos + new Vector3(0, tinggi, 0), new Vector3(totalW + 0.08f, 0.05f, dalam + 0.04f), matWalnut, rak.transform, true, 0.7f);
        CreateBox("Base_Rak", pos + new Vector3(0, 0.04f, 0), new Vector3(totalW, 0.08f, dalam), matWalnut, rak.transform, true, 0.7f);
        CreateBox("Belakang_Rak", pos + new Vector3(0, tinggi / 2f, -dalam / 2f + 0.02f), new Vector3(totalW, tinggi, 0.03f), matHinoki, rak.transform, true, 0.9f);

        int kolom = 6;
        int tingkat = 3;
        float lebarKotak = totalW / kolom;
        float tinggiKotak = (tinggi - 0.08f) / tingkat;

        for (int k = 0; k <= kolom; k++)
        {
            float x = -totalW / 2f + (k * lebarKotak);
            CreateBox("Sekat_V_" + k, pos + new Vector3(x, tinggi / 2f, 0), new Vector3(0.035f, tinggi, dalam), matHinoki, rak.transform, true, 0.9f);
        }

        for (int t = 1; t < tingkat; t++)
        {
            float y = 0.08f + t * tinggiKotak;
            CreateBox("Sekat_H_" + t, pos + new Vector3(0, y, 0), new Vector3(totalW, 0.03f, dalam), matHinoki, rak.transform, true, 0.9f);
        }

        Material[] matKoleksiBuku = {
            CreateFabricMat(new Color(0.18f, 0.30f, 0.46f), new Color(0.13f, 0.22f, 0.35f)),
            CreateFabricMat(new Color(0.68f, 0.26f, 0.24f), new Color(0.52f, 0.18f, 0.16f)),
            CreateFabricMat(new Color(0.24f, 0.44f, 0.34f), new Color(0.18f, 0.34f, 0.25f)),
            CreateFabricMat(new Color(0.78f, 0.60f, 0.28f), new Color(0.62f, 0.46f, 0.20f)),
            CreateFabricMat(new Color(0.38f, 0.32f, 0.48f), new Color(0.28f, 0.23f, 0.36f)),
            CreateFabricMat(new Color(0.88f, 0.85f, 0.78f), new Color(0.74f, 0.70f, 0.64f)),
            CreateFabricMat(new Color(0.25f, 0.46f, 0.56f), new Color(0.18f, 0.35f, 0.44f))
        };

        for (int t = 0; t < tingkat; t++)
        {
            float dasarY = 0.08f + (t * tinggiKotak) + 0.015f;
            for (int k = 0; k < kolom; k++)
            {
                float pusatX = -totalW / 2f + (k * lebarKotak) + (lebarKotak / 2f);
                int seed = t * 10 + k;

                if (t == 0 && (k == 1 || k == 4))
                {
                    Material matTas = matKoleksiBuku[k % matKoleksiBuku.Length];
                    CreateBox("Tas_Siswa_" + seed, pos + new Vector3(pusatX - 0.14f, dasarY + 0.15f, 0.02f), new Vector3(0.28f, 0.30f, 0.26f), matTas, rak.transform, true, 3f);
                    CreateBox("Tutup_Tas_" + seed, pos + new Vector3(pusatX - 0.14f, dasarY + 0.22f, 0.14f), new Vector3(0.26f, 0.14f, 0.03f), matWalnut, rak.transform);

                    for (int h = 0; h < 4; h++)
                    {
                        CreateBox("Buku_Tumpuk_" + seed + "_" + h, pos + new Vector3(pusatX + 0.18f, dasarY + 0.022f + (h * 0.044f), 0.02f), new Vector3(0.24f, 0.04f, 0.30f), matKoleksiBuku[(seed + h) % matKoleksiBuku.Length], rak.transform);
                    }
                }
                else if (t == 2 && (k == 2 || k == 3))
                {
                    for (int bf = 0; bf < 5; bf++)
                    {
                        float bx = pusatX - 0.32f + (bf * 0.16f);
                        CreateBox("Box_File_" + seed + "_" + bf, pos + new Vector3(bx, dasarY + 0.155f, 0.02f), new Vector3(0.13f, 0.31f, 0.30f), matKoleksiBuku[(seed + bf) % matKoleksiBuku.Length], rak.transform);
                        CreateBox("Label_File_" + seed + "_" + bf, pos + new Vector3(bx, dasarY + 0.22f, 0.172f), new Vector3(0.07f, 0.05f, 0.005f), CreateMat(Color.white, 0f, 0.2f), rak.transform);
                    }
                }
                else
                {
                    int jumlahBuku = 13;
                    float startX = pusatX - (lebarKotak / 2f) + 0.055f;
                    for (int b = 0; b < jumlahBuku; b++)
                    {
                        float tinggiBuku = 0.23f + ((b * 7 + seed * 3) % 5) * 0.018f;
                        float tebalBuku = 0.052f;
                        float bx = startX + (b * 0.061f);
                        Material matB = matKoleksiBuku[(b + seed) % matKoleksiBuku.Length];
                        CreateBox("Buku_Rak_" + seed + "_" + b, pos + new Vector3(bx, dasarY + tinggiBuku / 2f, 0.02f), new Vector3(tebalBuku, tinggiBuku, 0.28f), matB, rak.transform);
                    }
                }
            }
        }
    }

    // ==========================================
    // HIASAN DINDING KANAN (RAK PAJANGAN + PIALA & GLOBE)
    // ==========================================
    void CreateWallDisplayShelvesRight(string nama, Vector3 pos, Material matKayu, Material matEmas, Material matMetal)
    {
        GameObject rakDinding = new GameObject(nama);
        CreateBox("Ambalan_Atas", pos + new Vector3(0, 0.35f, 0), new Vector3(0.22f, 0.04f, 0.68f), matKayu, rakDinding.transform);
        CreateBox("Ambalan_Bawah", pos + new Vector3(0, -0.25f, 0), new Vector3(0.22f, 0.04f, 0.68f), matKayu, rakDinding.transform);

        CreateBox("Alas_Piala", pos + new Vector3(0, 0.40f, 0.16f), new Vector3(0.10f, 0.06f, 0.10f), matKayu, rakDinding.transform);
        GameObject piala = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        piala.name = "Badan_Piala";
        piala.transform.SetParent(rakDinding.transform);
        piala.transform.position = pos + new Vector3(0, 0.51f, 0.16f);
        piala.transform.localScale = new Vector3(0.09f, 0.08f, 0.09f);
        piala.GetComponent<Renderer>().material = matEmas;

        CreateBox("Kaki_Globe", pos + new Vector3(0, 0.39f, -0.16f), new Vector3(0.09f, 0.04f, 0.09f), matMetal, rakDinding.transform);
        GameObject globe = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        globe.name = "Bola_Globe";
        globe.transform.SetParent(rakDinding.transform);
        globe.transform.position = pos + new Vector3(0, 0.50f, -0.16f);
        globe.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
        globe.GetComponent<Renderer>().material = CreateMat(new Color(0.22f, 0.48f, 0.72f), 0.1f, 0.6f);

        CreateBox("Buku_Pajang_1", pos + new Vector3(0, -0.20f, 0.10f), new Vector3(0.16f, 0.05f, 0.24f), CreateMat(new Color(0.68f, 0.28f, 0.25f), 0f, 0.3f), rakDinding.transform);
        CreateBox("Buku_Pajang_2", pos + new Vector3(0, -0.15f, 0.10f), new Vector3(0.15f, 0.05f, 0.22f), CreateMat(new Color(0.22f, 0.36f, 0.52f), 0f, 0.3f), rakDinding.transform);
        CreateBox("Jam_Meja_Mini", pos + new Vector3(0, -0.16f, -0.18f), new Vector3(0.08f, 0.14f, 0.14f), matMetal, rakDinding.transform);
    }

    // ==========================================
    // HIASAN PENGGANTI TANAMAN (STANDING EASEL & WATER DISPENSER)
    // ==========================================
    void CreateStandingEaselBoard(string nama, Vector3 pos, Material matWalnut, Material matHinoki)
    {
        GameObject easel = new GameObject(nama);
        CreateBox("Kaki_Easel_Kiri", pos + new Vector3(-0.26f, 0.72f, -0.05f), new Vector3(0.045f, 1.44f, 0.045f), matWalnut, easel.transform);
        CreateBox("Kaki_Easel_Kanan", pos + new Vector3(0.26f, 0.72f, -0.05f), new Vector3(0.045f, 1.44f, 0.045f), matWalnut, easel.transform);
        CreateBox("Kaki_Easel_Belakang", pos + new Vector3(0, 0.68f, 0.18f), new Vector3(0.045f, 1.36f, 0.045f), matWalnut, easel.transform);

        CreateBox("Bingkai_Easel", pos + new Vector3(0, 1.05f, -0.08f), new Vector3(0.68f, 0.86f, 0.04f), matWalnut, easel.transform);
        CreateBox("Papan_Putih_Easel", pos + new Vector3(0, 1.05f, -0.095f), new Vector3(0.60f, 0.78f, 0.02f), CreateMat(new Color(0.98f, 0.97f, 0.95f), 0f, 0.25f), easel.transform);
        CreateBox("Header_Jadwal", pos + new Vector3(0, 1.32f, -0.105f), new Vector3(0.50f, 0.10f, 0.01f), CreateMat(new Color(0.18f, 0.34f, 0.48f), 0f, 0.3f), easel.transform);
        CreateBox("Tabel_Jadwal", pos + new Vector3(0, 0.98f, -0.105f), new Vector3(0.50f, 0.44f, 0.01f), matHinoki, easel.transform);
    }

    void CreateWaterDispenser(string nama, Vector3 pos, Material matBodi, Material matHitam)
    {
        GameObject disp = new GameObject(nama);
        CreateBox("Kabinet_Dispenser", pos + new Vector3(0, 0.48f, 0), new Vector3(0.38f, 0.96f, 0.38f), matBodi, disp.transform);
        CreateBox("Ceruk_Kran", pos + new Vector3(-0.08f, 0.76f, 0), new Vector3(0.24f, 0.24f, 0.28f), matHitam, disp.transform);
        CreateBox("Kran_Panas", pos + new Vector3(-0.14f, 0.84f, 0.06f), new Vector3(0.03f, 0.04f, 0.03f), CreateMat(new Color(0.85f, 0.22f, 0.20f), 0.3f, 0.6f), disp.transform);
        CreateBox("Kran_Dingin", pos + new Vector3(-0.14f, 0.84f, -0.06f), new Vector3(0.03f, 0.04f, 0.03f), CreateMat(new Color(0.20f, 0.55f, 0.88f), 0.3f, 0.6f), disp.transform);

        GameObject galon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        galon.name = "Galon_Air";
        galon.transform.SetParent(disp.transform);
        galon.transform.position = pos + new Vector3(0, 1.18f, 0);
        galon.transform.localScale = new Vector3(0.30f, 0.22f, 0.30f);
        galon.GetComponent<Renderer>().material = CreateTransparentMat(new Color(0.65f, 0.88f, 0.98f, 0.55f));
    }

    // ==========================================
    // GENERATOR TEKSTUR KERAMIK PORSELEN HALUS
    // ==========================================
    Material CreateCeramicTileMat(Color warnaKeramik, Color warnaNat, float smoothness)
    {
        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        int jumlahKotak = 2;
        int ukuranKotak = size / jumlahKotak;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int lokalX = x % ukuranKotak;
                int lokalY = y % ukuranKotak;

                if (lokalX < 3 || lokalY < 3)
                {
                    tex.SetPixel(x, y, warnaNat);
                }
                else
                {
                    float marble1 = Mathf.PerlinNoise(x * 0.015f, y * 0.015f) - 0.5f;
                    float marble2 = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) - 0.5f;
                    float delta = (marble1 * 0.025f) + (marble2 * 0.010f);
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(warnaKeramik.r + delta),
                        Mathf.Clamp01(warnaKeramik.g + delta),
                        Mathf.Clamp01(warnaKeramik.b + delta)
                    ));
                }
            }
        }
        tex.Apply(true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 8;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    Material CreateWoodMat(Color warnaTerang, Color warnaSerat, float smoothness)
    {
        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = x / (float)size * 8f;
                float ny = y / (float)size * 1.2f;
                float grain = Mathf.Sin(nx * Mathf.PI + Mathf.PerlinNoise(nx * 0.45f, ny * 1.6f) * 2.8f) * 0.5f + 0.5f;
                float fine = Mathf.PerlinNoise(x * 0.06f, y * 0.015f) * 0.14f;
                tex.SetPixel(x, y, Color.Lerp(warnaSerat, warnaTerang, Mathf.Clamp01(grain * 0.86f + fine)));
            }
        }
        tex.Apply(true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 8;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    Material CreateFabricMat(Color warnaUtama, Color warnaBenang)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float weaveX = Mathf.Sin(x * Mathf.PI * 0.5f) * 0.5f + 0.5f;
                float weaveY = Mathf.Sin(y * Mathf.PI * 0.5f) * 0.5f + 0.5f;
                float weave = (weaveX * 0.5f + weaveY * 0.5f);
                float softNoise = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.18f;
                tex.SetPixel(x, y, Color.Lerp(warnaBenang, warnaUtama, Mathf.Clamp01(weave * 0.78f + softNoise)));
            }
        }
        tex.Apply(true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 8;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.SetFloat("_Smoothness", 0.12f);
        return mat;
    }

    Material CreatePlasterMat(Color warnaDasar, float smoothness)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n1 = Mathf.PerlinNoise(x * 0.035f, y * 0.035f) - 0.5f;
                float n2 = Mathf.PerlinNoise(x * 0.12f, y * 0.12f) - 0.5f;
                float delta = (n1 * 0.035f) + (n2 * 0.015f);
                tex.SetPixel(x, y, new Color(
                    Mathf.Clamp01(warnaDasar.r + delta),
                    Mathf.Clamp01(warnaDasar.g + delta),
                    Mathf.Clamp01(warnaDasar.b + delta)
                ));
            }
        }
        tex.Apply(true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 4;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = tex;
        mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    // ==========================================
    // HELPER OBJEK DENGAN AUTO-TILING UV (ANTI MELAR)
    // ==========================================
    GameObject CreateBox(string nama, Vector3 pos, Vector3 scale, Material mat, Transform parent = null, bool autoTile = false, float tileDensity = 1.0f)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = nama;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        if (parent != null) obj.transform.SetParent(parent);

        Renderer rend = obj.GetComponent<Renderer>();
        rend.material = mat;

        if (autoTile && mat.mainTexture != null)
        {
            float dim1 = Mathf.Max(scale.x, scale.z);
            float dim2 = Mathf.Max(scale.y, Mathf.Min(scale.x, scale.z));
            rend.material.mainTextureScale = new Vector2(
                Mathf.Max(0.5f, dim1 * tileDensity),
                Mathf.Max(0.5f, dim2 * tileDensity)
            );
        }

        return obj;
    }

    // ==========================================
    // HELPER PINTU MODERN ARSITEKTURAL (FLUSH DOOR)
    // ==========================================
    void CreateModernDoor(string nama, Vector3 pos, Material matDaunPintu, Material matKusen, Material matKaca, Material matMetal)
    {
        GameObject pintu = new GameObject(nama);
        float tinggi = 2.42f;
        float lebarZ = 1.15f;

        CreateBox("Kusen_Atas", pos + new Vector3(0.02f, tinggi + 0.04f, 0), new Vector3(0.15f, 0.08f, lebarZ + 0.14f), matKusen, pintu.transform, true, 0.8f);
        CreateBox("Kusen_Kiri", pos + new Vector3(0.02f, tinggi / 2f, lebarZ / 2f + 0.035f), new Vector3(0.15f, tinggi, 0.07f), matKusen, pintu.transform, true, 0.8f);
        CreateBox("Kusen_Kanan", pos + new Vector3(0.02f, tinggi / 2f, -lebarZ / 2f - 0.035f), new Vector3(0.15f, tinggi, 0.07f), matKusen, pintu.transform, true, 0.8f);

        CreateBox("Daun_Pintu_Modern", pos + new Vector3(0.01f, tinggi / 2f, 0), new Vector3(0.055f, tinggi - 0.01f, lebarZ - 0.01f), matDaunPintu, pintu.transform);

        CreateBox("List_Aksen_Atas", pos + new Vector3(0.04f, 1.88f, 0), new Vector3(0.008f, 0.015f, lebarZ - 0.08f), matMetal, pintu.transform);
        CreateBox("List_Aksen_Bawah", pos + new Vector3(0.04f, 0.55f, 0), new Vector3(0.008f, 0.015f, lebarZ - 0.08f), matMetal, pintu.transform);

        float glassZ = 0.28f;
        CreateBox("Bingkai_Kaca_Pintu", pos + new Vector3(0.01f, 1.48f, glassZ), new Vector3(0.068f, 1.42f, 0.24f), matKusen, pintu.transform);
        CreateBox("Kaca_Vision_Panel", pos + new Vector3(0.01f, 1.48f, glassZ), new Vector3(0.074f, 1.32f, 0.17f), matKaca, pintu.transform);

        CreateBox("Engsel_Atas", pos + new Vector3(0.045f, 2.12f, lebarZ / 2f - 0.02f), new Vector3(0.02f, 0.11f, 0.025f), matMetal, pintu.transform);
        CreateBox("Engsel_Tengah", pos + new Vector3(0.045f, 1.22f, lebarZ / 2f - 0.02f), new Vector3(0.02f, 0.11f, 0.025f), matMetal, pintu.transform);
        CreateBox("Engsel_Bawah", pos + new Vector3(0.045f, 0.32f, lebarZ / 2f - 0.02f), new Vector3(0.02f, 0.11f, 0.025f), matMetal, pintu.transform);

        float handleZ = -lebarZ / 2f + 0.12f;
        CreateBox("Rosette_Handle", pos + new Vector3(0.042f, 1.05f, handleZ), new Vector3(0.012f, 0.06f, 0.06f), matMetal, pintu.transform);
        CreateBox("Leher_Handle", pos + new Vector3(0.065f, 1.05f, handleZ), new Vector3(0.045f, 0.02f, 0.02f), matMetal, pintu.transform);
        CreateBox("Tuas_Handle", pos + new Vector3(0.085f, 1.05f, handleZ + 0.065f), new Vector3(0.018f, 0.022f, 0.14f), matMetal, pintu.transform);
        CreateBox("Plat_Kunci", pos + new Vector3(0.042f, 0.94f, handleZ), new Vector3(0.012f, 0.06f, 0.06f), matMetal, pintu.transform);
    }

    // ==========================================
    // HELPER ARSITEKTUR & FURNITUR LAINNYA
    // ==========================================
    void CreatePanoramicJapaneseWindow(string nama, float posZ, Material matKaca, Material matKusen, Material matRel, Material matSheer, Material matGorden)
    {
        GameObject win = new GameObject(nama);
        float lebarZ = 3.1f;

        CreateBox("Kaca_Panorama", new Vector3(6.02f, 2.2f, posZ), new Vector3(0.06f, 2.2f, lebarZ), matKaca, win.transform);

        CreateBox("Kusen_Atas", new Vector3(5.98f, 3.32f, posZ), new Vector3(0.16f, 0.08f, lebarZ + 0.12f), matKusen, win.transform, true, 0.7f);
        CreateBox("Ambang_Bawah", new Vector3(5.94f, 1.10f, posZ), new Vector3(0.24f, 0.07f, lebarZ + 0.16f), matKusen, win.transform, true, 0.7f);
        CreateBox("Kusen_Samping_A", new Vector3(5.98f, 2.2f, posZ + lebarZ / 2f), new Vector3(0.16f, 2.2f, 0.08f), matKusen, win.transform, true, 0.7f);
        CreateBox("Kusen_Samping_B", new Vector3(5.98f, 2.2f, posZ - lebarZ / 2f), new Vector3(0.16f, 2.2f, 0.08f), matKusen, win.transform, true, 0.7f);
        CreateBox("Bingkai_Tengah_Vertikal", new Vector3(5.98f, 2.2f, posZ), new Vector3(0.12f, 2.2f, 0.07f), matKusen, win.transform, true, 0.7f);
        CreateBox("Bingkai_Horizontal_Atas", new Vector3(5.98f, 2.75f, posZ), new Vector3(0.10f, 0.06f, lebarZ), matKusen, win.transform, true, 0.7f);

        CreateBox("Rel_Gorden_Elit", new Vector3(5.84f, 3.48f, posZ), new Vector3(0.05f, 0.04f, lebarZ + 0.35f), matRel, win.transform);
        CreateBox("Sheer_Curtain", new Vector3(5.88f, 2.22f, posZ), new Vector3(0.02f, 2.38f, lebarZ - 0.3f), matSheer, win.transform);

        for (int i = 0; i < 4; i++)
        {
            float wave = (i % 2 == 0) ? 5.82f : 5.86f;
            CreateBox("Gorden_Kiri_" + i, new Vector3(wave, 2.22f, posZ + 1.25f + (i * 0.11f)), new Vector3(0.05f, 2.42f, 0.12f), matGorden, win.transform, true, 2.5f);
            CreateBox("Gorden_Kanan_" + i, new Vector3(wave, 2.22f, posZ - 1.25f - (i * 0.11f)), new Vector3(0.05f, 2.42f, 0.12f), matGorden, win.transform, true, 2.5f);
        }
    }

    void CreateTeacherDesk(string nama, Vector3 pos, Material matHinoki, Material matWalnut)
    {
        GameObject desk = new GameObject(nama);
        float w = 2.1f;
        float h = 0.82f;
        float d = 0.90f;

        CreateBox("Daun_Meja_Dosen", pos + new Vector3(0, h, 0), new Vector3(w, 0.06f, d), matHinoki, desk.transform, true, 1.0f);
        CreateBox("Panel_Depan_Meja", pos + new Vector3(0, h / 2f, -d / 2f + 0.04f), new Vector3(w - 0.08f, h - 0.06f, 0.04f), matWalnut, desk.transform, true, 0.8f);
        CreateBox("Panel_Kiri_Meja", pos + new Vector3(-w / 2f + 0.04f, h / 2f, 0), new Vector3(0.06f, h, d), matWalnut, desk.transform, true, 0.8f);
        CreateBox("Panel_Kanan_Meja", pos + new Vector3(w / 2f - 0.04f, h / 2f, 0), new Vector3(0.06f, h, d), matWalnut, desk.transform, true, 0.8f);
        CreateBox("Laci_Dosen", pos + new Vector3(w / 2f - 0.30f, h - 0.18f, 0.05f), new Vector3(0.46f, 0.24f, d - 0.12f), matHinoki, desk.transform, true, 1.0f);
    }

    void CreateJapaneseStudentDesk(string nama, Vector3 pos, Material matKayu, Material matBesi, Material matHook)
    {
        GameObject desk = new GameObject(nama);
        float w = 0.85f;
        float h = 0.76f;
        float d = 0.56f;

        CreateBox("Daun_Meja", pos + new Vector3(0, h, 0), new Vector3(w, 0.04f, d), matKayu, desk.transform, true, 1.2f);
        CreateBox("Laci_Bawah", pos + new Vector3(0, h - 0.09f, 0), new Vector3(w - 0.14f, 0.02f, d - 0.10f), matBesi, desk.transform);
        CreateBox("Dinding_Laci_Kiri", pos + new Vector3(-w / 2f + 0.08f, h - 0.05f, 0), new Vector3(0.02f, 0.08f, d - 0.10f), matBesi, desk.transform);
        CreateBox("Dinding_Laci_Kanan", pos + new Vector3(w / 2f - 0.08f, h - 0.05f, 0), new Vector3(0.02f, 0.08f, d - 0.10f), matBesi, desk.transform);
        CreateBox("Dinding_Laci_Depan", pos + new Vector3(0, h - 0.05f, d / 2f - 0.06f), new Vector3(w - 0.14f, 0.08f, 0.02f), matBesi, desk.transform);

        float ox = (w / 2f) - 0.05f;
        float oz = (d / 2f) - 0.05f;
        CreateBox("Kaki_1", pos + new Vector3(-ox, h / 2f, -oz), new Vector3(0.035f, h, 0.035f), matBesi, desk.transform);
        CreateBox("Kaki_2", pos + new Vector3(ox, h / 2f, -oz), new Vector3(0.035f, h, 0.035f), matBesi, desk.transform);
        CreateBox("Kaki_3", pos + new Vector3(-ox, h / 2f, oz), new Vector3(0.035f, h, 0.035f), matBesi, desk.transform);
        CreateBox("Kaki_4", pos + new Vector3(ox, h / 2f, oz), new Vector3(0.035f, h, 0.035f), matBesi, desk.transform);
        CreateBox("Palang_Kiri", pos + new Vector3(-ox, 0.16f, 0), new Vector3(0.025f, 0.025f, d - 0.10f), matBesi, desk.transform);
        CreateBox("Palang_Kanan", pos + new Vector3(ox, 0.16f, 0), new Vector3(0.025f, 0.025f, d - 0.10f), matBesi, desk.transform);
        CreateBox("Pengait_Tas", pos + new Vector3(ox + 0.025f, h - 0.12f, 0), new Vector3(0.03f, 0.05f, 0.02f), matHook, desk.transform);
    }

    void CreateJapaneseStudentChair(string nama, Vector3 pos, float rotY, Material matKayu, Material matKain, Material matBesi)
    {
        GameObject chair = new GameObject(nama);
        chair.transform.position = pos;

        float hDuduk = 0.44f;
        float w = 0.44f;

        CreateBox("Dudukan_Kayu", pos + new Vector3(0, hDuduk, 0), new Vector3(w, 0.025f, w), matKayu, chair.transform, true, 1.2f);
        CreateBox("Bantalan_Kain", pos + new Vector3(0, hDuduk + 0.02f, 0), new Vector3(w - 0.04f, 0.025f, w - 0.04f), matKain, chair.transform, true, 3.5f);

        CreateBox("Sandaran_Kayu", pos + new Vector3(0, hDuduk + 0.30f, -w / 2f + 0.02f), new Vector3(w, 0.24f, 0.03f), matKayu, chair.transform, true, 1.2f);
        CreateBox("Tiang_Kiri", pos + new Vector3(-w / 2f + 0.05f, hDuduk + 0.15f, -w / 2f + 0.02f), new Vector3(0.025f, 0.32f, 0.025f), matBesi, chair.transform);
        CreateBox("Tiang_Kanan", pos + new Vector3(w / 2f - 0.05f, hDuduk + 0.15f, -w / 2f + 0.02f), new Vector3(0.025f, 0.32f, 0.025f), matBesi, chair.transform);

        float off = (w / 2f) - 0.04f;
        CreateBox("Kaki_1", pos + new Vector3(-off, hDuduk / 2f, -off), new Vector3(0.03f, hDuduk, 0.03f), matBesi, chair.transform);
        CreateBox("Kaki_2", pos + new Vector3(off, hDuduk / 2f, -off), new Vector3(0.03f, hDuduk, 0.03f), matBesi, chair.transform);
        CreateBox("Kaki_3", pos + new Vector3(-off, hDuduk / 2f, off), new Vector3(0.03f, hDuduk, 0.03f), matBesi, chair.transform);
        CreateBox("Kaki_4", pos + new Vector3(off, hDuduk / 2f, off), new Vector3(0.03f, hDuduk, 0.03f), matBesi, chair.transform);

        chair.transform.rotation = Quaternion.Euler(0, rotY, 0);
    }

    void CreateJapaneseNoticeBoard(string nama, Vector3 pos, Material matBingkai, Material matLatar)
    {
        GameObject mading = new GameObject(nama);
        CreateBox("Bingkai_Mading", pos, new Vector3(0.05f, 1.35f, 1.85f), matBingkai, mading.transform, true, 0.7f);
        CreateBox("Latar_Mading", pos + new Vector3(0.02f, 0, 0), new Vector3(0.03f, 1.24f, 1.74f), matLatar, mading.transform, true, 1.0f);

        Color[] warnaKertas = {
            Color.white,
            new Color(0.96f, 0.94f, 0.86f),
            new Color(0.84f, 0.90f, 0.94f)
        };

        for (int i = 0; i < 3; i++)
        {
            float zOff = -0.52f + (i * 0.52f);
            CreateBox("Poster_Jepang_" + i, pos + new Vector3(0.04f, 0.02f, zOff), new Vector3(0.01f, 0.72f, 0.42f), CreateMat(warnaKertas[i], 0f, 0.2f), mading.transform);
        }
    }

    void CreateModernAC(string nama, Vector3 pos)
    {
        GameObject ac = new GameObject(nama);
        Material matBody = CreateMat(new Color(0.96f, 0.96f, 0.97f), 0.1f, 0.7f);
        Material matVent = CreateMat(new Color(0.14f, 0.14f, 0.16f), 0.2f, 0.4f);
        Material matLED = CreateEmissiveMat(new Color(0.3f, 0.9f, 0.6f), new Color(0.3f, 0.9f, 0.6f) * 2f);

        CreateBox("Bodi_AC", pos, new Vector3(1.45f, 0.34f, 0.26f), matBody, ac.transform);
        CreateBox("Ventilasi_AC", pos + new Vector3(0, -0.11f, -0.125f), new Vector3(1.28f, 0.05f, 0.03f), matVent, ac.transform);
        CreateBox("LED_AC", pos + new Vector3(0.58f, -0.04f, -0.133f), new Vector3(0.05f, 0.018f, 0.01f), matLED, ac.transform);
    }

    void CreateLuxuryPlant(string nama, Vector3 pos, Material matPot)
    {
        GameObject tanaman = new GameObject(nama);
        Material matDaun = CreatePlasterMat(new Color(0.16f, 0.42f, 0.22f), 0.25f);
        Material matBatang = CreateWoodMat(new Color(0.42f, 0.28f, 0.16f), new Color(0.28f, 0.18f, 0.10f), 0.2f);

        CreateBox("Pot_Kayu_Modern", pos + new Vector3(0, 0.25f, 0), new Vector3(0.42f, 0.50f, 0.42f), matPot, tanaman.transform, true, 1.0f);
        CreateBox("Batang_Pohon", pos + new Vector3(0, 0.65f, 0), new Vector3(0.06f, 0.45f, 0.06f), matBatang, tanaman.transform);

        GameObject daun1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        daun1.name = "Tajuk_1";
        daun1.transform.SetParent(tanaman.transform);
        daun1.transform.position = pos + new Vector3(0, 0.92f, 0);
        daun1.transform.localScale = new Vector3(0.58f, 0.42f, 0.58f);
        daun1.GetComponent<Renderer>().material = matDaun;

        GameObject daun2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        daun2.name = "Tajuk_2";
        daun2.transform.SetParent(tanaman.transform);
        daun2.transform.position = pos + new Vector3(0.14f, 1.12f, -0.06f);
        daun2.transform.localScale = new Vector3(0.42f, 0.32f, 0.42f);
        daun2.GetComponent<Renderer>().material = matDaun;
    }

    void CreateMinimalistBin(string nama, Vector3 pos, Material matKayu, Material matRing)
    {
        GameObject bin = new GameObject(nama);
        GameObject badan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        badan.name = "Badan_Tong";
        badan.transform.SetParent(bin.transform);
        badan.transform.position = pos + new Vector3(0, 0.24f, 0);
        badan.transform.localScale = new Vector3(0.30f, 0.24f, 0.30f);
        badan.GetComponent<Renderer>().material = matKayu;

        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Ring_Atas";
        ring.transform.SetParent(bin.transform);
        ring.transform.position = pos + new Vector3(0, 0.485f, 0);
        ring.transform.localScale = new Vector3(0.31f, 0.015f, 0.31f);
        ring.GetComponent<Renderer>().material = matRing;
    }

    void CreateChair(string nama, Vector3 pos, float rotY, Material matKain, Material matRangka)
    {
        GameObject kursi = new GameObject(nama);
        kursi.transform.position = pos;

        float tinggiDuduk = 0.46f;
        float lebar = 0.48f;

        CreateBox("Dudukan_Kain", pos + new Vector3(0, tinggiDuduk + 0.02f, 0), new Vector3(lebar, 0.06f, lebar), matKain, kursi.transform, true, 3.5f);
        CreateBox("Sandaran_Kain", pos + new Vector3(0, tinggiDuduk + 0.30f, -lebar / 2f + 0.03f), new Vector3(lebar, 0.36f, 0.06f), matKain, kursi.transform, true, 3.5f);
        CreateBox("Tiang_Kiri", pos + new Vector3(-lebar / 2f + 0.05f, tinggiDuduk + 0.14f, -lebar / 2f + 0.03f), new Vector3(0.035f, 0.28f, 0.035f), matRangka, kursi.transform);
        CreateBox("Tiang_Kanan", pos + new Vector3(lebar / 2f - 0.05f, tinggiDuduk + 0.14f, -lebar / 2f + 0.03f), new Vector3(0.035f, 0.28f, 0.035f), matRangka, kursi.transform);

        float off = (lebar / 2f) - 0.04f;
        CreateBox("Kaki_1", pos + new Vector3(-off, tinggiDuduk / 2f, -off), new Vector3(0.04f, tinggiDuduk, 0.04f), matRangka, kursi.transform);
        CreateBox("Kaki_2", pos + new Vector3(off, tinggiDuduk / 2f, -off), new Vector3(0.04f, tinggiDuduk, 0.04f), matRangka, kursi.transform);
        CreateBox("Kaki_3", pos + new Vector3(-off, tinggiDuduk / 2f, off), new Vector3(0.04f, tinggiDuduk, 0.04f), matRangka, kursi.transform);
        CreateBox("Kaki_4", pos + new Vector3(off, tinggiDuduk / 2f, off), new Vector3(0.04f, tinggiDuduk, 0.04f), matRangka, kursi.transform);

        kursi.transform.rotation = Quaternion.Euler(0, rotY, 0);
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

// ==========================================
// KOMPONEN KLIK MOUSE UNTUK TOMBOL PLAY/PAUSE TV
// ==========================================
public class TVPlayButtonTrigger : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject playIcon;
    public GameObject pauseIcon;
    public Renderer buttonRenderer;
    public Color idleColor;
    public Color playingColor;

    void OnMouseDown()
    {
        if (videoPlayer == null) return;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
        else
        {
            videoPlayer.Play();
        }
        RefreshVisual();
    }

    public void RefreshVisual()
    {
        bool active = (videoPlayer != null && videoPlayer.isPlaying);
        if (playIcon != null) playIcon.SetActive(!active);
        if (pauseIcon != null) pauseIcon.SetActive(active);
        if (buttonRenderer != null)
        {
            buttonRenderer.material.color = active ? playingColor : idleColor;
        }
    }
}