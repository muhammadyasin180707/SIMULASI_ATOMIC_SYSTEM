
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Daftar Kamera")]
    public Camera kameraUtama;
    public Camera kameraDetail;

    private bool menggunakanKameraDetail = false;

    void Start()
    {
        TampilkanKameraUtama();
    }

    public void TampilkanKameraUtama()
    {
        menggunakanKameraDetail = false;

        kameraUtama.enabled = true;
        kameraDetail.enabled = false;
    }

    public void TampilkanKameraDetail()
    {
        menggunakanKameraDetail = true;

        kameraUtama.enabled = false;
        kameraDetail.enabled = true;
    }

    public void GantiKamera()
    {
        if (menggunakanKameraDetail)
        {
            TampilkanKameraUtama();
        }
        else
        {
            TampilkanKameraDetail();
        }
    }
}
