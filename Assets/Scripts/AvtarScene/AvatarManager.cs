using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text.RegularExpressions;

public class AvatarManager : MonoBehaviour
{
    public TMP_InputField nameInput;

    public void ContinueGame()
    {
        string playerName = nameInput.text.Trim();

        if (string.IsNullOrEmpty(playerName))
        {
            Debug.Log("Enter your name.");
            return;
        }

        if (playerName.Length > 10)
        {
            Debug.Log("Name must be 10 characters or less.");
            return;
        }

        if (!Regex.IsMatch(playerName, @"^[A-Za-z ]+$"))
        {
            Debug.Log("Only letters and spaces are allowed.");
            return;
        }

        FirebaseAuth auth = FirebaseAuth.DefaultInstance;
        FirebaseFirestore db = FirebaseFirestore.DefaultInstance;

        string uid = auth.CurrentUser.UserId;

        DocumentReference docRef = db.Collection("users").Document(uid);

        docRef.SetAsync(new
        {
            email = auth.CurrentUser.Email,
            playerName = playerName,
            online = true,
            level = 1,
            coins = 0
        }).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                return;
            }

            if (task.IsCanceled)
            {
                Debug.LogError("Firestore Save Cancelled");
                return;
            }

            Debug.Log("Firestore Save Success!");

            SceneManager.LoadScene("Lobby");
        });
    }
}