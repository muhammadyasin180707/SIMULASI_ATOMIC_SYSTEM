
using System.Collections;
using System.Collections.Generic;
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

    [Header("Electron Animation")]
    [SerializeField] private float durasiKemunculan = 0.25f;

    [Header("Shell Radii")]
    [SerializeField]
    private float[] shellRadii =
    {
        2.2f, 3.4f, 4.6f, 5.8f,
        7.0f, 8.2f, 9.4f
    };

    [Header("Electron Trail")]
    [SerializeField] private bool aktifkanTrail = true;
    [SerializeField] private float trailTime = 1.2f;
    [SerializeField] private float trailWidth = 0.12f;

    [SerializeField]
    private Color warnaTrail =
        new Color(0.1f, 0.75f, 1f, 1f);

    private readonly int[] kapasitasKulit =
    {
        2, 8, 18, 32, 32, 18, 8
    };

    private Material materialTrail;
    private Coroutine animasiAktif;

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

        if (animasiAktif != null)
        {
            StopCoroutine(animasiAktif);
            animasiAktif = null;
        }

        BersihkanElektron();

        if (jumlahElektron <= 0)
            return;

        List<Transform> elektronBaru =
            new List<Transform>();

        int sisaElektron = jumlahElektron;

        for (int kulit = 0;
             kulit < kapasitasKulit.Length && sisaElektron > 0;
             kulit++)
        {
            int jumlahPadaKulit = Mathf.Min(
                sisaElektron,
                kapasitasKulit[kulit]
            );

            BuatElektronPadaKulit(
                kulit,
                jumlahPadaKulit,
                elektronBaru
            );

            sisaElektron -= jumlahPadaKulit;
        }

        if (sisaElektron > 0)
        {
            Debug.LogWarning(
                "Jumlah elektron melebihi kapasitas kulit yang tersedia."
            );
        }

        animasiAktif = StartCoroutine(
            AnimasiKemunculan(elektronBaru)
        );

        Debug.Log(
            "Elektron berhasil ditampilkan: " + jumlahElektron
        );
    }

    private void BuatElektronPadaKulit(
        int nomorKulit,
        int jumlahElektron,
        List<Transform> daftarElektron
    )
    {
        if (nomorKulit >= shellRadii.Length)
            return;

        float radius = shellRadii[nomorKulit];

        Quaternion rotasiKulit = Quaternion.Euler(
            nomorKulit * 25f,
            nomorKulit * 35f,
            nomorKulit * 40f
        );

        GameObject shellObject = new GameObject(
            "ElectronShell_" + (nomorKulit + 1)
        );

        Transform shellTransform = shellObject.transform;

        shellTransform.SetParent(electronContainer, false);
        shellTransform.localPosition = Vector3.zero;
        shellTransform.localRotation = rotasiKulit;
        shellTransform.localScale = Vector3.one;

        ElectronOrbitAnimator animator =
            shellObject.AddComponent<ElectronOrbitAnimator>();

        animator.SetRotationSpeed(rotationSpeed);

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
            elektron.transform.localScale = Vector3.zero;

            if (aktifkanTrail)
            {
                PasangTrailElektron(elektron);
            }

            daftarElektron.Add(elektron.transform);
        }
    }

    private IEnumerator AnimasiKemunculan(
        List<Transform> daftarElektron
    )
    {
        float waktu = 0f;

        while (waktu < durasiKemunculan)
        {
            waktu += Time.unscaledDeltaTime;

            float progress = durasiKemunculan <= 0f
                ? 1f
                : Mathf.Clamp01(waktu / durasiKemunculan);

            float ukuran = Mathf.SmoothStep(
                0f,
                electronScale,
                progress
            );

            foreach (Transform elektron in daftarElektron)
            {
                if (elektron != null)
                    elektron.localScale = Vector3.one * ukuran;
            }

            yield return null;
        }

        foreach (Transform elektron in daftarElektron)
        {
            if (elektron != null)
                elektron.localScale = Vector3.one * electronScale;
        }

        animasiAktif = null;
    }

    private void PasangTrailElektron(GameObject elektron)
    {
        TrailRenderer trail =
            elektron.GetComponent<TrailRenderer>();

        if (trail == null)
            trail = elektron.AddComponent<TrailRenderer>();

        trail.time = trailTime;
        trail.startWidth = trailWidth;
        trail.endWidth = 0f;
        trail.minVertexDistance = 0.03f;
        trail.autodestruct = false;
        trail.emitting = true;
        trail.alignment = LineAlignment.View;
        trail.textureMode = LineTextureMode.Stretch;

        trail.widthCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(1f, 0f)
        );

        trail.widthMultiplier = trailWidth;

        Gradient gradasi = new Gradient();

        gradasi.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(warnaTrail, 0f),
                new GradientColorKey(warnaTrail, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        trail.colorGradient = gradasi;

        if (materialTrail == null)
        {
            Shader shader = Shader.Find(
                "Universal Render Pipeline/Unlit"
            );

            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            if (shader != null)
            {
                materialTrail = new Material(shader);
                materialTrail.color = warnaTrail;
            }
        }

        if (materialTrail != null)
            trail.material = materialTrail;

        trail.Clear();
    }

    private void BersihkanElektron()
    {
        if (electronContainer == null)
            return;

        for (int i = electronContainer.childCount - 1; i >= 0; i--)
        {
            GameObject anak =
                electronContainer.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(anak);
            else
                DestroyImmediate(anak);
        }
    }
}
