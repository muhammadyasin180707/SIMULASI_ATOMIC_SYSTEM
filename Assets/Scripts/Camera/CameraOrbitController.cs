
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbitController : MonoBehaviour
{
    [Header("Referensi Kamera")]
    public Camera kameraUtama;
    public Camera kameraDetail;
    public CameraSwitcher cameraSwitcher;

    [Header("Pengaturan Orbit")]
    public float sensitivitasMouse = 3f;
    public float batasSudutAtas = 80f;
    public float batasSudutBawah = -80f;

    [Header("Pengaturan Zoom")]
    public float kecepatanZoom = 5f;
    public float jarakMinimum = 0.5f;
    public float jarakMaksimum = 30f;

    [Header("Pengaturan Pan")]
    public float sensitivitasPan = 0.02f;

    private Transform target;
    private Vector3 offsetPan = Vector3.zero;

    private float jarak = 10f;
    private float sudutHorizontal;
    private float sudutVertikal;

    private Vector3 posisiAwalUtama;
    private Quaternion rotasiAwalUtama;

    private Vector3 posisiAwalDetail;
    private Quaternion rotasiAwalDetail;

    private void Start()
    {
        if (kameraUtama == null || kameraDetail == null)
        {
            Debug.LogError(
                "CameraOrbitController: Referensi kamera belum lengkap!"
            );
            return;
        }

        posisiAwalUtama = kameraUtama.transform.position;
        rotasiAwalUtama = kameraUtama.transform.rotation;

        posisiAwalDetail = kameraDetail.transform.position;
        rotasiAwalDetail = kameraDetail.transform.rotation;

        ResetKameraKeAwal();
    }

    private void LateUpdate()
    {
        if (Mouse.current == null)
            return;

        if (cameraSwitcher != null &&
            cameraSwitcher.SedangTransisi)
            return;

        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif == null)
            return;

        // ORBIT: tombol kanan mouse
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 gerakan = Mouse.current.delta.ReadValue();

            sudutHorizontal +=
                gerakan.x * sensitivitasMouse * 0.1f;

            sudutVertikal -=
                gerakan.y * sensitivitasMouse * 0.1f;

            sudutVertikal = Mathf.Clamp(
                sudutVertikal,
                batasSudutBawah,
                batasSudutAtas
            );
        }

        // PAN: tombol tengah mouse
        if (Mouse.current.middleButton.isPressed)
        {
            Vector2 gerakanPan = Mouse.current.delta.ReadValue();

            Quaternion rotasiPan = Quaternion.Euler(
                sudutVertikal,
                sudutHorizontal,
                0f
            );

            Vector3 kanan = rotasiPan * Vector3.right;
            Vector3 atas = rotasiPan * Vector3.up;

            offsetPan += (
                -kanan * gerakanPan.x
                - atas * gerakanPan.y
            ) * sensitivitasPan;
        }

        // ZOOM: scroll mouse
        float scroll = Mouse.current.scroll.ReadValue().y;

        jarak -= scroll * kecepatanZoom * 0.002f;

        jarak = Mathf.Clamp(
            jarak,
            jarakMinimum,
            jarakMaksimum
        );

        TerapkanPosisiKamera(kameraAktif);
    }

    private Camera GetKameraAktif()
    {
        if (cameraSwitcher != null)
            return cameraSwitcher.GetKameraAktif();

        return kameraUtama;
    }

    private void TerapkanPosisiKamera(Camera kameraAktif)
    {
        if (kameraAktif == null)
            return;

        Quaternion rotasi = Quaternion.Euler(
            sudutVertikal,
            sudutHorizontal,
            0f
        );

        // Jika tidak ada objek dipilih,
        // gunakan pusat atom sebagai titik orbit.
        Vector3 pusat = target != null
            ? target.position
            : Vector3.zero;

        Vector3 titikFokus = pusat + offsetPan;

        Vector3 posisi = titikFokus +
            rotasi * new Vector3(0f, 0f, -jarak);

        kameraAktif.transform.SetPositionAndRotation(
            posisi,
            rotasi
        );
    }

    public void FokusKeTarget(Transform objek)
    {
        if (objek == null || target == objek)
            return;

        target = objek;
        offsetPan = Vector3.zero;

        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif == null)
            return;

        Vector3 arah =
            kameraAktif.transform.position - target.position;

        if (arah.sqrMagnitude < 0.001f)
            arah = Vector3.back;

        AturSudutDanJarak(arah);

        TerapkanPosisiKamera(kameraAktif);
    }

    public void HapusTarget()
    {
        target = null;
        offsetPan = Vector3.zero;

        // Pusat orbit bebas kembali ke pusat atom.
        titikkanKePusatAtom();
    }

    private void titikkanKePusatAtom()
    {
        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif == null)
            return;

        Vector3 arah = kameraAktif.transform.position;

        if (arah.sqrMagnitude < 0.001f)
            arah = Vector3.back;

        AturSudutDanJarak(arah);
        TerapkanPosisiKamera(kameraAktif);
    }

    public Transform GetTarget()
    {
        return target;
    }

    public void SinkronkanDariKameraAktif()
    {
        Camera kameraAktif = GetKameraAktif();

        if (kameraAktif == null)
            return;

        Quaternion rotasi = kameraAktif.transform.rotation;

        sudutHorizontal = rotasi.eulerAngles.y;
        sudutVertikal = rotasi.eulerAngles.x;

        if (sudutVertikal > 180f)
            sudutVertikal -= 360f;

        sudutVertikal = Mathf.Clamp(
            sudutVertikal,
            batasSudutBawah,
            batasSudutAtas
        );

        Vector3 pusat = target != null
            ? target.position
            : Vector3.zero;

        Vector3 arah =
            kameraAktif.transform.position - pusat;

        if (arah.sqrMagnitude > 0.001f)
        {
            jarak = Mathf.Clamp(
                arah.magnitude,
                jarakMinimum,
                jarakMaksimum
            );
        }

        offsetPan = Vector3.zero;
    }

    public void ResetKameraKeAwal()
    {
        target = null;
        offsetPan = Vector3.zero;

        bool detailAktif =
            cameraSwitcher != null &&
            cameraSwitcher.GetKameraAktif() == kameraDetail;

        Camera kameraAktif = detailAktif
            ? kameraDetail
            : kameraUtama;

        Vector3 posisiAwal = detailAktif
            ? posisiAwalDetail
            : posisiAwalUtama;

        Quaternion rotasiAwal = detailAktif
            ? rotasiAwalDetail
            : rotasiAwalUtama;

        kameraAktif.transform.SetPositionAndRotation(
            posisiAwal,
            rotasiAwal
        );

        sudutHorizontal = rotasiAwal.eulerAngles.y;
        sudutVertikal = rotasiAwal.eulerAngles.x;

        if (sudutVertikal > 180f)
            sudutVertikal -= 360f;

        sudutVertikal = Mathf.Clamp(
            sudutVertikal,
            batasSudutBawah,
            batasSudutAtas
        );

        jarak = Mathf.Clamp(
            posisiAwal.magnitude,
            jarakMinimum,
            jarakMaksimum
        );

        titikkanKePusatAtom();
    }

    private void AturSudutDanJarak(Vector3 arah)
    {
        jarak = Mathf.Clamp(
            arah.magnitude,
            jarakMinimum,
            jarakMaksimum
        );

        Vector3 arahNormal = arah.normalized;

        sudutHorizontal =
            Mathf.Atan2(
                arahNormal.x,
                arahNormal.z
            ) * Mathf.Rad2Deg;

        sudutVertikal =
            Mathf.Asin(
                Mathf.Clamp(arahNormal.y, -1f, 1f)
            ) * Mathf.Rad2Deg;

        sudutVertikal = Mathf.Clamp(
            sudutVertikal,
            batasSudutBawah,
            batasSudutAtas
        );
    }
}
