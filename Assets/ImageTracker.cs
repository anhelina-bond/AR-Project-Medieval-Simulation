using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems; // Add this line

[System.Serializable]
public struct TrackedImagePrefab
{
    public string name;
    public GameObject prefab;
}

public class ImageTracker : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;
    public List<TrackedImagePrefab> prefabsToSpawn;
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void Awake()
    {
        Debug.Log("ImageTracker: Awake() called. Getting manager.");
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        Debug.Log("ImageTracker: OnEnable() called. Subscribing to event.");
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        Debug.Log("ImageTracker: OnDisable() called. Unsubscribing from event.");
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // This message will appear every time the manager updates, even if it finds nothing.
        // It's a good sign if you see this spamming your console.
        Debug.Log("--- OnTrackedImagesChanged EVENT FIRED ---");

        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            // If the app sees a new image, this message will print.
            Debug.Log($"Image Added! Name: '{trackedImage.referenceImage.name}', Tracking State: {trackedImage.trackingState}");
            SpawnPrefab(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            // This will tell us if an image is being tracked but maybe wasn't "added" this frame.
            if (trackedImage.trackingState == TrackingState.Tracking && !spawnedObjects.ContainsKey(trackedImage.referenceImage.name))
            {
                Debug.Log($"Image Updated to Tracking! Name: '{trackedImage.referenceImage.name}'");
                SpawnPrefab(trackedImage);
            }
        }
    }

    private void SpawnPrefab(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        foreach (TrackedImagePrefab trackedPrefab in prefabsToSpawn)
        {
            if (trackedPrefab.name == imageName && !spawnedObjects.ContainsKey(imageName))
            {
                // This will print if we find a matching name in our list.
                Debug.Log($"MATCH FOUND! Spawning prefab for '{imageName}'.");

                GameObject newObject = Instantiate(trackedPrefab.prefab, trackedImage.transform);
                spawnedObjects.Add(imageName, newObject);
            }
        }
    }
}