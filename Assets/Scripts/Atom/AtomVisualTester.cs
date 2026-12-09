
using UnityEngine;
using System.Collections;

public class AtomVisualTester : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] private AtomInfoHUD atomInfoHUD;
    [SerializeField] private AtomElementDatabase database;

    [Header("Pengaturan Pengujian")]
    [SerializeField] private float jedaAntarUnsur = 0.25f;

    private bool sedangMenguji;

    [ContextMenu("Uji Visualisasi 118 Unsur")]
    public void MulaiPengujian()
    {
        if (sedangMenguji)
        {
            Debug.LogWarning("Pengujian sedang berlangsung.");
            return;
        }

        if (atomInfoHUD == null || database == null)
        {
            Debug.LogError(
                "AtomInfoHUD atau Database belum dihubungkan."
            );
            return;
        }

        if (database.Elements.Count != 118)
        {
            Debug.LogError(
                "Database harus berisi tepat 118 unsur."
            );
            return;
        }

        StartCoroutine(UjiSemuaUnsur());
    }

    private IEnumerator UjiSemuaUnsur()
    {
        sedangMenguji = true;

        int berhasil = 0;
        int gagal = 0;

        Debug.Log("===== MULAI UJI VISUALISASI 118 UNSUR =====");

        for (int nomor = 1; nomor <= 118; nomor++)
        {
            AtomElementData element =
                database.GetByAtomicNumber(nomor);

            if (element == null)
            {
                gagal++;

                Debug.LogError(
                    "GAGAL: Unsur nomor " + nomor +
                    " tidak ditemukan."
                );

                continue;
            }

            atomInfoHUD.PilihUnsur(nomor);

            // Beri waktu satu frame agar pembaruan visual diproses.
            yield return null;

            berhasil++;

            Debug.Log(
                "DIPROSES: " + nomor + " - " +
                element.elementName + " (" +
                element.symbol + ") | Proton: " +
                element.Proton + " | Neutron: " +
                element.Neutron + " | Elektron: " +
                element.Electron
            );

            if (jedaAntarUnsur > 0f)
                yield return new WaitForSecondsRealtime(
                    jedaAntarUnsur
                );
        }

        Debug.Log("===== HASIL UJI VISUALISASI =====");
        Debug.Log("Unsur diproses: " + berhasil);
        Debug.Log("Unsur gagal ditemukan: " + gagal);

        Debug.Log(
            gagal == 0
            ? "STATUS: 118 UNSUR BERHASIL DIPROSES."
            : "STATUS: ADA UNSUR YANG GAGAL DIPROSES."
        );

        sedangMenguji = false;
    }
}
