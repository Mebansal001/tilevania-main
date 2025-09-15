using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    public GameObject GameoverUI;
    public GameObject restartLevelUI;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    public void gameOver(){
        GameoverUI.SetActive(true);
    }
    public void restartLevel(){
        restartLevelUI.SetActive(false);
    }
}
