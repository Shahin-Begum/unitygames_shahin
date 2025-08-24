using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ImageTracer : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject busPrefab;
    public GameObject starPrefab;

    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var trackedImage in args.updated)
        {
            if (trackedImage.trackingState != TrackingState.Tracking)
                continue;

            string imageName = trackedImage.referenceImage.name;
            GameObject prefabToSpawn = null;

            if (imageName == "bus")
                prefabToSpawn = busPrefab;
            else if (imageName == "star")
                prefabToSpawn = starPrefab;

            if (prefabToSpawn != null)
            {
                if (!spawnedPrefabs.ContainsKey(imageName))
                {
                    GameObject newPrefab = Instantiate(prefabToSpawn, trackedImage.transform.position, trackedImage.transform.rotation);
                    newPrefab.transform.SetParent(trackedImage.transform);
                    PlayRhyme(newPrefab);
                    spawnedPrefabs[imageName] = newPrefab;
                }
                else
                {
                    GameObject existingPrefab = spawnedPrefabs[imageName];
                    existingPrefab.transform.position = trackedImage.transform.position;
                    existingPrefab.transform.rotation = trackedImage.transform.rotation;
                    PlayRhyme(existingPrefab);
                }
            }
        }
    }

    void PlayRhyme(GameObject prefab)
    {
        AudioSource audio = prefab.GetComponent<AudioSource>();
        if (audio != null)
        {
            if (audio.isPlaying)
                audio.Stop();

            audio.Play();
            Debug.Log("Playing rhyme for: " + prefab.name);
        }
        else
        {
            Debug.LogWarning("No AudioSource found on prefab: " + prefab.name);
        }
    }
}
