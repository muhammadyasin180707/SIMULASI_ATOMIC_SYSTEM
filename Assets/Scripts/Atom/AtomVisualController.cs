
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtomVisualController : MonoBehaviour
{
    [Header("Particle Prefabs")]
    [SerializeField] private GameObject protonPrefab;
    [SerializeField] private GameObject neutronPrefab;

    [Header("Particle Containers")]
    [SerializeField] private Transform protonContainer;
    [SerializeField] private Transform neutronContainer;

    [Header("Visual Settings")]
    [SerializeField] private float particleSpacing = 0.29f;
    [SerializeField] private float particleScale = 0.45f;

    [Header("Animation Settings")]
    [SerializeField] private float durasiKemunculan = 0.25f;

    private Coroutine animasiAktif;

    public void TampilkanIntiAtom(AtomElementData element)
    {
        if (element == null)
            return;

        if (protonPrefab == null || neutronPrefab == null)
        {
            Debug.LogError("Prefab Proton atau Neutron belum dihubungkan.");
            return;
        }

        if (protonContainer == null || neutronContainer == null)
        {
            Debug.LogError("Container Proton atau Neutron belum dihubungkan.");
            return;
        }

        if (animasiAktif != null)
        {
            StopCoroutine(animasiAktif);
            animasiAktif = null;
        }

        BersihkanContainer(protonContainer);
        BersihkanContainer(neutronContainer);

        int jumlahProton = element.Proton;
        int jumlahNeutron = element.Neutron;
        int jumlahPartikel = jumlahProton + jumlahNeutron;

        if (jumlahPartikel <= 0)
            return;

        List<Vector3> posisiPartikel =
            BuatSusunanInti(jumlahPartikel);

        List<Transform> partikelBaru = new List<Transform>();

        for (int i = 0; i < posisiPartikel.Count; i++)
        {
            int protonSebelumnya = Mathf.FloorToInt(
                i * jumlahProton / (float)jumlahPartikel
            );

            int protonBerikutnya = Mathf.FloorToInt(
                (i + 1) * jumlahProton / (float)jumlahPartikel
            );

            bool buatProton =
                protonBerikutnya > protonSebelumnya;

            GameObject prefab = buatProton
                ? protonPrefab
                : neutronPrefab;

            Transform container = buatProton
                ? protonContainer
                : neutronContainer;

            GameObject partikel = Instantiate(prefab, container);

            partikel.transform.localPosition = posisiPartikel[i];
            partikel.transform.localRotation = Quaternion.identity;

            partikel.transform.localScale = Vector3.zero;

            partikelBaru.Add(partikel.transform);
        }

        animasiAktif = StartCoroutine(
            AnimasiKemunculan(partikelBaru)
        );

        Debug.Log(
            "Inti atom diperbarui: " +
            element.elementName +
            " | Proton: " + jumlahProton +
            " | Neutron: " + jumlahNeutron
        );
    }

    private IEnumerator AnimasiKemunculan(
        List<Transform> partikel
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
                particleScale,
                progress
            );

            foreach (Transform objek in partikel)
            {
                if (objek != null)
                    objek.localScale = Vector3.one * ukuran;
            }

            yield return null;
        }

        foreach (Transform objek in partikel)
        {
            if (objek != null)
                objek.localScale = Vector3.one * particleScale;
        }

        animasiAktif = null;
    }

    private List<Vector3> BuatSusunanInti(int jumlahPartikel)
    {
        List<Vector3> posisi = new List<Vector3>();

        if (jumlahPartikel <= 0)
            return posisi;

        posisi.Add(Vector3.zero);

        int sisaPartikel = jumlahPartikel - 1;
        int lapisan = 1;

        float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));

        while (sisaPartikel > 0)
        {
            int kapasitasLapisan =
                10 * lapisan * lapisan + 2;

            int jumlahPadaLapisan =
                Mathf.Min(sisaPartikel, kapasitasLapisan);

            float radius =
                particleSpacing * 1.15f * lapisan;

            for (int i = 0; i < jumlahPadaLapisan; i++)
            {
                float t = (i + 0.5f) / jumlahPadaLapisan;

                float y = 1f - (2f * t);

                float radiusLingkaran =
                    Mathf.Sqrt(1f - y * y);

                float sudut = goldenAngle * i;

                float x = Mathf.Cos(sudut) * radiusLingkaran;
                float z = Mathf.Sin(sudut) * radiusLingkaran;

                Vector3 titik = new Vector3(
                    x * radius,
                    y * radius,
                    z * radius
                );

                posisi.Add(titik);
            }

            sisaPartikel -= jumlahPadaLapisan;
            lapisan++;
        }

        return posisi;
    }

    private void BersihkanContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }
}
