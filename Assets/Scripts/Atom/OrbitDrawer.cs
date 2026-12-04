
using UnityEngine;

public class OrbitDrawer : MonoBehaviour
{
    [Header("Pusat Orbit")]
    public Transform pusatOrbit;

    [Header("Pengaturan Orbit")]
    [Min(0.1f)]
    public float radiusOrbit = 2.5f;

    [Range(12, 256)]
    public int jumlahSegmen = 100;

    [Header("Tampilan Orbit")]
    public Color warnaOrbit = Color.cyan;

    // Menggambar orbit pada Game View
    void Update()
    {
        if (pusatOrbit == null)
            return;

        float sudutLangkah = 360f / jumlahSegmen;

        for (int i = 0; i < jumlahSegmen; i++)
        {
            float sudutAwal = i * sudutLangkah;
            float sudutAkhir = (i + 1) * sudutLangkah;

            Vector3 titikAwal = HitungTitik(sudutAwal);
            Vector3 titikAkhir = HitungTitik(sudutAkhir);

            Debug.DrawLine(
                titikAwal,
                titikAkhir,
                warnaOrbit
            );
        }
    }

    // Menghitung titik pada lingkaran
    Vector3 HitungTitik(float sudut)
    {
        float radian = sudut * Mathf.Deg2Rad;

        float x = Mathf.Cos(radian) * radiusOrbit;
        float y = Mathf.Sin(radian) * radiusOrbit;

        return pusatOrbit.position
             + new Vector3(x, y, 0f);
    }

    // Menggambar orbit pada Scene View
    void OnDrawGizmos()
    {
        if (pusatOrbit == null)
            return;

        Gizmos.color = warnaOrbit;

        float sudutLangkah = 360f / jumlahSegmen;

        for (int i = 0; i < jumlahSegmen; i++)
        {
            float sudutAwal = i * sudutLangkah;
            float sudutAkhir = (i + 1) * sudutLangkah;

            Vector3 titikAwal = HitungTitik(sudutAwal);
            Vector3 titikAkhir = HitungTitik(sudutAkhir);

            Gizmos.DrawLine(
                titikAwal,
                titikAkhir
            );
        }
    }
}
