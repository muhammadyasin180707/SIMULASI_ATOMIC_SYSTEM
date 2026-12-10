
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TMPro;
using UnityEngine.EventSystems;

public class AtomObjectSelector : MonoBehaviour
{
    [Header("Pengaturan Kamera")]
    [SerializeField] private Camera kameraUtama;
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraOrbitController cameraOrbitController;

    [Header("Pengaturan Seleksi")]
    [SerializeField] private LayerMask layerObjek = ~0;
    [SerializeField] private Color warnaSeleksi = Color.yellow;
    [SerializeField] private float intensitasEmissionSeleksi = 2f;
    [SerializeField] private float radiusKlik = 0.15f;

    [Header("Penanda Titik Pusat")]
    [SerializeField] private Transform pivotMarker;
    [SerializeField] private float ukuranMarker = 0.12f;

    [Header("Panel Detail Objek")]
    [SerializeField] private TMP_Text textJudulDetail;
    [SerializeField] private TMP_Text textNamaPartikel;
    [SerializeField] private TMP_Text textMuatanPartikel;
    [SerializeField] private TMP_Text textLokasiPartikel;
    [SerializeField] private TMP_Text textPenjelasanPartikel;

    private GameObject objekTerpilih;
    private Renderer rendererTerpilih;

    private MaterialPropertyBlock propertyBlockAsli;
    private MaterialPropertyBlock propertyBlockSeleksi;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorID =
        Shader.PropertyToID("_Color");

    private static readonly int EmissionColorID =
        Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        if (kameraUtama == null)
            kameraUtama = Camera.main;

        propertyBlockAsli = new MaterialPropertyBlock();
        propertyBlockSeleksi = new MaterialPropertyBlock();

        if (pivotMarker != null)
        {
            pivotMarker.gameObject.SetActive(false);
            pivotMarker.localScale = Vector3.one * ukuranMarker;
        }

        TampilkanInformasiKosong();
    }

    void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!PointerDiAtasUI())
                PilihObjekPadaPosisi(
                    Mouse.current.position.ReadValue()
                );
        }

        if (Touchscreen.current != null)
        {
            foreach (TouchControl touch in Touchscreen.current.touches)
            {
                if (!touch.press.wasPressedThisFrame)
                    continue;

                int jumlahSentuhanAktif = 0;

                foreach (TouchControl sentuhan in Touchscreen.current.touches)
                {
                    if (sentuhan.press.isPressed)
                        jumlahSentuhanAktif++;
                }

                if (jumlahSentuhanAktif > 1)
                    break;

                int touchId = touch.touchId.ReadValue();

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touchId))
                    continue;

                PilihObjekPadaPosisi(
                    touch.position.ReadValue()
                );

                break;
            }
        }
    }

    void LateUpdate()
    {
        if (objekTerpilih != null && pivotMarker != null)
        {
            pivotMarker.position =
                objekTerpilih.transform.position;
        }
    }

    bool PointerDiAtasUI()
    {
        if (EventSystem.current == null)
            return false;

        return EventSystem.current.IsPointerOverGameObject();
    }

    bool ApakahPartikelValid(string nama)
    {
        return nama.Contains("PF_Proton") ||
               nama.Contains("PF_Neutron") ||
               nama.Contains("PF_Electron");
    }

    void PilihObjekPadaPosisi(Vector2 posisiLayar)
    {
        Camera kameraRaycast = cameraSwitcher != null
            ? cameraSwitcher.GetKameraAktif()
            : kameraUtama;

        if (kameraRaycast == null)
            return;

        Ray ray = kameraRaycast.ScreenPointToRay(posisiLayar);

        RaycastHit[] semuaHit = Physics.SphereCastAll(
            ray,
            radiusKlik,
            1000f,
            layerObjek,
            QueryTriggerInteraction.Ignore
        );

        GameObject objekBaru = null;
        float jarakTerdekat = float.MaxValue;

        // Cari objek partikel yang valid dan paling dekat.
        // PF_AtomParticle sengaja dilewati.
        foreach (RaycastHit hit in semuaHit)
        {
            GameObject kandidat = hit.collider.gameObject;

            if (!ApakahPartikelValid(kandidat.name))
                continue;

            if (hit.distance < jarakTerdekat)
            {
                jarakTerdekat = hit.distance;
                objekBaru = kandidat;
            }
        }

        // Tidak ada proton, neutron, atau elektron yang terkena.
        if (objekBaru == null)
            return;

        if (objekBaru == objekTerpilih)
            return;

        BatalkanSeleksi();

        objekTerpilih = objekBaru;

        rendererTerpilih =
            objekTerpilih.GetComponent<Renderer>();

        if (rendererTerpilih == null)
        {
            rendererTerpilih =
                objekTerpilih.GetComponentInChildren<Renderer>();
        }

        if (rendererTerpilih != null)
        {
            rendererTerpilih.GetPropertyBlock(propertyBlockAsli);
            rendererTerpilih.GetPropertyBlock(propertyBlockSeleksi);

            propertyBlockSeleksi.SetColor(
                BaseColorID,
                warnaSeleksi
            );

            propertyBlockSeleksi.SetColor(
                ColorID,
                warnaSeleksi
            );

            propertyBlockSeleksi.SetColor(
                EmissionColorID,
                warnaSeleksi * intensitasEmissionSeleksi
            );

            rendererTerpilih.SetPropertyBlock(
                propertyBlockSeleksi
            );
        }

        if (cameraSwitcher != null)
            cameraSwitcher.FokusKeObjek(objekTerpilih.transform);

        if (cameraOrbitController != null)
            cameraOrbitController.FokusKeTarget(
                objekTerpilih.transform
            );

        if (pivotMarker != null)
        {
            pivotMarker.position =
                objekTerpilih.transform.position;

            pivotMarker.gameObject.SetActive(true);
        }

        PerbaruiInformasiPartikel(objekTerpilih.name);

        Debug.Log("Objek terpilih: " + objekTerpilih.name);
    }

    void PerbaruiInformasiPartikel(string namaObjek)
    {
        if (namaObjek.Contains("PF_Proton"))
        {
            AturInformasi(
                "INFORMASI PROTON",
                "Proton",
                "+1 (Positif)",
                "Inti atom (nukleus)",
                "Proton merupakan partikel subatom bermuatan positif. Jumlah proton menentukan nomor atom dan identitas suatu unsur."
            );
        }
        else if (namaObjek.Contains("PF_Neutron"))
        {
            AturInformasi(
                "INFORMASI NEUTRON",
                "Neutron",
                "0 (Netral)",
                "Inti atom (nukleus)",
                "Neutron merupakan partikel subatom yang tidak memiliki muatan listrik. Neutron berperan dalam kestabilan inti atom."
            );
        }
        else if (namaObjek.Contains("PF_Electron"))
        {
            AturInformasi(
                "INFORMASI ELEKTRON",
                "Elektron",
                "-1 (Negatif)",
                "Kulit elektron di sekitar inti atom",
                "Elektron merupakan partikel subatom bermuatan negatif. Elektron berperan dalam ikatan kimia dan sifat listrik suatu atom."
            );
        }
    }

    void AturInformasi(
        string judul,
        string nama,
        string muatan,
        string lokasi,
        string penjelasan)
    {
        if (textJudulDetail != null)
            textJudulDetail.text = judul;

        if (textNamaPartikel != null)
            textNamaPartikel.text = "Nama: " + nama;

        if (textMuatanPartikel != null)
            textMuatanPartikel.text = "Muatan: " + muatan;

        if (textLokasiPartikel != null)
            textLokasiPartikel.text = "Lokasi: " + lokasi;

        if (textPenjelasanPartikel != null)
            textPenjelasanPartikel.text =
                "Penjelasan: " + penjelasan;
    }

    void TampilkanInformasiKosong()
    {
        if (textJudulDetail != null)
            textJudulDetail.text = "INFORMASI PARTIKEL";

        if (textNamaPartikel != null)
            textNamaPartikel.text = "Nama: -";

        if (textMuatanPartikel != null)
            textMuatanPartikel.text = "Muatan: -";

        if (textLokasiPartikel != null)
            textLokasiPartikel.text = "Lokasi: -";

        if (textPenjelasanPartikel != null)
            textPenjelasanPartikel.text =
                "Sentuh atau klik partikel untuk melihat informasi.";
    }

    void BatalkanSeleksi()
    {
        if (rendererTerpilih != null && propertyBlockAsli != null)
            rendererTerpilih.SetPropertyBlock(propertyBlockAsli);

        if (cameraSwitcher != null)
            cameraSwitcher.HapusFokus();

        if (cameraOrbitController != null)
            cameraOrbitController.HapusTarget();

        if (pivotMarker != null)
            pivotMarker.gameObject.SetActive(false);

        objekTerpilih = null;
        rendererTerpilih = null;
    }

    void OnDisable()
    {
        BatalkanSeleksi();
    }
}
