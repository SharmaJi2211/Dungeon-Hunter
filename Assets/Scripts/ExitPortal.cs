using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitPortal : MonoBehaviour
{
    [SerializeField] float exittime = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            StartCoroutine(exitLevelDelay());
        }
    }


    IEnumerator exitLevelDelay()
    {
        yield return new WaitForSecondsRealtime(exittime);
        int currentScene = SceneManager.GetActiveScene().buildIndex; // checks and store the current scene value in variable
        int nextScene = currentScene + 1; 

        if (nextScene == SceneManager.sceneCountInBuildSettings) // checks if next scene is present in the build settings by comparing the value of max number of scene present in build with nextscene
        {
            nextScene = 0; // Resets it back if there is not next scene to load
        }
        FindAnyObjectByType<ScenePersist>().SceneReload();
        SceneManager.LoadScene(nextScene);
    }
}
