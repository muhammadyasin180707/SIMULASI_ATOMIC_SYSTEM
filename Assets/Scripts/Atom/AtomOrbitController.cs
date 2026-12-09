
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class AtomOrbitController : MonoBehaviour
{
    [Header("Orbit Settings")]
    [SerializeField]
    private float[] shellRadii =
    {
        2.2f, 3.4f, 4.6f, 5.8f,
        7.0f, 8.2f, 9.4f
    };

    [SerializeField] private int jumlahSegmen = 100;
    [SerializeField] private float ketebalanOrbit = 0.025f;

    [Header("Orbit Animation")]
    [SerializeField] private float durasiKemunculan = 0.3f;

    [Header("Orbit Appearance")]
    [SerializeField] private Material orbitMaterial;

    [SerializeField]
    private Color warnaOrbit =
        new Color(0.1f, 0.8f, 1f, 1f);

    [Header("Debug Settings")]
    [SerializeField] private bool tampilkanDebugLine = true;
    [SerializeField] private bool tampilkanGizmos = true;
    [SerializeField] private int jumlahKulitDebug = 3;

    private readonly int[] kapasitasKulit =
    {
        2, 8, 18, 32, 32, 18, 8
    };

    private readonly List<LineRenderer> daftarOrbit =
        new List<LineRenderer>();

    private int jumlahKulitAktif = 0;
    private Coroutine animasiAktif;

    private void OnDisable()
    {
        if (animasiAktif != null && Application.isPlaying)
        {
            StopCoroutine(animasiAktif);
            animasiAktif = null;
        }
    }

    public void TampilkanOrbit(int jumlahElektron)
    {
        jumlahKulitAktif = 0;

        if (jumlahElektron <= 0)
        {
            HapusOrbit();
            return;
        }

        int sisaElektron = jumlahElektron;

        for (int i = 0;
             i < kapasitasKulit.Length && sisaElektron > 0;
             i++)
        {
            jumlahKulitAktif++;

            sisaElektron -= Mathf.Min(
                sisaElektron,
                kapasitasKulit[i]
            );
        }

        BuatGarisOrbit();
    }

    private void BuatGarisOrbit()
    {
        HapusOrbit();

        for (int i = 0; i < jumlahKulitAktif; i++)
        {
            GameObject orbitObject = new GameObject(
                "Orbit_" + (i + 1)
            );

            orbitObject.transform.SetParent(transform, false);

            LineRenderer line =
                orbitObject.AddComponent<LineRenderer>();

            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = jumlahSegmen;

            line.startWidth = ketebalanOrbit;
            line.endWidth = ketebalanOrbit;

            line.startColor = warnaOrbit;
            line.endColor = warnaOrbit;

            line.numCapVertices = 4;
            line.numCornerVertices = 4;

            if (orbitMaterial != null)
                line.sharedMaterial = orbitMaterial;

            Quaternion rotasiKulit = Quaternion.Euler(
                i * 25f,
                i * 35f,
                i * 40f
            );

            float radius = shellRadii[i];

            for (int j = 0; j < jumlahSegmen; j++)
            {
                float sudut =
                    (float)j / jumlahSegmen *
                    Mathf.PI * 2f;

                Vector3 titikAwal = new Vector3(
                    Mathf.Cos(sudut) * radius,
                    0f,
                    Mathf.Sin(sudut) * radius
                );

                line.SetPosition(
                    j,
                    rotasiKulit * titikAwal
                );
            }

            daftarOrbit.Add(line);
        }

        if (Application.isPlaying)
        {
            animasiAktif = StartCoroutine(
                AnimasiKemunculanOrbit()
            );
        }
    }

    private IEnumerator AnimasiKemunculanOrbit()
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
                1f,
                progress
            );

            foreach (LineRenderer orbit in daftarOrbit)
            {
                if (orbit != null)
                {
                    orbit.transform.localScale =
                        Vector3.one * ukuran;
                }
            }

            yield return null;
        }

        foreach (LineRenderer orbit in daftarOrbit)
        {
            if (orbit != null)
                orbit.transform.localScale = Vector3.one;
        }

        animasiAktif = null;
    }

    private void HapusOrbit()
    {
        if (animasiAktif != null && Application.isPlaying)
        {
            StopCoroutine(animasiAktif);
            animasiAktif = null;
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform anak = transform.GetChild(i);

            if (anak.name.StartsWith("Orbit_"))
            {
                if (Application.isPlaying)
                    Destroy(anak.gameObject);
                else
                    DestroyImmediate(anak.gameObject);
            }
        }

        daftarOrbit.Clear();
    }

    private void Update()
    {
        if (!tampilkanDebugLine)
            return;

        int jumlah = Application.isPlaying
            ? jumlahKulitAktif
            : Mathf.Clamp(jumlahKulitDebug, 0, shellRadii.Length);

        for (int i = 0; i < jumlah; i++)
            GambarDebugOrbit(i);
    }

    private void GambarDebugOrbit(int index)
    {
        if (index >= shellRadii.Length)
            return;

        float radius = shellRadii[index];

        Quaternion rotasiKulit = Quaternion.Euler(
            index * 25f,
            index * 35f,
            index * 40f
        );

        for (int j = 0; j < jumlahSegmen; j++)
        {
            float sudutA =
                (float)j / jumlahSegmen * Mathf.PI * 2f;

            float sudutB =
                (float)(j + 1) / jumlahSegmen * Mathf.PI * 2f;

            Vector3 titikA = new Vector3(
                Mathf.Cos(sudutA) * radius,
                0f,
                Mathf.Sin(sudutA) * radius
            );

            Vector3 titikB = new Vector3(
                Mathf.Cos(sudutB) * radius,
                0f,
                Mathf.Sin(sudutB) * radius
            );

            titikA = transform.TransformPoint(
                rotasiKulit * titikA
            );

            titikB = transform.TransformPoint(
                rotasiKulit * titikB
            );

            Debug.DrawLine(titikA, titikB, warnaOrbit);
        }
    }

    private void OnDrawGizmos()
    {
        if (!tampilkanGizmos)
            return;

        int jumlah = Application.isPlaying
            ? jumlahKulitAktif
            : Mathf.Clamp(jumlahKulitDebug, 0, shellRadii.Length);

        for (int i = 0; i < jumlah; i++)
            GambarGizmoOrbit(i);
    }

    private void GambarGizmoOrbit(int index)
    {
        if (index >= shellRadii.Length)
            return;

        float radius = shellRadii[index];

        Quaternion rotasiKulit = Quaternion.Euler(
            index * 25f,
            index * 35f,
            index * 40f
        );

        Vector3 titikSebelumnya = Vector3.zero;

        for (int j = 0; j <= jumlahSegmen; j++)
        {
            float sudut =
                (float)j / jumlahSegmen * Mathf.PI * 2f;

            Vector3 titik = new Vector3(
                Mathf.Cos(sudut) * radius,
                0f,
                Mathf.Sin(sudut) * radius
            );

            titik = transform.TransformPoint(
                rotasiKulit * titik
            );

            if (j > 0)
            {
                Gizmos.color = warnaOrbit;
                Gizmos.DrawLine(titikSebelumnya, titik);
            }

            titikSebelumnya = titik;
        }
    }
}
