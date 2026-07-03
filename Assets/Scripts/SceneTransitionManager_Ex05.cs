using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager_Ex05 : MonoBehaviour
{
    public int sceneIndex = 0;

    public void LoadScene(int sceneID)
    {
        SceneManager.LoadScene(sceneID);                // 현재 씬에서 원하는 다른 씬으로 
    }

    private void OnTriggerEnter(Collider other)
    {
        LoadScene(sceneIndex);
    }

}
