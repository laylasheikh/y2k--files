using UnityEngine;

public class OvenButtonTurnBehavior : MonoBehaviour
{
    public float targetRotation;
    public float rotationIncrement;
    public AudioSource audioSource;

    private float currentRotation;

    void Start()
    {
        currentRotation = transform.eulerAngles.z;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    RotateButton();
                }
            }
        }
    }

    void RotateButton()
    {
        audioSource.Play();
        currentRotation += rotationIncrement;
        currentRotation %= 360f;
        transform.Rotate(0f, 0f, rotationIncrement);
        currentRotation = transform.eulerAngles.z;
    }

    public bool TargetRotationReached()
    {
        return Mathf.Abs(Mathf.DeltaAngle(currentRotation, targetRotation)) < 0.01f;
    }
}
