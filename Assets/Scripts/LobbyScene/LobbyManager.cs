using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase.Auth;
using Firebase.Firestore;

public class LobbyManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text playerNameText;
    public TMP_Text coinsText;
    public TMP_Text levelText;

    FirebaseAuth auth;
    FirebaseFirestore db;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        LoadPlayerData();
    }

    void LoadPlayerData()
    {
        if (auth.CurrentUser == null)
        {
            Debug.Log("No user logged in.");
            return;
        }

        string uid = auth.CurrentUser.UserId;

        db.Collection("users").Document(uid).GetSnapshotAsync().ContinueWith(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                return;
            }

            if (!task.Result.Exists)
            {
                Debug.Log("Player data not found.");
                return;
            }

            DocumentSnapshot document = task.Result;

            string playerName = document.GetValue<string>("playerName");
            int coins = document.GetValue<int>("coins");
            int level = document.GetValue<int>("level");

            playerNameText.text = playerName;
            coinsText.text = "Coins : " + coins;
            levelText.text = "Level : " + level;

            Debug.Log("Lobby data loaded!");
        });
    }
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}