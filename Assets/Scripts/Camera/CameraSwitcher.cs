using UnityEngine;
using System.Collections;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Daftar Kamera")]
    public Camera kameraUtama;
    public Camera kameraDetail;

    [Header("Pengaturan Transisi")]
    [Range(0.2f, 5f)]
    public float durasiTransisi = 1.5f;

    [Header("Pengaturan Fokus")]
    public float kecepatanFokus = 5f;
    public float kecepatanRotasi = 5f;

    private bool menggunakanKameraDetail = false;
    private bool sedangTransisi = false;

    private Vector3 posisiAwalUtama;
    private Quaternion rotasiAwalUtama;

    private Vector3 posisiAwalDetail;
    private Quaternion rotasiAwalDetail;

    private Transform targetFokus;
    private Vector3 offsetFokus;
    private Vector3 velocityFokus;

    private Coroutine transisiAktif;

    void Start()
    {
        if (kameraUtama == null || kameraDetail == null)
        {
            Debug.LogError("Kamera belum dihubungkan di CameraSwitcher!");
            enabled = false;
            return;
        }

        // Simpan posisi awal kedua kamera
        posisiAwalUtama = kameraUtama.transform.position;
        rotasiAwalUtama = kameraUtama.transform.rotation;

        posisiAwalDetail = kameraDetail.transform.position;
        rotasiAwalDetail = kameraDetail.transform.rotation;

        menggunakanKameraDetail = false;

        kameraUtama.enabled = true;
        kameraDetail.enabled = false;
    }

    void LateUpdate()
    {
        if (targetFokus == null || sedangTransisi)
            return;

        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif == null)
            return;

        // Posisi kamera mengikuti objek terpilih
        Vector3 posisiTujuan = targetFokus.position + offsetFokus;

        kameraAktif.transform.position = Vector3.SmoothDamp(
            kameraAktif.transform.position,
            posisiTujuan,
            ref velocityFokus,
            1f / Mathf.Max(kecepatanFokus, 0.01f)
        );

        // Kamera selalu melihat objek terpilih
        Vector3 arah = targetFokus.position -
                       kameraAktif.transform.position;

        if (arah.sqrMagnitude > 0.001f)
        {
            Quaternion rotasiTujuan = Quaternion.LookRotation(arah);

            kameraAktif.transform.rotation = Quaternion.Slerp(
                kameraAktif.transform.rotation,
                rotasiTujuan,
                1f - Mathf.Exp(-kecepatanRotasi * Time.deltaTime)
            );
        }
    }

    public Camera GetKameraAktif()
    {
        return menggunakanKameraDetail
            ? kameraDetail
            : kameraUtama;
    }

    public void FokusKeObjek(Transform target)
    {
        if (target == null)
            return;

        targetFokus = target;

        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif != null)
        {
            // Pertahankan jarak kamera saat objek dipilih
            offsetFokus = kameraAktif.transform.position -
                          target.position;

            velocityFokus = Vector3.zero;
        }
    }

    public void HapusFokus()
    {
        targetFokus = null;
        velocityFokus = Vector3.zero;
    }

    public void TampilkanKameraUtama()
    {
        MulaiTransisi(false);
    }

    public void TampilkanKameraDetail()
    {
        MulaiTransisi(true);
    }

    public void GantiKamera()
    {
        MulaiTransisi(!menggunakanKameraDetail);
    }

    void MulaiTransisi(bool keDetail)
    {
        if (sedangTransisi)
            return;

        if (keDetail == menggunakanKameraDetail)
            return;

        Camera kameraLama = GetKameraAktif();

        Camera kameraBaru = keDetail
            ? kameraDetail
            : kameraUtama;

        if (kameraLama == null || kameraBaru == null)
            return;

        Vector3 posisiTujuan = keDetail
            ? posisiAwalDetail
            : posisiAwalUtama;

        Quaternion rotasiTujuan = keDetail
            ? rotasiAwalDetail
            : rotasiAwalUtama;

        // Jika sedang fokus objek, pertahankan fokus
        if (targetFokus != null)
        {
            offsetFokus = posisiTujuan - targetFokus.position;
        }

        transisiAktif = StartCoroutine(
            TransisiKamera(
                kameraLama,
                kameraBaru,
                posisiTujuan,
                rotasiTujuan,
                keDetail
            )
        );
    }

    IEnumerator TransisiKamera(
        Camera kameraLama,
        Camera kameraBaru,
        Vector3 posisiTujuan,
        Quaternion rotasiTujuan,
        bool keDetail)
    {
        sedangTransisi = true;

        Vector3 posisiMulai = kameraLama.transform.position;
        Quaternion rotasiMulai = kameraLama.transform.rotation;

        // Hanya kamera lama yang merender selama perpindahan
        kameraLama.enabled = true;
        kameraBaru.enabled = false;

        float waktu = 0f;

        while (waktu < durasiTransisi)
        {
            waktu += Time.deltaTime;

            float t = Mathf.Clamp01(waktu / durasiTransisi);
            float halus = Mathf.SmoothStep(0f, 1f, t);

            kameraLama.transform.position = Vector3.Lerp(
                posisiMulai,
                posisiTujuan,
                halus
            );

            kameraLama.transform.rotation = Quaternion.Slerp(
                rotasiMulai,
                rotasiTujuan,
                halus
            );

            yield return null;
        }

        kameraLama.transform.position = posisiTujuan;
        kameraLama.transform.rotation = rotasiTujuan;

        // Selesaikan perpindahan kamera
        kameraLama.enabled = false;
        kameraBaru.enabled = true;

        menggunakanKameraDetail = keDetail;
        sedangTransisi = false;
        transisiAktif = null;

        velocityFokus = Vector3.zero;
    }
}