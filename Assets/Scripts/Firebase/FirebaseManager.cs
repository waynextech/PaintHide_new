using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    private void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var status = task.Result;

            if (status == DependencyStatus.Available)
            {
                Debug.Log("✅ Firebase Initialized Successfully!");
            }
            else
            {
                Debug.LogError("❌ Firebase Initialization Failed: " + status);
            }
        });
    }
}