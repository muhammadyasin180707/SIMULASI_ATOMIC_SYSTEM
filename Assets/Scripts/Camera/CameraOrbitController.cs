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
    public float kecepatanZoom = 5f;
    public float jarakMinimum = 2f;
    public float jarakMaksimum = 30f;
    public float batasSudutAtas = 80f;
    public float batasSudutBawah = -80f;

    [Header("Pengaturan Pan")]
    public float sensitivitasPan = 0.02f;

    private Transform target;
    private Vector3 offsetPan = Vector3.zero;

    private float jarak = 10f;
    private float sudutHorizontal;
    private float sudutVertikal = 20f;

    private void Start()
    {
        if (kameraUtama != null)
        {
            sudutHorizontal = kameraUtama.transform.eulerAngles.y;
            sudutVertikal = kameraUtama.transform.eulerAngles.x;
        }
    }

    private void LateUpdate()
    {
        if (Mouse.current == null || target == null)
            return;

        Camera kameraAktif = kameraUtama;

        if (cameraSwitcher != null)
            kameraAktif = cameraSwitcher.GetKameraAktif();

        if (kameraAktif == null)
            return;

        // ORBIT: tombol kanan mouse
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 gerakan = Mouse.current.delta.ReadValue();

            sudutHorizontal += gerakan.x * sensitivitasMouse * 0.1f;
            sudutVertikal -= gerakan.y * sensitivitasMouse * 0.1f;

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

        jarak -= scroll * kecepatanZoom * 0.01f;
        jarak = Mathf.Clamp(
            jarak,
            jarakMinimum,
            jarakMaksimum
        );

        // Hitung posisi dan rotasi kamera
        Quaternion rotasi = Quaternion.Euler(
            sudutVertikal,
            sudutHorizontal,
            0f
        );

        Vector3 titikFokus = target.position + offsetPan;

        Vector3 posisi = titikFokus +
            rotasi * new Vector3(0f, 0f, -jarak);

        kameraAktif.transform.position = posisi;
        kameraAktif.transform.rotation = rotasi;
    }

    public void FokusKeTarget(Transform objek)
    {
        target = objek;
        offsetPan = Vector3.zero;

        if (objek != null)
        {
            Camera kameraAktif = kameraUtama;

            if (cameraSwitcher != null)
                kameraAktif = cameraSwitcher.GetKameraAktif();

            if (kameraAktif != null)
            {
                Vector3 arah =
                    kameraAktif.transform.position - objek.position;

                jarak = Mathf.Clamp(
                    arah.magnitude,
                    jarakMinimum,
                    jarakMaksimum
                );

                sudutHorizontal = kameraAktif.transform.eulerAngles.y;
                sudutVertikal = kameraAktif.transform.eulerAngles.x;
            }
        }
    }

    public void HapusTarget()
    {
        target = null;
        offsetPan = Vector3.zero;
    }
}