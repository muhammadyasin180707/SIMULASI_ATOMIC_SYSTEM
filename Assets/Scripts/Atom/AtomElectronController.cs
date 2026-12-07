
using UnityEngine;

public class AtomElectronController : MonoBehaviour
{
    [Header("Electron Prefab")]
    [SerializeField] private GameObject electronPrefab;

    [Header("Electron Container")]
    [SerializeField] private Transform electronContainer;

    [Header("Electron Settings")]
    [SerializeField] private float electronScale = 0.18f;

    [SerializeField] private float rotationSpeed = 45f;

    [Header("Shell Radii")]
    [SerializeField]
    private float[] shellRadii =
    {
        2.2f,
        3.4f,
        4.6f,
        5.8f,
        7.0f,
        8.2f,
        9.4f
    };

    private readonly int[] kapasitasKulit =
    {
        2, 8, 18, 32, 32, 18, 8
    };

    public void TampilkanElektron(int jumlahElektron)
    {
        if (electronPrefab == null)
        {
            Debug.LogError("Prefab Elektron belum dihubungkan.");
            return;
        }

        if (electronContainer == null)
        {
            Debug.LogError("Electron Container belum dihubungkan.");
            return;
        }

        BersihkanElektron();

        if (jumlahElektron <= 0)
            return;

        int sisaElektron = jumlahElektron;

        for (int kulit = 0;
             kulit < kapasitasKulit.Length && sisaElektron > 0;
             kulit++)
        {
            int jumlahPadaKulit = Mathf.Min(
                sisaElektron,
                kapasitasKulit[kulit]
            );

            BuatElektronPadaKulit(kulit, jumlahPadaKulit);

            sisaElektron -= jumlahPadaKulit;
        }

        if (sisaElektron > 0)
        {
            Debug.LogWarning(
                "Jumlah elektron melebihi kapasitas kulit yang tersedia."
            );
        }

        Debug.Log(
            "Elektron berhasil ditampilkan: " + jumlahElektron
        );
    }

    private void BuatElektronPadaKulit(
        int nomorKulit,
        int jumlahElektron
    )
    {
        if (nomorKulit >= shellRadii.Length)
            return;

        float radius = shellRadii[nomorKulit];

        // Kemiringan dibuat sama dengan AtomOrbitController.
        Quaternion rotasiKulit = Quaternion.Euler(
            nomorKulit * 25f,
            nomorKulit * 35f,
            nomorKulit * 40f
        );

        // Membuat pusat rotasi khusus untuk setiap kulit.
        GameObject shellObject = new GameObject(
            "ElectronShell_" + (nomorKulit + 1)
        );

        Transform shellTransform = shellObject.transform;

        shellTransform.SetParent(electronContainer, false);
        shellTransform.localPosition = Vector3.zero;
        shellTransform.localRotation = rotasiKulit;
        shellTransform.localScale = Vector3.one;

        // Setiap kulit memiliki animator sendiri.
        ElectronOrbitAnimator animator =
            shellObject.AddComponent<ElectronOrbitAnimator>();

        animator.SetRotationSpeed(rotationSpeed);

        // Menempatkan elektron pada lingkaran lokal XZ.
        for (int i = 0; i < jumlahElektron; i++)
        {
            float sudut = (360f / jumlahElektron) * i;

            Vector3 posisiElektron = new Vector3(
                Mathf.Cos(sudut * Mathf.Deg2Rad) * radius,
                0f,
                Mathf.Sin(sudut * Mathf.Deg2Rad) * radius
            );

            GameObject elektron = Instantiate(
                electronPrefab,
                shellTransform
            );

            elektron.transform.localPosition = posisiElektron;
            elektron.transform.localRotation = Quaternion.identity;
            elektron.transform.localScale =
                Vector3.one * electronScale;
        }
    }

    private void BersihkanElektron()
    {
        if (electronContainer == null)
            return;

        for (int i = electronContainer.childCount - 1; i >= 0; i--)
        {
            GameObject anak = electronContainer.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(anak);
            else
                DestroyImmediate(anak);
        }
    }
}
