using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Enable continuous rotation.")]
    public bool continuousRotation = true;

    [Tooltip("The speed at which the object rotates.")]
    public Vector3 rotationSpeed = new Vector3(0, 50, 0);

    [Header("Input-Controlled Rotation")]
    [Tooltip("Enable rotation via player input.")]
    public bool useInputRotation = false;

    [Tooltip("The speed of rotation when controlled by input.")]
    public float inputRotationSpeed = 100f;

    // Update is called once per frame
    void Update()
    {
        if (continuousRotation)
        {
            // Apply continuous rotation
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }

        if (useInputRotation)
        {
            // Get horizontal input (A/D keys or Left/Right arrows)
            float horizontalInput = Input.GetAxis("Horizontal");
            // Rotate around the Y-axis based on input
            transform.Rotate(Vector3.up * horizontalInput * inputRotationSpeed * Time.deltaTime);
        }
    }
}