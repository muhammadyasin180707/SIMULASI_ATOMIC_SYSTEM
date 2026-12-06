
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string simulationSceneName = "AtomicSystem";

    // Membuka scene simulasi atom
    public void MulaiSimulasi()
    {
        SceneManager.LoadScene(simulationSceneName);
    }

    // Keluar dari aplikasi desktop
    public void KeluarAplikasi()
    {
        Debug.Log("Aplikasi ditutup.");
        Application.Quit();
    }
}
