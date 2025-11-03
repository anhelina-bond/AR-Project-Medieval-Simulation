using System.Collections;
using UnityEngine;

public class ChestLidController : MonoBehaviour
{
    public Vector3 openByAngles = new Vector3(-90, 0, 0);
    public float rotationSpeed = 50.0f;

    private Quaternion initialRotation;
    private Quaternion openRotation;
    private bool isLidOpen = false;

    void Start()
    {
        initialRotation = transform.localRotation;
        openRotation = initialRotation * Quaternion.Euler(openByAngles);
    }

    // This public function will be called by our ChestController script.
    public void OpenLid()
    {
        if (!isLidOpen)
        {
            StartCoroutine(RotateLid(openRotation));
            isLidOpen = true;
        }
    }

    private IEnumerator RotateLid(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.01f)
        {
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
            yield return null;
        }
        transform.localRotation = targetRotation;
    }
}