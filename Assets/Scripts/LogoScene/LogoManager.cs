using UnityEngine;
using UnityEngine.SceneManagement;

public class LogoManager : MonoBehaviour
{
    [SerializeField] private float waitTime = 2f;

    private void Start()
    {
        Invoke(nameof(LoadLoadingScene), waitTime);
    }

    private void LoadLoadingScene()
    {
        SceneManager.LoadScene("Loading");
    }
}