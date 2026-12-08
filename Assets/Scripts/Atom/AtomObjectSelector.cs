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
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            PilihObjek();
        }
    }

    void PilihObjek()
    {
        Camera kameraRaycast = cameraSwitcher != null
            ? cameraSwitcher.GetKameraAktif()
            : kameraUtama;

        if (kameraRaycast == null)
            return;

        Vector2 posisiMouse = Mouse.current.position.ReadValue();

        Ray ray = kameraRaycast.ScreenPointToRay(posisiMouse);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerObjek))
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

                propertyBlockSeleksi.SetColor(
                    BaseColorID, warnaSeleksi
                );

                propertyBlockSeleksi.SetColor(
                    ColorID, warnaSeleksi
                );

                propertyBlockSeleksi.SetColor(
                    EmissionColorID,
                    warnaSeleksi * intensitasEmissionSeleksi
                );

                rendererTerpilih.SetPropertyBlock(propertyBlockSeleksi);
            }

            if (cameraSwitcher != null)
            {
                cameraSwitcher.FokusKeObjek(objekTerpilih.transform);
            }

            if (cameraOrbitController != null)
            {
                cameraOrbitController.FokusKeTarget(objekTerpilih.transform);
            }

            Debug.Log("Objek terpilih: " + objekTerpilih.name);
        }
        else
        {
            BatalkanSeleksi();
        }
    }

    void BatalkanSeleksi()
    {
        if (rendererTerpilih != null && propertyBlockAsli != null)
        {
            rendererTerpilih.SetPropertyBlock(propertyBlockAsli);
        }

        if (cameraSwitcher != null)
        {
            cameraSwitcher.HapusFokus();
        }

        if (cameraOrbitController != null)
        {
            cameraOrbitController.HapusTarget();
        }

        objekTerpilih = null;
        rendererTerpilih = null;
    }

    void OnDisable()
    {
        BatalkanSeleksi();
    }
}