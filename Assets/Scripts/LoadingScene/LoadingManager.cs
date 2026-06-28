using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] private float waitTime = 2f;

    private void Start()
    {
        Invoke(nameof(LoadLogin), waitTime);
    }

    private void LoadLogin()
    {
        SceneManager.LoadScene("Login");
    }
}