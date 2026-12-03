using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadSceneByName(string ShootingScene)
    {
        SceneManager.LoadScene(ShootingScene);
    }
}