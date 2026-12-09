
using UnityEngine;
using TMPro;

public class SimulationTimeController : MonoBehaviour
{
    public TMP_Text teksTombol;

    [Range(0.1f, 100f)]
    public float kecepatanSimulasi = 1f;

    private bool sedangPause = false;

    private void Start()
    {
        Time.timeScale = kecepatanSimulasi;
        PerbaruiTombol();
    }

    public void TogglePauseResume()
    {
        sedangPause = !sedangPause;

        Time.timeScale = sedangPause ? 0f : kecepatanSimulasi;

        PerbaruiTombol();
    }

    private void PerbaruiTombol()
    {
        if (teksTombol != null)
        {
            teksTombol.text = sedangPause ? "RESUME" : "PAUSE";
        }
    }

    public void AturKecepatan(float kecepatan)
    {
        kecepatanSimulasi = Mathf.Clamp(kecepatan, 0.1f, 100f);

        if (!sedangPause)
            Time.timeScale = kecepatanSimulasi;
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
