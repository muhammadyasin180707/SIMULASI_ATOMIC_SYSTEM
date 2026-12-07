
using UnityEngine;

public class ElectronOrbitAnimator : MonoBehaviour
{
    [Header("Orbit Animation")]
    [SerializeField] private float rotationSpeed = 45f;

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
}
