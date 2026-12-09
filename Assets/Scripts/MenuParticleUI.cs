
using UnityEngine;
using TMPro;

public class MenuParticleUI : MonoBehaviour
{
    [Header("Pengaturan Partikel")]
    public int jumlahPartikel = 25;
    public float kecepatanMinimum = 5f;
    public float kecepatanMaksimum = 15f;
    public float ukuranMinimum = 4f;
    public float ukuranMaksimum = 9f;

    [Header("Efek Cahaya")]
    public float kecepatanDenyut = 1.5f;
    public float transparansiMinimum = 0.25f;
    public float transparansiMaksimum = 0.8f;

    private RectTransform area;
    private RectTransform[] partikel;
    private Vector2[] kecepatan;
    private TextMeshProUGUI[] teksPartikel;
    private Color[] warnaPartikel;
    private float[] faseDenyut;

    void Start()
    {
        area = GetComponent<RectTransform>();

        partikel = new RectTransform[jumlahPartikel];
        kecepatan = new Vector2[jumlahPartikel];
        teksPartikel = new TextMeshProUGUI[jumlahPartikel];
        warnaPartikel = new Color[jumlahPartikel];
        faseDenyut = new float[jumlahPartikel];

        for (int i = 0; i < jumlahPartikel; i++)
        {
            GameObject objek = new GameObject(
                "Particle_" + (i + 1),
                typeof(RectTransform),
                typeof(TextMeshProUGUI)
            );

            objek.transform.SetParent(transform, false);

            TextMeshProUGUI teks = objek.GetComponent<TextMeshProUGUI>();
            teks.text = "●";
            teks.fontSize = Random.Range(ukuranMinimum, ukuranMaksimum);
            teks.alignment = TextAlignmentOptions.Center;
            teks.raycastTarget = false;

            Color warna = new Color(0.1f, 0.7f, 1f, 1f);
            teks.color = warna;

            RectTransform rect = objek.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(25f, 25f);
            rect.anchoredPosition = PosisiAcak();

            partikel[i] = rect;
            teksPartikel[i] = teks;
            warnaPartikel[i] = warna;
            faseDenyut[i] = Random.Range(0f, 6.28f);

            Vector2 arah = Random.insideUnitCircle.normalized;
            kecepatan[i] = arah * Random.Range(
                kecepatanMinimum,
                kecepatanMaksimum
            );
        }
    }

    void Update()
    {
        if (area == null) return;

        Vector2 ukuranArea = area.rect.size;

        for (int i = 0; i < partikel.Length; i++)
        {
            partikel[i].anchoredPosition += kecepatan[i] * Time.deltaTime;

            Vector2 posisi = partikel[i].anchoredPosition;

            if (posisi.x > ukuranArea.x / 2f)
                posisi.x = -ukuranArea.x / 2f;

            if (posisi.x < -ukuranArea.x / 2f)
                posisi.x = ukuranArea.x / 2f;

            if (posisi.y > ukuranArea.y / 2f)
                posisi.y = -ukuranArea.y / 2f;

            if (posisi.y < -ukuranArea.y / 2f)
                posisi.y = ukuranArea.y / 2f;

            partikel[i].anchoredPosition = posisi;

            float nilai = (Mathf.Sin(
                Time.time * kecepatanDenyut + faseDenyut[i]
            ) + 1f) / 2f;

            float alpha = Mathf.Lerp(
                transparansiMinimum,
                transparansiMaksimum,
                nilai
            );

            Color warna = warnaPartikel[i];
            warna.a = alpha;
            teksPartikel[i].color = warna;
        }
    }

    Vector2 PosisiAcak()
    {
        return new Vector2(
            Random.Range(-area.rect.width / 2f, area.rect.width / 2f),
            Random.Range(-area.rect.height / 2f, area.rect.height / 2f)
        );
    }
}
