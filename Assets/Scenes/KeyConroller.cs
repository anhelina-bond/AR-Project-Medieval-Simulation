using UnityEngine;

public class KeyController : MonoBehaviour
{
    private Vector3 holdPosition = new Vector3(0, -0.2f, 0.8f);

    public void PickUp(Camera mainCamera)
    {
        // Disable the spinning rotator if it exists
        ObjectRotator rotator = GetComponent<ObjectRotator>();
        if (rotator != null) rotator.enabled = false;

        transform.SetParent(mainCamera.transform);
        transform.localPosition = holdPosition;
        transform.localRotation = Quaternion.Euler(0, 180, 0);

        // This script is now just a data container, we can disable it.
        this.enabled = false;
    }
}