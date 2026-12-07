
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string simulationSceneName = "AtomicSystem";

    [Header("Information Panel")]
    [SerializeField] private GameObject panelInformasi;

    // Membuka scene simulasi
    public void MulaiSimulasi()
    {
        SceneManager.LoadScene(simulationSceneName);
    }

    // Membuka panel informasi
    public void BukaInformasi()
    {
        if (panelInformasi != null)
        {
            panelInformasi.SetActive(true);
        }
    }

    // Menutup panel informasi
    public void TutupInformasi()
    {
        if (panelInformasi != null)
        {
            panelInformasi.SetActive(false);
        }
    }

    // Keluar dari aplikasi desktop
    public void KeluarAplikasi()
    {
        Debug.Log("Aplikasi ditutup.");
        Application.Quit();
    }
}
