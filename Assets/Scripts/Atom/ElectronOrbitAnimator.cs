
using UnityEngine;

public class ElectronOrbitAnimator : MonoBehaviour
{
    [Header("Orbit Animation")]
    [SerializeField] private float rotationSpeed = 45f;

    // Menyimpan rotasi awal elektron
    private Quaternion rotasiAwal;

    private void Start()
    {
        rotasiAwal = transform.localRotation;
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }

    private void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }

    // Mengembalikan rotasi elektron ke kondisi awal
    public void ResetPosisiElektron()
    {
        transform.localRotation = rotasiAwal;
    }
}
