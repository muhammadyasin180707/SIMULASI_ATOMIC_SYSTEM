
using UnityEngine;
using UnityEngine.InputSystem;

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
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            PilihObjek();
    }

    void LateUpdate()
    {
        if (objekTerpilih != null && pivotMarker != null)
        {
            pivotMarker.position = objekTerpilih.transform.position;
        }
    }

    void PilihObjek()
    {
        // Abaikan klik yang dilakukan pada UI.
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            if (UnityEngine.EventSystems.EventSystem.current
                .IsPointerOverGameObject())
            {
                return;
            }
        }

        Camera kameraRaycast = cameraSwitcher != null
            ? cameraSwitcher.GetKameraAktif()
            : kameraUtama;

        if (kameraRaycast == null)
            return;

        Vector2 posisiMouse = Mouse.current.position.ReadValue();
        Ray ray = kameraRaycast.ScreenPointToRay(posisiMouse);

        if (Physics.SphereCast(
            ray,
            radiusKlik,
            out RaycastHit hit,
            1000f,
            layerObjek,
            QueryTriggerInteraction.Ignore))
        {
            GameObject objekBaru = hit.collider.gameObject;

            if (objekBaru == objekTerpilih)
                return;

            BatalkanSeleksi();

            objekTerpilih = objekBaru;

            rendererTerpilih = objekTerpilih.GetComponent<Renderer>();

            if (rendererTerpilih == null)
            {
                rendererTerpilih =
                    objekTerpilih.GetComponentInChildren<Renderer>();
            }

            if (rendererTerpilih != null)
            {
                rendererTerpilih.GetPropertyBlock(propertyBlockAsli);
                rendererTerpilih.GetPropertyBlock(propertyBlockSeleksi);

                propertyBlockSeleksi.SetColor(BaseColorID, warnaSeleksi);
                propertyBlockSeleksi.SetColor(ColorID, warnaSeleksi);

                propertyBlockSeleksi.SetColor(
                    EmissionColorID,
                    warnaSeleksi * intensitasEmissionSeleksi
                );

                rendererTerpilih.SetPropertyBlock(propertyBlockSeleksi);
            }

            if (cameraSwitcher != null)
                cameraSwitcher.FokusKeObjek(objekTerpilih.transform);

            if (cameraOrbitController != null)
                cameraOrbitController.FokusKeTarget(objekTerpilih.transform);

            if (pivotMarker != null)
            {
                pivotMarker.position = objekTerpilih.transform.position;
                pivotMarker.gameObject.SetActive(true);
            }

            Debug.Log("Objek terpilih: " + objekTerpilih.name);
        }
        else
        {
            // Klik kosong hanya menghilangkan seleksi.
            // Kamera tidak dikembalikan ke posisi awal.
            BatalkanSeleksiTanpaResetKamera();
        }
    }

    // MEMBATALKAN SELEKSI DAN FOKUS KAMERA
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

    // MEMBATALKAN SELEKSI TANPA MENGUBAH KAMERA
    void BatalkanSeleksiTanpaResetKamera()
    {
        if (rendererTerpilih != null && propertyBlockAsli != null)
            rendererTerpilih.SetPropertyBlock(propertyBlockAsli);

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
