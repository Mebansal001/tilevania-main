using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player"){
        StartCoroutine(LoadNextLevel());
        }
    }

    IEnumerator LoadNextLevel(){
        yield return new WaitForSecondsRealtime(levelLoadDelay);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextScreneIndex = currentSceneIndex +1;

        if(nextScreneIndex == SceneManager.sceneCountInBuildSettings){
            nextScreneIndex = 0;
        }

        FindObjectOfType<ScenePersist>().ResetScenePersist();

        SceneManager.LoadScene(nextScreneIndex);
    }
}
