
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimulationTimeController : MonoBehaviour
{
    [Header("Tombol Pause / Resume")]
    public TMP_Text teksTombol;

    [Header("Speed Control")]
    public Slider sliderKecepatan;
    public TMP_Text teksKecepatan;

    [Header("Referensi Informasi Atom")]
    public AtomInfoHUD atomInfoHUD;

    [Header("Referensi Kamera")]
    public CameraOrbitController cameraOrbitController;

    [Header("Pengaturan Kecepatan")]
    [Range(0.1f, 100f)]
    public float kecepatanSimulasi = 1f;

    private bool sedangPause = false;

    private const float KECEPATAN_MINIMUM = 0.1f;
    private const float KECEPATAN_MAKSIMUM = 100f;

    private void Start()
    {
        kecepatanSimulasi = Mathf.Clamp(
            kecepatanSimulasi,
            KECEPATAN_MINIMUM,
            KECEPATAN_MAKSIMUM
        );

        Time.timeScale = kecepatanSimulasi;

        if (sliderKecepatan != null)
        {
            sliderKecepatan.minValue = 0f;
            sliderKecepatan.maxValue = 1f;
            sliderKecepatan.wholeNumbers = false;

            sliderKecepatan.SetValueWithoutNotify(
                KecepatanKeNilaiSlider(kecepatanSimulasi)
            );

            sliderKecepatan.onValueChanged.AddListener(
                AturKecepatanDariSlider
            );
        }

        PerbaruiTampilan();
    }

    // PAUSE DAN RESUME
    public void TogglePauseResume()
    {
        sedangPause = !sedangPause;

        Time.timeScale = sedangPause
            ? 0f
            : kecepatanSimulasi;

        PerbaruiTampilan();
    }

    // MENGATUR KECEPATAN DARI SLIDER
    public void AturKecepatanDariSlider(float nilaiSlider)
    {
        float logKecepatan = Mathf.Lerp(
            Mathf.Log10(KECEPATAN_MINIMUM),
            Mathf.Log10(KECEPATAN_MAKSIMUM),
            nilaiSlider
        );

        kecepatanSimulasi = Mathf.Pow(10f, logKecepatan);

        if (!sedangPause)
        {
            Time.timeScale = kecepatanSimulasi;
        }

        PerbaruiTampilan();
    }

    // KONVERSI KECEPATAN KE NILAI SLIDER
    private float KecepatanKeNilaiSlider(float kecepatan)
    {
        return Mathf.InverseLerp(
            Mathf.Log10(KECEPATAN_MINIMUM),
            Mathf.Log10(KECEPATAN_MAKSIMUM),
            Mathf.Log10(
                Mathf.Clamp(
                    kecepatan,
                    KECEPATAN_MINIMUM,
                    KECEPATAN_MAKSIMUM
                )
            )
        );
    }

    // MEMPERBARUI TAMPILAN UI
    private void PerbaruiTampilan()
    {
        if (teksTombol != null)
        {
            teksTombol.text = sedangPause
                ? "RESUME"
                : "PAUSE";
        }

        if (teksKecepatan != null)
        {
            teksKecepatan.text =
                kecepatanSimulasi.ToString("0.0") + "x";
        }
    }

    // RESET WAKTU DAN KECEPATAN
    public void ResetWaktu()
    {
        sedangPause = false;
        kecepatanSimulasi = 1f;

        Time.timeScale = 1f;

        if (sliderKecepatan != null)
        {
            sliderKecepatan.SetValueWithoutNotify(
                KecepatanKeNilaiSlider(1f)
            );
        }

        PerbaruiTampilan();
    }

    // RESET SELURUH SIMULASI
    public void ResetSimulasi()
    {
        // 1. Reset waktu dan kecepatan
        ResetWaktu();

        // 2. Reset unsur dan visualisasi atom
        if (atomInfoHUD != null)
        {
            atomInfoHUD.ResetSimulasi();
        }
        else
        {
            Debug.LogWarning(
                "AtomInfoHUD belum dihubungkan!"
            );
        }

        // 3. Reset kamera ke posisi awal
        if (cameraOrbitController != null)
        {
            cameraOrbitController.ResetKameraKeAwal();
        }
        else
        {
            Debug.LogWarning(
                "CameraOrbitController belum dihubungkan!"
            );
        }
    }

    // MEMERIKSA STATUS PAUSE
    public bool SedangPause()
    {
        return sedangPause;
    }

    private void OnDestroy()
    {
        if (sliderKecepatan != null)
        {
            sliderKecepatan.onValueChanged.RemoveListener(
                AturKecepatanDariSlider
            );
        }

        Time.timeScale = 1f;
    }
}
