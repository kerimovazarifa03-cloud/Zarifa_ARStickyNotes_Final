using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class StudyDeskImageTracking : MonoBehaviour
{
    [Header("AR Image Tracking")]
    [SerializeField] private ARTrackedImageManager trackedImageManager;

    [Header("Content Prefabs")]
    [SerializeField] private GameObject laptopStickyNotePrefab;
    [SerializeField] private GameObject bookMessagePrefab;
    [SerializeField] private GameObject coffeeMessagePrefab;

    [Header("Content Offset")]
    [SerializeField] private Vector3 localPositionOffset = new Vector3(0f, 0.02f, 0f);
    [SerializeField] private Vector3 localRotationOffset = new Vector3(90f, 0f, 0f);

    private readonly Dictionary<TrackableId, GameObject> spawnedContent =
        new Dictionary<TrackableId, GameObject>();

    private void Awake()
    {
        if (trackedImageManager == null)
        {
            trackedImageManager = GetComponent<ARTrackedImageManager>();
        }
    }

    private void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    private void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            CreateOrUpdateContent(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            CreateOrUpdateContent(trackedImage);
        }

        foreach (var removedImage in eventArgs.removed)
        {
            TrackableId id = removedImage.Key;

            if (spawnedContent.TryGetValue(id, out GameObject content))
            {
                Destroy(content);
                spawnedContent.Remove(id);
            }
        }
    }

    private void CreateOrUpdateContent(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (!spawnedContent.TryGetValue(trackedImage.trackableId, out GameObject content))
        {
            GameObject prefabToSpawn = GetPrefabForImage(imageName);

            if (prefabToSpawn == null)
            {
                Debug.LogWarning("No prefab assigned for image: " + imageName);
                return;
            }

            content = Instantiate(prefabToSpawn, trackedImage.transform);
            content.transform.localPosition = localPositionOffset;
            content.transform.localRotation = Quaternion.Euler(localRotationOffset);

            spawnedContent.Add(trackedImage.trackableId, content);

            Debug.Log("Detected image: " + imageName);
        }

        bool isTracking = trackedImage.trackingState == TrackingState.Tracking;
        content.SetActive(isTracking);

        if (isTracking)
        {
            content.transform.localPosition = localPositionOffset;
            content.transform.localRotation = Quaternion.Euler(localRotationOffset);
        }
    }

    private GameObject GetPrefabForImage(string imageName)
    {
        switch (imageName)
        {
            case "laptop_image":
                return laptopStickyNotePrefab;

            case "book_image":
                return bookMessagePrefab;

            case "coffee_image":
                return coffeeMessagePrefab;

            default:
                Debug.LogWarning("Unknown image name: " + imageName);
                return null;
        }
    }
}