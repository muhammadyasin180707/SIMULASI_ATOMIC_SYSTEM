
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Daftar Kamera")]
    public Camera kameraUtama;
    public Camera kameraDetail;

    [Header("Pengendali Orbit")]
    public CameraOrbitController cameraOrbitController;

    [Header("Background Grid")]
    public Canvas canvasBackground;

    private bool menggunakanKameraDetail = false;
    private bool sedangTransisi = false;

    public bool SedangTransisi
    {
        get { return sedangTransisi; }
    }

    private void Start()
    {
        if (kameraUtama == null || kameraDetail == null)
        {
            Debug.LogError("CameraSwitcher: Referensi kamera belum lengkap!");
            return;
        }

        if (cameraOrbitController == null)
        {
            cameraOrbitController =
                GetComponent<CameraOrbitController>();
        }

        menggunakanKameraDetail = false;

        kameraUtama.enabled = true;
        kameraDetail.enabled = false;

        PerbaruiBackground();

        Debug.Log("CameraSwitcher siap.");
    }

    public Camera GetKameraAktif()
    {
        return menggunakanKameraDetail
            ? kameraDetail
            : kameraUtama;
    }

    public void GantiKamera()
    {
        Debug.Log("TOMBOL SWITCH CAMERA BERHASIL DIPANGGIL");

        if (sedangTransisi)
            return;

        menggunakanKameraDetail = !menggunakanKameraDetail;

        PerbaruiKamera();
    }

    public void TampilkanKameraUtama()
    {
        if (sedangTransisi)
            return;

        menggunakanKameraDetail = false;
        PerbaruiKamera();
    }

    public void TampilkanKameraDetail()
    {
        if (sedangTransisi)
            return;

        menggunakanKameraDetail = true;
        PerbaruiKamera();
    }

    private void PerbaruiKamera()
    {
        if (kameraUtama == null || kameraDetail == null)
            return;

        sedangTransisi = true;

        kameraUtama.enabled = !menggunakanKameraDetail;
        kameraDetail.enabled = menggunakanKameraDetail;

        PerbaruiBackground();

        if (cameraOrbitController != null)
        {
            cameraOrbitController.ResetKameraKeAwal();
        }

        sedangTransisi = false;

        Debug.Log(
            menggunakanKameraDetail
            ? "KAMERA DETAIL AKTIF"
            : "KAMERA UTAMA AKTIF"
        );
    }

    private void PerbaruiBackground()
    {
        if (canvasBackground == null)
            return;

        canvasBackground.worldCamera = GetKameraAktif();
    }

    public void FokusKeObjek(Transform target)
    {
        if (target == null)
            return;

        if (cameraOrbitController != null)
            cameraOrbitController.FokusKeTarget(target);
    }

    public void HapusFokus()
    {
        if (cameraOrbitController != null)
            cameraOrbitController.HapusTarget();
    }
}
