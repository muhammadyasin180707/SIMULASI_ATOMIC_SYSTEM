
using UnityEngine;

public class ElectronOrbitAnimator : MonoBehaviour
{
    [Header("Orbit Animation")]
    [SerializeField] private float rotationSpeed = 45f;

    [Header("Trail Speed Adjustment")]
    [SerializeField] private float baseTrailTime = 1.2f;
    [SerializeField] private float minimumTrailTime = 0.03f;

    private Quaternion rotasiAwal;
    private TrailRenderer[] trails;

    private void Start()
    {
        rotasiAwal = transform.localRotation;

        // Mengambil seluruh Trail Renderer pada elektron
        // yang menjadi anak dari kulit atom ini.
        trails = GetComponentsInChildren<TrailRenderer>(true);

        PerbaruiDurasiTrail();
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }

    private void Update()
    {
        // Animasi rotasi kulit elektron.
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );

        // Menyesuaikan panjang jejak dengan kecepatan simulasi.
        PerbaruiDurasiTrail();
    }

    private void PerbaruiDurasiTrail()
    {
        if (trails == null)
            return;

        float kecepatan = Mathf.Max(Time.timeScale, 0.1f);

        float durasiTrail = baseTrailTime / kecepatan;

        durasiTrail = Mathf.Clamp(
            durasiTrail,
            minimumTrailTime,
            baseTrailTime
        );

        foreach (TrailRenderer trail in trails)
        {
            if (trail != null)
            {
                trail.time = durasiTrail;
            }
        }
    }

    public void ResetPosisiElektron()
    {
        transform.localRotation = rotasiAwal;

        if (trails != null)
        {
            foreach (TrailRenderer trail in trails)
            {
                if (trail != null)
                {
                    trail.Clear();
                }
            }
        }

        PerbaruiDurasiTrail();
    }
}
