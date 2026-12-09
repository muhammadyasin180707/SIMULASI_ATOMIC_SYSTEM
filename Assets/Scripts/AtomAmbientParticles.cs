
using UnityEngine;
using System.Collections.Generic;

public class AtomAmbientParticles : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private GameObject prefabPartikel;

    [Header("Jumlah Partikel")]
    [SerializeField, Range(100, 1500)]
    private int jumlahPartikel = 600;

    [Header("Area 3D")]
    [SerializeField] private float jarakDariKamera = 18f;
    [SerializeField] private float lebarArea = 35f;
    [SerializeField] private float tinggiArea = 22f;
    [SerializeField] private float kedalamanArea = 20f;

    [Header("Ukuran Bola")]
    [SerializeField] private float ukuranMinimum = 0.035f;
    [SerializeField] private float ukuranMaksimum = 0.12f;

    [Header("Warna Partikel")]
    [SerializeField]
    private Color warnaPartikel =
        new Color(0.1f, 0.8f, 1f, 0.75f);

    [Header("Efek Kedalaman")]
    [SerializeField] private float ukuranPartikelDekat = 1.5f;
    [SerializeField] private float ukuranPartikelJauh = 0.55f;
    [SerializeField] private float transparansiDekat = 0.9f;
    [SerializeField] private float transparansiJauh = 0.2f;

    [Header("Gerakan")]
    [SerializeField] private float kecepatanGerak = 0.25f;
    [SerializeField] private float amplitudoGerak = 0.8f;

    [Header("Efek Pulse")]
    [SerializeField, Range(0f, 0.5f)]
    private float kekuatanPulse = 0.12f;

    [SerializeField, Range(0.1f, 3f)]
    private float kecepatanPulse = 0.8f;

    [Header("Efek Fade")]
    [SerializeField, Range(0f, 1f)]
    private float kekuatanFade = 0.35f;

    [SerializeField, Range(0.1f, 3f)]
    private float kecepatanFade = 0.5f;

    private class DataPartikel
    {
        public Transform objek;
        public Vector3 posisiAwal;
        public float fase;
        public float kecepatan;
        public float ukuran;
        public float variasi;
        public MaterialPropertyBlock block;
        public Renderer renderer;
    }

    private readonly List<DataPartikel> daftarPartikel =
        new List<DataPartikel>();

    private void Start()
    {
        if (cameraSwitcher == null)
            cameraSwitcher = FindFirstObjectByType<CameraSwitcher>();

        if (prefabPartikel == null || cameraSwitcher == null)
        {
            Debug.LogError(
                "Referensi prefab atau CameraSwitcher belum lengkap."
            );
            return;
        }

        BuatSemuaPartikel();
    }

    private void BuatSemuaPartikel()
    {
        for (int i = 0; i < jumlahPartikel; i++)
        {
            DataPartikel data = new DataPartikel();

            data.posisiAwal = new Vector3(
                Random.Range(-lebarArea / 2f, lebarArea / 2f),
                Random.Range(-tinggiArea / 2f, tinggiArea / 2f),
                Random.Range(-kedalamanArea / 2f, kedalamanArea / 2f)
            );

            data.fase = Random.Range(0f, 100f);
            data.kecepatan = Random.Range(0.6f, 1.4f);
            data.ukuran = Random.Range(
                ukuranMinimum, ukuranMaksimum
            );
            data.variasi = Random.Range(0.85f, 1.15f);

            GameObject objek = Instantiate(
                prefabPartikel, transform
            );

            data.objek = objek.transform;
            data.renderer =
                objek.GetComponentInChildren<Renderer>();

            data.block = new MaterialPropertyBlock();

            daftarPartikel.Add(data);
        }
    }

    private void LateUpdate()
    {
        if (daftarPartikel.Count == 0 || cameraSwitcher == null)
            return;

        Camera kamera = cameraSwitcher.GetKameraAktif();

        if (kamera == null)
            return;

        Vector3 pusat = kamera.transform.position +
            kamera.transform.forward * jarakDariKamera;

        Vector3 kanan = kamera.transform.right;
        Vector3 atas = kamera.transform.up;
        Vector3 depan = kamera.transform.forward;

        float waktu = Time.unscaledTime * kecepatanGerak;

        foreach (DataPartikel data in daftarPartikel)
        {
            if (data.objek == null)
                continue;

            float fase = waktu * data.kecepatan + data.fase;

            float gerakX =
                Mathf.Sin(fase) * amplitudoGerak;

            float gerakY =
                Mathf.Sin(fase * 0.7f + 1.5f) *
                amplitudoGerak;

            float gerakZ =
                Mathf.Cos(fase * 0.5f + 2f) *
                amplitudoGerak;

            Vector3 posisi =
                pusat +
                kanan * data.posisiAwal.x +
                atas * data.posisiAwal.y +
                depan * data.posisiAwal.z +
                kanan * gerakX +
                atas * gerakY +
                depan * gerakZ;

            data.objek.position = posisi;

            float kedalaman = Vector3.Dot(
                posisi - kamera.transform.position,
                kamera.transform.forward
            );

            float nilaiKedalaman = Mathf.InverseLerp(
                jarakDariKamera - kedalamanArea / 2f,
                jarakDariKamera + kedalamanArea / 2f,
                kedalaman
            );

            float faktorUkuran = Mathf.Lerp(
                ukuranPartikelDekat,
                ukuranPartikelJauh,
                nilaiKedalaman
            );

            float denyut = 1f +
                Mathf.Sin(
                    Time.unscaledTime * kecepatanPulse +
                    data.fase
                ) * kekuatanPulse;

            data.objek.localScale =
                Vector3.one * data.ukuran *
                faktorUkuran * data.variasi * denyut;

            if (data.renderer != null)
            {
                float alphaKedalaman = Mathf.Lerp(
                    transparansiDekat,
                    transparansiJauh,
                    nilaiKedalaman
                );

                float gelombangFade =
                    (Mathf.Sin(
                        Time.unscaledTime * kecepatanFade +
                        data.fase
                    ) + 1f) * 0.5f;

                float faktorFade = Mathf.Lerp(
                    1f - kekuatanFade,
                    1f,
                    gelombangFade
                );

                Color warna = warnaPartikel;
                warna.a = alphaKedalaman * faktorFade;

                data.renderer.GetPropertyBlock(data.block);
                data.block.SetColor("_BaseColor", warna);
                data.renderer.SetPropertyBlock(data.block);
            }
        }
    }

    private void OnDestroy()
    {
        foreach (DataPartikel data in daftarPartikel)
        {
            if (data.objek != null)
                Destroy(data.objek.gameObject);
        }

        daftarPartikel.Clear();
    }
}
