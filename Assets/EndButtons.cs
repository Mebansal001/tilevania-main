using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndButtons : MonoBehaviour
{
    public GameObject gameUI;
    public void restartLevel(string level){
        SceneManager.LoadScene(level);
        gameUI.SetActive(false);
    }

    public void menu(string menuu){
        SceneManager.LoadScene(menuu);
        gameUI.SetActive(false);
    }
}
